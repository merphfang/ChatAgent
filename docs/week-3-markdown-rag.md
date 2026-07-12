# Week 3: Markdown RAG

RAG means retrieval-augmented generation:

```text
Customer question
 -> retrieve relevant company knowledge
 -> inject retrieved context into the answer path
 -> return answer with citations
```

## What This Project Implements

- `MarkdownKnowledgeBase` reads `.md` files from a configured folder.
- Markdown files are split into chunks by headings.
- Query terms are matched against chunk titles and content.
- The best chunks are returned as `KnowledgeDocument` values.
- `EcommerceSupportAgent` converts retrieved documents into `KnowledgeCitation` records.
- The API response includes citations so answers are auditable.

## Important Files

- `src/Ecommerce.CustomerService.Agent.Core/Knowledge/MarkdownKnowledgeBase.cs`
- `src/Ecommerce.CustomerService.Agent.Core/Knowledge/KnowledgeContracts.cs`
- `knowledge/enercare/billing.md`
- `knowledge/enercare/appointments.md`
- `knowledge/enercare/services.md`
- `src/Ecommerce.CustomerService.Agent.Api/appsettings.json`

## Prompt Rules vs Knowledge Files

Prompt files tell the LLM how to behave:

```text
prompts/ecommerce-support-agent.md
```

Knowledge files provide company facts:

```text
knowledge/enercare/*.md
```

Do not mix them up. Prompt files are instructions. Knowledge files are evidence.

## Current Limitation

This is lexical Markdown retrieval, not vector search yet. It is intentionally simple for learning. Later, replace `MarkdownKnowledgeBase` with an embedding/vector implementation or OpenAI file search while keeping the `IKnowledgeBase` interface.

## OpenAI Vector Store Option

The project now also includes `OpenAiVectorStoreKnowledgeBase`.

It keeps the same interface:

```csharp
public interface IKnowledgeBase
{
    Task<IReadOnlyList<KnowledgeDocument>> SearchAsync(
        string tenantId,
        string query,
        CancellationToken cancellationToken);
}
```

The implementation calls:

```text
POST /vector_stores/{vector_store_id}/search
```

and maps returned chunks into `KnowledgeDocument` records.

Enable it with:

```powershell
$env:OPENAI_API_KEY = "your-api-key"
$env:Knowledge__Provider = "OpenAI"
$env:Knowledge__OpenAI__VectorStoreId = "vs_your_vector_store_id"
```

Local development can stay on Markdown:

```json
"Knowledge": {
  "Provider": "Markdown",
  "Path": "..\\..\\knowledge\\enercare"
}
```

Production can switch to OpenAI:

```json
"Knowledge": {
  "Provider": "OpenAI",
  "OpenAI": {
    "VectorStoreId": "vs_your_vector_store_id",
    "MaxResults": 3
  }
}
```

The rest of the agent does not change.
