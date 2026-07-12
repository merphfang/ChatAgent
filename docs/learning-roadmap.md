# Backend AI Agent Engineer Roadmap

## Milestone 1: Basic Chat API

- Understand ASP.NET Core Minimal APIs.
- Understand request/response DTOs and dependency injection.
- Run `/api/chat` in deterministic local mode.
- Inspect saved conversation messages.

## Milestone 2: Tool-Using Agent

- Study function/tool calling concepts.
- Add tools such as `update_shipping_address`, `cancel_order`, and `create_return_request`.
- Keep authorization and business rules in backend code.
- Add tests for expected tool selection and denial paths.
- See `docs/week-2-llm-tool-calling.md` for the first LLM planner implementation.

## Milestone 3: Knowledge Agent

- Replace `DemoKnowledgeBase` with vector retrieval or OpenAI file search.
- Add policy snippets, product FAQs, warranty docs, and support playbooks.
- Evaluate answer groundedness and citation quality.
- See `docs/week-3-markdown-rag.md` for the local Markdown RAG implementation.
- See `docs/week-4-openai-vector-rag.md` for the OpenAI vector-store provider.

## Milestone 4: Production-Grade Agent

- Replace in-memory conversation storage with SQL Server.
- Replace in-memory session cache with Redis.
- Add rate limiting, idempotency keys, structured logs, tracing, and cost metrics.
- Add human handoff queue and admin-configurable prompts.

## Milestone 5: Client Template

- Add tenant configuration.
- Add connector packages for Shopify, WooCommerce, CRM, ticketing, and custom ERP systems.
- Build a demo chat widget and admin dashboard.
- Package demo scripts and interview talking points.
