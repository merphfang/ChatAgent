using Ecommerce.CustomerService.Agent.Core.Commerce;
using Ecommerce.CustomerService.Agent.Core.Conversations;
using Ecommerce.CustomerService.Agent.Core.Knowledge;
using Ecommerce.CustomerService.Agent.Core.Runtime;

namespace Ecommerce.CustomerService.Agent.Core.Agent;

public sealed class EcommerceSupportAgent(
    ICommerceConnector commerceConnector,
    IKnowledgeBase knowledgeBase,
    IConversationStore conversationStore,
    ISessionCache sessionCache,
    IAgentPlanner planner,
    IAgentResponder responder)
{
    public async Task<AgentResponse> HandleAsync(AgentRequest request, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(request.TenantId);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.ConversationId);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Message);

        await conversationStore.AppendAsync(ConversationMessage.FromUser(request), cancellationToken);
        await sessionCache.TouchAsync(request.TenantId, request.ConversationId, cancellationToken);

        var normalized = request.Message.Trim();
        var toolInvocations = new List<ToolInvocation>();
        var citations = new List<KnowledgeCitation>();
        var requiresHuman = false;

        var plan = await planner.PlanAsync(new AgentPlanningContext(request, toolInvocations, citations), cancellationToken);
        var reply = plan.Kind == AgentPlanKind.Answer
            ? CreateDirectReply(plan)
            : await ExecuteToolPlanAsync(request, normalized, plan, toolInvocations, citations, cancellationToken);

        requiresHuman = toolInvocations.Any(tool => tool.Name.Equals("handoff_to_human", StringComparison.OrdinalIgnoreCase));

        var response = new AgentResponse(request.ConversationId, reply, requiresHuman, toolInvocations, citations);
        await conversationStore.AppendAsync(ConversationMessage.FromAssistant(request, response), cancellationToken);
        return response;
    }

    private async Task<string> ExecuteToolPlanAsync(
        AgentRequest request,
        string normalizedMessage,
        AgentPlan plan,
        List<ToolInvocation> toolInvocations,
        List<KnowledgeCitation> citations,
        CancellationToken cancellationToken)
    {
        if (IsKnowledgeSearchTool(plan))
        {
            var query = ReadKnowledgeSearchQuery(plan, normalizedMessage);
            var matches = await knowledgeBase.SearchAsync(request.TenantId, query, cancellationToken);
            citations.AddRange(matches.Select(KnowledgeCitation.FromDocument));
            toolInvocations.Add(ToolInvocationFactory.KnowledgeSearch(query, matches));

            var finalPlan = await planner.PlanAsync(new AgentPlanningContext(request, toolInvocations, citations), cancellationToken);
            return !string.IsNullOrWhiteSpace(finalPlan.Reply)
                ? finalPlan.Reply
                : responder.CreateKnowledgeReply(query, matches);
        }

        var tool = await ExecuteCommerceToolAsync(request, plan, cancellationToken);
        toolInvocations.Add(tool);

        var toolFinalPlan = await planner.PlanAsync(new AgentPlanningContext(request, toolInvocations, citations), cancellationToken);
        return !string.IsNullOrWhiteSpace(toolFinalPlan.Reply)
            ? toolFinalPlan.Reply
            : CreateDefaultToolReply(tool, request);
    }

    private async Task<ToolInvocation> ExecuteCommerceToolAsync(
        AgentRequest request,
        AgentPlan plan,
        CancellationToken cancellationToken)
    {
        var toolName = plan.ToolName ?? string.Empty;

        if (toolName.Equals("get_order_status", StringComparison.OrdinalIgnoreCase))
        {
            var orderNumber = RequireArgument(plan, "orderNumber");
            var order = await commerceConnector.GetOrderStatusAsync(request.TenantId, request.CustomerId, orderNumber, cancellationToken);
            return ToolInvocationFactory.OrderStatus(order);
        }

        if (toolName.Equals("get_return_eligibility", StringComparison.OrdinalIgnoreCase))
        {
            var orderNumber = RequireArgument(plan, "orderNumber");
            var eligibility = await commerceConnector.GetReturnEligibilityAsync(request.TenantId, request.CustomerId, orderNumber, cancellationToken);
            return ToolInvocationFactory.ReturnEligibility(eligibility);
        }

        if (toolName.Equals("handoff_to_human", StringComparison.OrdinalIgnoreCase))
        {
            return ToolInvocationFactory.Handoff(request);
        }

        return new ToolInvocation(
            "unknown_tool",
            new Dictionary<string, string>
            {
                ["requestedTool"] = toolName
            },
            "The requested tool is not available.");
    }

    private string CreateDefaultToolReply(ToolInvocation tool, AgentRequest request)
    {
        if (tool.Name == "handoff_to_human")
        {
            return "I will hand this conversation to a human support specialist. They will see the conversation history and continue from here.";
        }

        if (tool.Name == "get_order_status")
        {
            var order = new OrderStatus(
                CustomerId: request.CustomerId,
                OrderNumber: tool.Arguments["orderNumber"],
                Status: tool.ResultSummary.Replace($"{tool.Arguments["orderNumber"]} is ", string.Empty).TrimEnd('.'),
                Carrier: "the carrier",
                TrackingNumber: "available in your account",
                EstimatedDeliveryDate: DateOnly.FromDateTime(DateTime.UtcNow.Date));

            return responder.CreateOrderStatusReply(order);
        }

        if (tool.Name == "get_return_eligibility")
        {
            var eligibility = new ReturnEligibility(
                CustomerId: request.CustomerId,
                OrderNumber: tool.Arguments["orderNumber"],
                IsEligible: tool.ResultSummary.Contains("eligible", StringComparison.OrdinalIgnoreCase),
                Reason: tool.ResultSummary,
                ReturnWindowEndsOn: DateOnly.FromDateTime(DateTime.UtcNow.Date));

            return responder.CreateReturnEligibilityReply(eligibility);
        }

        return "I could not complete that action with the available tools. I can hand this to a human support specialist.";
    }

    private static string CreateDirectReply(AgentPlan plan)
    {
        return string.IsNullOrWhiteSpace(plan.Reply)
            ? "I can help with order status, returns, refunds, shipping, and store policy questions."
            : plan.Reply;
    }

    private static string RequireArgument(AgentPlan plan, string name)
    {
        if (plan.ToolArguments.TryGetValue(name, out var value) && !string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new InvalidOperationException($"Tool '{plan.ToolName}' requires argument '{name}'.");
    }

    private static bool IsKnowledgeSearchTool(AgentPlan plan)
    {
        return plan.ToolName?.Equals("search_knowledge", StringComparison.OrdinalIgnoreCase) == true;
    }

    private static string ReadKnowledgeSearchQuery(AgentPlan plan, string fallbackQuery)
    {
        return plan.ToolArguments.TryGetValue("query", out var requestedQuery) &&
            !string.IsNullOrWhiteSpace(requestedQuery)
            ? requestedQuery
            : fallbackQuery;
    }
}
