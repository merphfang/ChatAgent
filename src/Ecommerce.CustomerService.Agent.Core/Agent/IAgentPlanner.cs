namespace Ecommerce.CustomerService.Agent.Core.Agent;

public interface IAgentPlanner
{
    Task<AgentPlan> PlanAsync(AgentPlanningContext context, CancellationToken cancellationToken);
}
