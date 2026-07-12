using Ecommerce.CustomerService.Agent.Core.Knowledge;

namespace Ecommerce.CustomerService.Agent.Core.Agent;

public sealed record AgentResponse(
    string ConversationId,
    string Reply,
    bool RequiresHuman,
    IReadOnlyList<ToolInvocation> ToolInvocations,
    IReadOnlyList<KnowledgeCitation> Citations);
