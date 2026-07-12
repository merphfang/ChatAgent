# Week 4: OpenAI Vector Store RAG

Week 4 replaces local Markdown lexical search with OpenAI vector-store search while preserving the same `IKnowledgeBase` contract.

## Why This Matters

Markdown RAG is useful for learning, but it only matches words. Vector search can match meaning:

```text
"How do I get my bill?"
```

can match:

```text
"Customers can download recent invoices from the Billing overview page."
```

even if the exact words differ.

## Current Architecture

```text
EcommerceSupportAgent
 -> IKnowledgeBase
 -> MarkdownKnowledgeBase OR OpenAiVectorStoreKnowledgeBase
 -> KnowledgeDocument[]
 -> KnowledgeCitation[]
```

The agent does not know which retrieval provider is used.

## Provider Selection

Local default:

```json
"Knowledge": {
  "Provider": "Markdown",
  "Path": "..\\..\\knowledge\\enercare"
}
```

OpenAI vector store:

```powershell
$env:OPENAI_API_KEY = "your-api-key"
$env:Knowledge__Provider = "OpenAI"
$env:Knowledge__OpenAI__VectorStoreId = "vs_your_vector_store_id"
```

## Implementation Notes

- `OpenAiVectorStoreKnowledgeBase` calls OpenAI vector-store search.
- `OpenAiVectorStoreSearchParser` converts search results to `KnowledgeDocument`.
- `KnowledgeCitation` still works the same way.
- Tests verify parser behavior without making live OpenAI calls.

## Production Setup Still Needed

This implementation assumes a vector store already exists and has files uploaded/indexed.

For a complete production flow, add a knowledge-ingestion job that:

1. Reads approved company Markdown/PDF/docs.
2. Uploads files to OpenAI.
3. Adds files to a vector store.
4. Waits until indexing is complete.
5. Stores the vector store ID in configuration.
