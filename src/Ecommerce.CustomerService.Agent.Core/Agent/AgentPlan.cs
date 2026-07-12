namespace Ecommerce.CustomerService.Agent.Core.Agent;

public sealed record AgentPlan(
    AgentPlanKind Kind,
    string? Reply,
    string? ToolName,
    IReadOnlyDictionary<string, string> ToolArguments)
{
    public static AgentPlan Answer(string reply)
    {
        return new AgentPlan(AgentPlanKind.Answer, reply, null, new Dictionary<string, string>());
    }

    public static AgentPlan CallTool(string toolName, IReadOnlyDictionary<string, string> arguments)
    {
        return new AgentPlan(AgentPlanKind.ToolCall, null, toolName, arguments);
    }
}
