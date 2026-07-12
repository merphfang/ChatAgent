using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Ecommerce.CustomerService.Agent.Core.Knowledge;

public sealed record OpenAiVectorStoreOptions(
    string VectorStoreId,
    string? ApiKey,
    string BaseUrl = "https://api.openai.com/v1",
    int MaxResults = 3);

public sealed class OpenAiVectorStoreKnowledgeBase(
    HttpClient httpClient,
    OpenAiVectorStoreOptions options) : IKnowledgeBase
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public async Task<IReadOnlyList<KnowledgeDocument>> SearchAsync(
        string tenantId,
        string query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(options.ApiKey) ||
            string.IsNullOrWhiteSpace(options.VectorStoreId) ||
            string.IsNullOrWhiteSpace(query))
        {
            return [];
        }

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"{options.BaseUrl.TrimEnd('/')}/vector_stores/{options.VectorStoreId}/search");

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", options.ApiKey);
        request.Content = JsonContent.Create(new
        {
            query,
            max_num_results = options.MaxResults
        }, options: JsonOptions);

        using var response = await httpClient.SendAsync(request, cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"OpenAI vector store search failed with {(int)response.StatusCode}: {json}");
        }

        return OpenAiVectorStoreSearchParser.Parse(json, options.MaxResults);
    }
}

public static class OpenAiVectorStoreSearchParser
{
    public static IReadOnlyList<KnowledgeDocument> Parse(string json, int maxResults)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        var data = ReadResultArray(root);

        if (data.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        return data
            .EnumerateArray()
            .Take(maxResults)
            .Select(ParseResult)
            .Where(result => !string.IsNullOrWhiteSpace(result.Content))
            .ToArray();
    }

    private static JsonElement ReadResultArray(JsonElement root)
    {
        if (root.TryGetProperty("data", out var data))
        {
            return data;
        }

        if (root.TryGetProperty("results", out var results))
        {
            return results;
        }

        return default;
    }

    private static KnowledgeDocument ParseResult(JsonElement result)
    {
        var filename = ReadString(result, "filename");
        var fileId = ReadString(result, "file_id");
        var score = ReadDouble(result, "score");
        var content = ReadContent(result);
        var title = string.IsNullOrWhiteSpace(filename) ? fileId : filename;
        var sourceId = Path.GetFileNameWithoutExtension(title);

        return new KnowledgeDocument(
            SourceId: string.IsNullOrWhiteSpace(sourceId) ? fileId : sourceId,
            Title: title,
            Content: content,
            Confidence: score);
    }

    private static string ReadContent(JsonElement result)
    {
        if (!result.TryGetProperty("content", out var content) ||
            content.ValueKind != JsonValueKind.Array)
        {
            return string.Empty;
        }

        var chunks = content
            .EnumerateArray()
            .Select(item => ReadString(item, "text"))
            .Where(text => !string.IsNullOrWhiteSpace(text));

        return string.Join(Environment.NewLine, chunks);
    }

    private static string ReadString(JsonElement element, string propertyName)
    {
        return element.TryGetProperty(propertyName, out var property) && property.ValueKind == JsonValueKind.String
            ? property.GetString() ?? string.Empty
            : string.Empty;
    }

    private static double ReadDouble(JsonElement element, string propertyName)
    {
        return element.TryGetProperty(propertyName, out var property) && property.TryGetDouble(out var value)
            ? value
            : 0;
    }
}
