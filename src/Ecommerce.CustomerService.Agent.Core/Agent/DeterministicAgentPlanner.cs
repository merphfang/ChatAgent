// Deterministic local planning is intentionally commented out while the project
// focuses on the Live Mode OpenAI tool-calling path.
//
// namespace Ecommerce.CustomerService.Agent.Core.Agent;
//
// public sealed class DeterministicAgentPlanner : IAgentPlanner
// {
//     public Task<AgentPlan> PlanAsync(AgentPlanningContext context, CancellationToken cancellationToken)
//     {
//         if (context.ToolInvocations.Count > 0 || context.Citations.Count > 0)
//         {
//             return Task.FromResult(AgentPlan.Answer(string.Empty));
//         }
//
//         var message = context.Request.Message.Trim();
//
//         if (AgentIntentDetector.RequestsHumanHandoff(message))
//         {
//             return Task.FromResult(AgentPlan.CallTool("handoff_to_human", new Dictionary<string, string>()));
//         }
//
//         if (AgentIntentDetector.AsksReturnOrRefund(message) &&
//             AgentIntentDetector.TryFindOrderNumber(message, out var returnOrderNumber))
//         {
//             return Task.FromResult(AgentPlan.CallTool("get_return_eligibility", new Dictionary<string, string>
//             {
//                 ["orderNumber"] = returnOrderNumber
//             }));
//         }
//
//         if (AgentIntentDetector.TryFindOrderNumber(message, out var orderNumber))
//         {
//             return Task.FromResult(AgentPlan.CallTool("get_order_status", new Dictionary<string, string>
//             {
//                 ["orderNumber"] = orderNumber
//             }));
//         }
//
//         return Task.FromResult(AgentPlan.CallTool("search_knowledge", new Dictionary<string, string>
//         {
//             ["query"] = message
//         }));
//     }
// }
