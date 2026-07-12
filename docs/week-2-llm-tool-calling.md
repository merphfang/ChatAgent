# Week 2: LLM Tool Calling

Week 2 converts the project from a rule-only agent into an LLM-ready tool-calling agent.

## What Changed

- `IAgentPlanner` was added as the decision layer.
- `DeterministicAgentPlanner` is currently commented out so the learning path can focus on Live Mode OpenAI tool calling.
- `OpenAiToolCallingPlanner` delegates tool choice to the OpenAI Responses API when live mode is enabled.
- `OpenAiResponsesClient` sends tool schemas to `/v1/responses` and parses either function calls or final text answers.
- `OpenAiToolCatalog` defines the callable tools exposed to the model.
- `prompts/ecommerce-support-agent.md` stores the system instructions sent to the model.

## Runtime Flow In Live Mode

```text
Customer message
 -> /api/chat
 -> EcommerceSupportAgent
 -> OpenAiToolCallingPlanner
 -> OpenAI Responses API with tool schemas
 -> Model returns function_call
 -> Backend executes approved tool
 -> ToolInvocation is recorded
 -> OpenAI writes final customer answer from trusted tool result
 -> API returns ChatResponse
```

## Key Files

- `src/Ecommerce.CustomerService.Agent.Core/Agent/EcommerceSupportAgent.cs`
- `src/Ecommerce.CustomerService.Agent.Core/Agent/IAgentPlanner.cs`
- `src/Ecommerce.CustomerService.Agent.Core/Agent/DeterministicAgentPlanner.cs` is parked/commented for now.
- `src/Ecommerce.CustomerService.Agent.Core/Agent/AgentPlan.cs`
- `src/Ecommerce.CustomerService.Agent.Core/OpenAi/OpenAiToolCallingPlanner.cs`
- `src/Ecommerce.CustomerService.Agent.Core/OpenAi/OpenAiResponsesClient.cs`
- `src/Ecommerce.CustomerService.Agent.Core/OpenAi/OpenAiToolCatalog.cs`
- `src/Ecommerce.CustomerService.Agent.Core/OpenAi/OpenAiResponseParser.cs`
- `src/Ecommerce.CustomerService.Agent.Api/Program.cs`
- `tests/Ecommerce.CustomerService.Agent.Tests/Program.cs`

## Learning Points

- The LLM chooses a tool; the backend executes only known tools.
- Tool schemas are contracts between the model and backend code.
- Tool invocation records make model behavior auditable.
- Live LLM calls stay behind interfaces so deterministic tests remain fast and reliable.
- API keys must come from environment variables, user secrets, or a secret store, not committed config.
- Markdown prompt files guide model behavior, but backend code must still enforce security and business rules.

## Try It

Run deterministic mode:

```powershell
dotnet run --project src\Ecommerce.CustomerService.Agent.Api\Ecommerce.CustomerService.Agent.Api.csproj
```

Run live mode:

```powershell
$env:OPENAI_API_KEY = "your-api-key"
$env:OpenAI__Mode = "Live"
$env:OpenAI__Model = "gpt-5.6"
dotnet run --project src\Ecommerce.CustomerService.Agent.Api\Ecommerce.CustomerService.Agent.Api.csproj
```

Send:

```json
{
  "tenantId": "demo",
  "conversationId": "week2-1",
  "customerId": "cus-1001",
  "message": "Where is order ORD-1001?"
}
```

Expected concept:

```text
OpenAI chooses get_order_status.
Backend executes DemoCommerceConnector.GetOrderStatusAsync.
OpenAI writes the final answer from the returned tool result.
The API response includes toolInvocations for audit.
```
