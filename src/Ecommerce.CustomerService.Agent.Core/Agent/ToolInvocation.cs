namespace Ecommerce.CustomerService.Agent.Core.Agent;

public sealed record ToolInvocation(
    string Name,
    IReadOnlyDictionary<string, string> Arguments,
    string ResultSummary);
