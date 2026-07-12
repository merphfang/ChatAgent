namespace Ecommerce.CustomerService.Agent.Core.OpenAi;

public sealed record OpenAiToolDefinition(
    string Name,
    string Description,
    IReadOnlyDictionary<string, object> Parameters);
