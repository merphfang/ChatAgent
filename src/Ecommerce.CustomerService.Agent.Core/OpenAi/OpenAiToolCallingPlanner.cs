using Ecommerce.CustomerService.Agent.Core.Agent;

namespace Ecommerce.CustomerService.Agent.Core.OpenAi;

public sealed class OpenAiToolCallingPlanner(IOpenAiResponsesClient client) : IAgentPlanner
{
    public Task<AgentPlan> PlanAsync(AgentPlanningContext context, CancellationToken cancellationToken)
    {
        return client.CreatePlanAsync(
            new OpenAiPlanningRequest(
                context.Request.Message,
                context.ToolInvocations,
                OpenAiToolCatalog.All),
            cancellationToken);
    }
}
