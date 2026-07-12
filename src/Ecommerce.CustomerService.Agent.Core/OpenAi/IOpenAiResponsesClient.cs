using Ecommerce.CustomerService.Agent.Core.Agent;

namespace Ecommerce.CustomerService.Agent.Core.OpenAi;

public interface IOpenAiResponsesClient
{
    Task<AgentPlan> CreatePlanAsync(OpenAiPlanningRequest request, CancellationToken cancellationToken);
}
