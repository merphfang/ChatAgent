using Ecommerce.CustomerService.Agent.Core.Agent;

namespace Ecommerce.CustomerService.Agent.Core.OpenAi;

public sealed class NotConfiguredOpenAiResponsesClient : IOpenAiResponsesClient
{
    public Task<AgentPlan> CreatePlanAsync(OpenAiPlanningRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult(AgentPlan.Answer(string.Empty));
    }
}
