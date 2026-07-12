using Ecommerce.CustomerService.Agent.Core.Agent;

namespace Ecommerce.CustomerService.Agent.Core.OpenAi;

public sealed record OpenAiPlanningRequest(
    string UserMessage,
    IReadOnlyList<ToolInvocation> ToolInvocations,
    IReadOnlyList<OpenAiToolDefinition> Tools);
