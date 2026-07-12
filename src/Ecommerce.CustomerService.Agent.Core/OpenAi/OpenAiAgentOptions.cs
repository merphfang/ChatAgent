namespace Ecommerce.CustomerService.Agent.Core.OpenAi;

public sealed record OpenAiAgentOptions(
    string Model,
    string Mode,
    string? ApiKey,
    string SystemInstructions,
    string BaseUrl = "https://api.openai.com/v1");
