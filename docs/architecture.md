# Architecture

```mermaid
flowchart LR
    Customer["Customer Chat UI"] --> Api["ASP.NET Core Controller API"]
    Api --> Agent["EcommerceSupportAgent"]
    Agent --> Commerce["Commerce Connector"]
    Agent --> Knowledge["Knowledge Base / RAG"]
    Agent --> Store["Conversation Store"]
    Agent --> Cache["Session Cache"]
    Agent --> OpenAI["OpenAI Responses API Boundary"]
    Commerce --> Systems["Shopify / WooCommerce / ERP / CRM"]
    Knowledge --> Policies["Policies / FAQs / Product Docs"]
    Store --> Sql["SQL Server"]
    Cache --> Redis["Redis"]
```

## Runtime Flow

1. `/api/chat` receives tenant, customer, conversation, and message.
2. The agent writes the user message to the conversation store.
3. `OpenAiToolCallingPlanner` sends the customer message plus tool schemas to the OpenAI Responses API.
4. The model chooses an approved tool such as `get_order_status`, `get_return_eligibility`, `search_knowledge`, or `handoff_to_human`.
5. Backend tools enforce business rules and return structured results.
6. The agent sends trusted tool results back to OpenAI so the model can write the final customer-facing answer.
7. The response includes visible reply text plus tool invocations and citations for audit and evaluation.
8. The assistant message is written back to the conversation store.

## Design Principles

- Backend tools own business actions; the model must not invent order, refund, or account state.
- Knowledge answers include citations so support-policy behavior can be tested.
- SQL Server stores durable tenant, conversation, audit, evaluation, and configuration data.
- Redis stores fast session, rate-limit, idempotency, and recent-context data.
- OpenAI integration is behind an interface so local tests remain deterministic.
