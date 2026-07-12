// Deterministic local intent detection is intentionally commented out while the
// project focuses on the Live Mode OpenAI tool-calling path.
//
// namespace Ecommerce.CustomerService.Agent.Core.Agent;
//
// internal static class AgentIntentDetector
// {
//     public static bool RequestsHumanHandoff(string message)
//     {
//         return ContainsAny(message, ["human", "person", "agent", "representative", "supervisor"]);
//     }
//
//     public static bool AsksReturnOrRefund(string message)
//     {
//         return ContainsAny(message, ["return", "refund", "exchange"]);
//     }
//
//     public static bool TryFindOrderNumber(string message, out string orderNumber)
//     {
//         var tokens = message.Split([' ', '\t', '\r', '\n', ',', '.', '?', '!', ':', ';'], StringSplitOptions.RemoveEmptyEntries);
//         var candidate = tokens.FirstOrDefault(token => token.StartsWith("ORD-", StringComparison.OrdinalIgnoreCase));
//         orderNumber = candidate?.ToUpperInvariant() ?? string.Empty;
//         return orderNumber.Length > 0;
//     }
//
//     private static bool ContainsAny(string message, IReadOnlyCollection<string> terms)
//     {
//         return terms.Any(term => message.Contains(term, StringComparison.OrdinalIgnoreCase));
//     }
// }
