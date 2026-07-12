using Ecommerce.CustomerService.Agent.Core.Commerce;
using Ecommerce.CustomerService.Agent.Core.Knowledge;

namespace Ecommerce.CustomerService.Agent.Core.Agent;

internal static class ToolInvocationFactory
{
    public static ToolInvocation OrderStatus(OrderStatus order)
    {
        return new ToolInvocation(
            "get_order_status",
            new Dictionary<string, string>
            {
                ["orderNumber"] = order.OrderNumber,
                ["customerId"] = order.CustomerId
            },
            $"{order.OrderNumber} is {order.Status}.");
    }

    public static ToolInvocation ReturnEligibility(ReturnEligibility eligibility)
    {
        return new ToolInvocation(
            "get_return_eligibility",
            new Dictionary<string, string>
            {
                ["orderNumber"] = eligibility.OrderNumber,
                ["customerId"] = eligibility.CustomerId
            },
            eligibility.IsEligible ? "Return is eligible." : "Return is not eligible.");
    }

    public static ToolInvocation Handoff(AgentRequest request)
    {
        return new ToolInvocation(
            "handoff_to_human",
            new Dictionary<string, string>
            {
                ["tenantId"] = request.TenantId,
                ["conversationId"] = request.ConversationId,
                ["customerId"] = request.CustomerId
            },
            "Conversation queued for human support.");
    }

    public static ToolInvocation KnowledgeSearch(string query, IReadOnlyList<KnowledgeDocument> documents)
    {
        var arguments = new Dictionary<string, string>
        {
            ["query"] = query,
            ["resultCount"] = documents.Count.ToString()
        };

        if (documents.Count > 0)
        {
            arguments["topSourceId"] = documents[0].SourceId;
            arguments["topTitle"] = documents[0].Title;
        }

        var resultSummary = documents.Count == 0
            ? "No relevant knowledge documents were found."
            : string.Join(
                Environment.NewLine,
                documents.Select(document =>
                    $"- Source: {document.Title}; confidence={document.Confidence:0.00}; content={document.Content}"));

        return new ToolInvocation("search_knowledge", arguments, resultSummary);
    }
}
