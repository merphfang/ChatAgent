# Ecommerce Customer Service AI Agent

Reference backend template for building ecommerce customer-service agents with ASP.NET Core, OpenAI-ready orchestration, SQL Server-oriented persistence boundaries, Redis-oriented cache boundaries, tool calling, policy retrieval, and evaluation-friendly tests.

## What Is Implemented

- ASP.NET Core `net10.0` controller-based API with `/api/chat`, `/api/tools`, `/api/runtime`, conversation inspection, and `/health`.
- Core agent orchestration for order status, return eligibility, policy answers, and human handoff.
- Live OpenAI Responses API tool-calling planner path.
- Markdown-based agent instructions in `prompts/ecommerce-support-agent.md`.
- Local Markdown RAG knowledge source configured from `knowledge/enercare`.
- Tool invocation records so every backend action is auditable.
- Knowledge citations for policy-grounded answers.
- Interfaces for commerce connectors, conversation storage, session cache, knowledge retrieval, and OpenAI Responses integration.
- Scripted/offline behavior tests so the template can verify core behavior without live OpenAI calls.
- Console-based behavior tests that require no NuGet test packages.

## Run Locally

```powershell
dotnet build
dotnet run --project src\Ecommerce.CustomerService.Agent.Api\Ecommerce.CustomerService.Agent.Api.csproj
```

Send a chat request:

```http
POST http://localhost:5000/api/chat
Content-Type: application/json

{
  "tenantId": "demo",
  "conversationId": "demo-1",
  "customerId": "cus-1001",
  "message": "Where is order ORD-1001?"
}
```

Run behavior tests:

```powershell
dotnet run --project tests\Ecommerce.CustomerService.Agent.Tests\Ecommerce.CustomerService.Agent.Tests.csproj
```

## SQL Server Data Store

The API now registers `EcommerceAgentDbContext` from the Data project and stores conversation messages through EF Core.

Development connection string:

```json
"SqlServer": "Server=.\\SQLEXPRESS;Database=EcommerceAgent;User Id=<user>;Password=<password>;MultipleActiveResultSets=True;PersistSecurityInfo=True;TrustServerCertificate=True;Encrypt=False"
```

Create/update the database:

```powershell
dotnet ef database update --project src\Ecommerce.CustomerService.Agent.Data\Ecommerce.CustomerService.Agent.Data.csproj --startup-project src\Ecommerce.CustomerService.Agent.Api\Ecommerce.CustomerService.Agent.Api.csproj --context EcommerceAgentDbContext
```

For production/client projects, move the connection string to environment variables, user secrets, Azure Key Vault, or another secret store.

## Enable Live OpenAI Tool Calling

The API is currently focused on Live Mode tool calling. Set these values outside source control:

```powershell
$env:OPENAI_API_KEY = "your-api-key"
$env:OpenAI__Mode = "Live"
$env:OpenAI__Model = "gpt-5.6"
dotnet run --project src\Ecommerce.CustomerService.Agent.Api\Ecommerce.CustomerService.Agent.Api.csproj
```

Live mode sends the customer message and tool schemas to the OpenAI Responses API. If the model requests a tool, the backend executes the approved commerce or knowledge tool, records the invocation, and asks the model to write the final customer-facing answer from the trusted tool result.

## Customize Agent Rules

The default LLM rules live in:

```text
prompts/ecommerce-support-agent.md
```

`appsettings.json` points to that file with:

```json
"SystemInstructionsPath": "..\\..\\prompts\\ecommerce-support-agent.md"
```

Use Markdown prompt files for LLM behavior rules such as when to ask for an order number, when to call tools, and how to phrase customer-facing answers. Keep security and business enforcement in backend code.

## Customize Company Knowledge

The local RAG provider reads Markdown files from:

```text
knowledge/enercare
```

`appsettings.json` selects that source with:

```json
"Knowledge": {
  "Provider": "Markdown",
  "Path": "..\\..\\knowledge\\enercare"
}
```

Add client-approved knowledge files there, such as `billing.md`, `appointments.md`, `services.md`, and policy documents. The app chunks and searches those files, then returns citations in the chat response.

To switch from local Markdown search to OpenAI vector-store search, set:

```powershell
$env:OPENAI_API_KEY = "your-api-key"
$env:Knowledge__Provider = "OpenAI"
$env:Knowledge__OpenAI__VectorStoreId = "vs_your_vector_store_id"
```

The agent still uses the same `IKnowledgeBase` interface. Only the registered provider changes.

## Next Production Adapters

The current template keeps infrastructure behind interfaces. For a live client project, replace:

- `InMemoryConversationStore` with SQL Server persistence.
- `InMemorySessionCache` with Redis.
- `DemoCommerceConnector` with Shopify, WooCommerce, ERP, CRM, WMS, or custom ecommerce APIs.
- `DeterministicAgentResponder` with a richer OpenAI final-response path, streaming, and production observability.

## Portfolio Story

Use this repository to demonstrate backend AI-agent engineering: deterministic tool boundaries, guardrails, business-system integration, auditability, tests, and production migration paths.
