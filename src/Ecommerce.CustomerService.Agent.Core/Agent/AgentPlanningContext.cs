using Ecommerce.CustomerService.Agent.Core.Knowledge;

namespace Ecommerce.CustomerService.Agent.Core.Agent;

public sealed record AgentPlanningContext(
    AgentRequest Request,
    IReadOnlyList<ToolInvocation> ToolInvocations,
    IReadOnlyList<KnowledgeCitation> Citations);
