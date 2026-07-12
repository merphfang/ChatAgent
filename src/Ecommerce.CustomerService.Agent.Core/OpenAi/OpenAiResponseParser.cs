using System.Text.Json;
using Ecommerce.CustomerService.Agent.Core.Agent;

namespace Ecommerce.CustomerService.Agent.Core.OpenAi;

public static class OpenAiResponseParser
{
    public static AgentPlan ParsePlan(string json)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        if (root.TryGetProperty("output", out var output) && output.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in output.EnumerateArray())
            {
                if (item.TryGetProperty("type", out var type) &&
                    type.GetString()?.Equals("function_call", StringComparison.OrdinalIgnoreCase) == true)
                {
                    return ParseFunctionCall(item);
                }
            }

            var messageText = TryReadMessageText(output);
            if (!string.IsNullOrWhiteSpace(messageText))
            {
                return AgentPlan.Answer(messageText);
            }
        }

        if (root.TryGetProperty("output_text", out var outputText))
        {
            return AgentPlan.Answer(outputText.GetString() ?? string.Empty);
        }

        return AgentPlan.Answer(string.Empty);
    }

    private static AgentPlan ParseFunctionCall(JsonElement item)
    {
        var name = item.GetProperty("name").GetString() ?? string.Empty;
        var argumentsJson = item.TryGetProperty("arguments", out var arguments)
            ? arguments.GetString() ?? "{}"
            : "{}";

        var parsed = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(argumentsJson) ?? [];
        var normalized = parsed.ToDictionary(
            pair => pair.Key,
            pair => pair.Value.ValueKind == JsonValueKind.String
                ? pair.Value.GetString() ?? string.Empty
                : pair.Value.GetRawText());

        return AgentPlan.CallTool(name, normalized);
    }

    private static string TryReadMessageText(JsonElement output)
    {
        foreach (var item in output.EnumerateArray())
        {
            if (!item.TryGetProperty("type", out var type) ||
                type.GetString()?.Equals("message", StringComparison.OrdinalIgnoreCase) != true ||
                !item.TryGetProperty("content", out var content) ||
                content.ValueKind != JsonValueKind.Array)
            {
                continue;
            }

            foreach (var contentItem in content.EnumerateArray())
            {
                if (contentItem.TryGetProperty("type", out var contentType) &&
                    contentType.GetString()?.Equals("output_text", StringComparison.OrdinalIgnoreCase) == true &&
                    contentItem.TryGetProperty("text", out var text))
                {
                    return text.GetString() ?? string.Empty;
                }
            }
        }

        return string.Empty;
    }
}
