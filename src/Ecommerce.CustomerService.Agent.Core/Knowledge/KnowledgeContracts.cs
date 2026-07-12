namespace Ecommerce.CustomerService.Agent.Core.Knowledge;

public interface IKnowledgeBase
{
    Task<IReadOnlyList<KnowledgeDocument>> SearchAsync(
        string tenantId,
        string query,
        CancellationToken cancellationToken);
}

public sealed record KnowledgeDocument(
    string SourceId,
    string Title,
    string Content,
    double Confidence);

public sealed record KnowledgeCitation(
    string SourceId,
    string Title,
    double Confidence)
{
    public static KnowledgeCitation FromDocument(KnowledgeDocument document)
    {
        return new KnowledgeCitation(document.SourceId, document.Title, document.Confidence);
    }
}

public sealed class DemoKnowledgeBase : IKnowledgeBase
{
    private static readonly IReadOnlyList<KnowledgeDocument> Documents =
    [
        new(
            SourceId: "returns-policy",
            Title: "Return policy",
            Content: "Most items can be returned within 30 days of delivery when they are unused and in original packaging.",
            Confidence: 0.94),
        new(
            SourceId: "shipping-policy",
            Title: "Shipping policy",
            Content: "Standard shipping usually arrives in 3 to 5 business days. Expedited shipping usually arrives in 1 to 2 business days.",
            Confidence: 0.91),
        new(
            SourceId: "warranty-policy",
            Title: "Warranty policy",
            Content: "Electronics include a one-year limited warranty covering manufacturing defects.",
            Confidence: 0.88)
    ];

    public Task<IReadOnlyList<KnowledgeDocument>> SearchAsync(
        string tenantId,
        string query,
        CancellationToken cancellationToken)
    {
        if (query.Contains("return", StringComparison.OrdinalIgnoreCase) ||
            query.Contains("refund", StringComparison.OrdinalIgnoreCase) ||
            query.Contains("exchange", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult<IReadOnlyList<KnowledgeDocument>>([Documents[0]]);
        }

        if (query.Contains("shipping", StringComparison.OrdinalIgnoreCase) ||
            query.Contains("delivery", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult<IReadOnlyList<KnowledgeDocument>>([Documents[1]]);
        }

        if (query.Contains("warranty", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult<IReadOnlyList<KnowledgeDocument>>([Documents[2]]);
        }

        var terms = query.Split([' ', '\t', '\r', '\n', ',', '.', '?', '!', ':', ';'], StringSplitOptions.RemoveEmptyEntries);
        var matches = Documents
            .Where(document => terms.Any(term =>
                document.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                document.Content.Contains(term, StringComparison.OrdinalIgnoreCase)))
            .OrderByDescending(document => document.Confidence)
            .Take(2)
            .ToArray();

        return Task.FromResult<IReadOnlyList<KnowledgeDocument>>(matches.Length > 0 ? matches : [Documents[1]]);
    }
}
