using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Ecommerce.CustomerService.Agent.Core.Agent;

namespace Ecommerce.CustomerService.Agent.Core.OpenAi;

public sealed class OpenAiResponsesClient(HttpClient httpClient, OpenAiAgentOptions options) : IOpenAiResponsesClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public async Task<AgentPlan> CreatePlanAsync(OpenAiPlanningRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            return AgentPlan.Answer(string.Empty);
        }

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"{options.BaseUrl.TrimEnd('/')}/responses");
        httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", options.ApiKey);
        httpRequest.Content = JsonContent.Create(CreatePayload(request), options: JsonOptions);

        using var response = await httpClient.SendAsync(httpRequest, cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"OpenAI Responses API request failed with {(int)response.StatusCode}: {json}");
        }

        return OpenAiResponseParser.ParsePlan(json);
    }

    private object CreatePayload(OpenAiPlanningRequest request)
    {
        if (request.ToolInvocations.Count > 0)
        {
            return new
            {
                model = options.Model,
                instructions = options.SystemInstructions,
                input = CreateFinalAnswerPrompt(request),
                tools = Array.Empty<object>()
            };
        }

        return new
        {
            model = options.Model,
            instructions = options.SystemInstructions,
            input = request.UserMessage,
            tools = request.Tools.Select(OpenAiToolCatalog.ToResponsesTool).ToArray()
        };
    }

    private static string CreateFinalAnswerPrompt(OpenAiPlanningRequest request)
    {
        var toolResults = string.Join(
            Environment.NewLine,
            request.ToolInvocations.Select(tool =>
                $"- {tool.Name}: {tool.ResultSummary}; arguments={JsonSerializer.Serialize(tool.Arguments)}"));

        return $"""
        Customer message:
        {request.UserMessage}

        Trusted backend tool results:
        {toolResults}

        Write the final customer-facing answer. Do not mention internal tool names.
        """;
    }
}
