using System.Text.RegularExpressions;

namespace Ecommerce.CustomerService.Agent.Core.Knowledge;

public sealed class MarkdownKnowledgeBase(string rootPath, int maxResults = 3) : IKnowledgeBase
{
    private static readonly Regex HeadingRegex = new(@"^#{1,6}\s+(?<title>.+)$", RegexOptions.Compiled);
    private static readonly char[] Separators = [' ', '\t', '\r', '\n', ',', '.', '?', '!', ':', ';', '-', '_', '/', '\\', '(', ')', '[', ']'];

    public Task<IReadOnlyList<KnowledgeDocument>> SearchAsync(
        string tenantId,
        string query,
        CancellationToken cancellationToken)
    {
        if (!Directory.Exists(rootPath))
        {
            return Task.FromResult<IReadOnlyList<KnowledgeDocument>>([]);
        }

        var queryTerms = Tokenize(query);
        if (queryTerms.Count == 0)
        {
            return Task.FromResult<IReadOnlyList<KnowledgeDocument>>([]);
        }

        var matches = Directory
            .EnumerateFiles(rootPath, "*.md", SearchOption.AllDirectories)
            .SelectMany(ReadChunks)
            .Select(chunk => Score(chunk, queryTerms))
            .Where(scored => scored.Score > 0)
            .OrderByDescending(scored => scored.Score)
            .ThenBy(scored => scored.Document.SourceId, StringComparer.OrdinalIgnoreCase)
            .Take(maxResults)
            .Select(scored => scored.Document with { Confidence = Math.Min(0.99, scored.Score / 10.0) })
            .ToArray();

        return Task.FromResult<IReadOnlyList<KnowledgeDocument>>(matches);
    }

    private static IEnumerable<KnowledgeDocument> ReadChunks(string filePath)
    {
        var sourceId = Path.GetFileNameWithoutExtension(filePath);
        var fileTitle = ToTitle(sourceId);
        var currentTitle = fileTitle;
        var lines = new List<string>();
        var chunkIndex = 0;

        foreach (var line in File.ReadLines(filePath))
        {
            var heading = HeadingRegex.Match(line);

            if (heading.Success)
            {
                foreach (var chunk in Flush())
                {
                    yield return chunk;
                }

                currentTitle = heading.Groups["title"].Value.Trim();
                continue;
            }

            lines.Add(line);
        }

        foreach (var chunk in Flush())
        {
            yield return chunk;
        }

        IEnumerable<KnowledgeDocument> Flush()
        {
            var content = string.Join(Environment.NewLine, lines).Trim();
            lines.Clear();

            if (string.IsNullOrWhiteSpace(content))
            {
                yield break;
            }

            var title = string.IsNullOrWhiteSpace(currentTitle) ? fileTitle : currentTitle;
            yield return new KnowledgeDocument(
                SourceId: chunkIndex == 0 ? sourceId : $"{sourceId}#{chunkIndex}",
                Title: title,
                Content: content,
                Confidence: 0);

            chunkIndex++;
        }
    }

    private static ScoredDocument Score(KnowledgeDocument document, IReadOnlySet<string> queryTerms)
    {
        var titleTerms = Tokenize(document.Title);
        var contentTerms = Tokenize(document.Content);
        var score = 0;

        foreach (var term in queryTerms)
        {
            if (titleTerms.Contains(term))
            {
                score += 3;
            }

            if (contentTerms.Contains(term))
            {
                score += 1;
            }
        }

        return new ScoredDocument(document, score);
    }

    private static IReadOnlySet<string> Tokenize(string value)
    {
        var terms = value
            .Split(Separators, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(NormalizeTerm)
            .Where(term => term.Length > 2)
            .Where(term => !StopWords.Contains(term))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return terms;
    }

    private static string NormalizeTerm(string term)
    {
        var normalized = term.ToLowerInvariant();

        if (normalized.EndsWith("ing", StringComparison.OrdinalIgnoreCase) && normalized.Length > 5)
        {
            normalized = normalized[..^3];
        }

        if (normalized.EndsWith('s') && normalized.Length > 3)
        {
            normalized = normalized[..^1];
        }

        return normalized;
    }

    private static string ToTitle(string sourceId)
    {
        return string.Join(' ', sourceId.Split(['-', '_'], StringSplitOptions.RemoveEmptyEntries))
            .Trim();
    }

    private sealed record ScoredDocument(KnowledgeDocument Document, int Score);

    private static readonly IReadOnlySet<string> StopWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "the",
        "and",
        "for",
        "you",
        "your",
        "how",
        "what",
        "when",
        "where",
        "can",
        "with",
        "that",
        "this",
        "from",
        "into",
        "about",
        "have",
        "need"
    };
}
