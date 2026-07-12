using Ecommerce.CustomerService.Agent.Core.Commerce;
using Ecommerce.CustomerService.Agent.Core.Knowledge;

namespace Ecommerce.CustomerService.Agent.Core.Runtime;

public interface ISessionCache
{
    Task TouchAsync(string tenantId, string conversationId, CancellationToken cancellationToken);
}

public interface IAgentResponder
{
    string CreateOrderStatusReply(OrderStatus order);

    string CreateReturnEligibilityReply(ReturnEligibility eligibility);

    string CreateKnowledgeReply(string userMessage, IReadOnlyList<KnowledgeDocument> documents);
}

public sealed class InMemorySessionCache : ISessionCache
{
    private readonly Dictionary<string, DateTimeOffset> _sessions = [];

    public Task TouchAsync(string tenantId, string conversationId, CancellationToken cancellationToken)
    {
        lock (_sessions)
        {
            _sessions[$"{tenantId}:{conversationId}"] = DateTimeOffset.UtcNow;
        }

        return Task.CompletedTask;
    }
}

public sealed class DeterministicAgentResponder : IAgentResponder
{
    public string CreateOrderStatusReply(OrderStatus order)
    {
        return $"Order {order.OrderNumber} is {order.Status} with {order.Carrier}. Tracking number: {order.TrackingNumber}. Estimated delivery: {order.EstimatedDeliveryDate:yyyy-MM-dd}.";
    }

    public string CreateReturnEligibilityReply(ReturnEligibility eligibility)
    {
        if (eligibility.IsEligible)
        {
            return $"Order {eligibility.OrderNumber} is eligible for return. {eligibility.Reason} The return window ends on {eligibility.ReturnWindowEndsOn:yyyy-MM-dd}.";
        }

        return $"Order {eligibility.OrderNumber} is not eligible for return. {eligibility.Reason}";
    }

    public string CreateKnowledgeReply(string userMessage, IReadOnlyList<KnowledgeDocument> documents)
    {
        if (documents.Count == 0)
        {
            return "I do not have enough policy information to answer that confidently. I can hand this to a human support specialist.";
        }

        var best = documents[0];
        return $"{best.Content} Source: {best.Title}.";
    }
}
