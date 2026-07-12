namespace Ecommerce.CustomerService.Agent.Core.Agent;

public sealed record AgentRequest(
    string TenantId,
    string ConversationId,
    string CustomerId,
    string Message);
