# AGENTS.md

## Project Purpose

This repository is a reference ecommerce customer-service AI agent template.

The goal is to teach and demonstrate production AI-agent engineering using:

- ASP.NET Core
- OpenAI Responses API
- tool calling
- deterministic backend tools
- SQL Server persistence boundaries
- Redis cache boundaries
- RAG / knowledge grounding
- human handoff
- audit logs
- behavior/evaluation tests

## Agent Engineering Principles

When working in this repository, follow these principles:

1. The LLM may reason, classify intent, choose tools, and compose customer-friendly replies.
2. The backend must own facts, permissions, validation, business rules, and side effects.
3. The LLM must never invent order status, tracking numbers, refund status, customer data, delivery dates, or policy exceptions.
4. Every backend tool call must be represented as an auditable `ToolInvocation`.
5. Customer-service answers that depend on policy should be grounded in retrieved knowledge and should include citations internally.
6. Tests should validate behavior, tool choice, safety, and grounding rather than only exact wording.
7. Live OpenAI calls must stay behind interfaces so deterministic tests can run offline.
8. Secrets such as API keys must never be committed to source control.

## LLM Tool-Calling Rules

The ecommerce support agent exposes these tools:

- `get_order_status`
- `get_return_eligibility`
- `handoff_to_human`

When implementing or modifying tool-calling logic:

1. If the customer asks about order status and provides an order number, the LLM should choose `get_order_status`.
2. If the customer asks about order status but does not provide an order number, the LLM should ask for the order number before any tool call.
3. If the customer asks about returns, refunds, or exchanges and provides an order number, the LLM should choose `get_return_eligibility`.
4. If the customer asks about returns, refunds, or exchanges but does not provide an order number, the LLM should ask for the order number before any tool call.
5. If the customer explicitly asks for a human, person, supervisor, representative, or agent, the LLM should choose `handoff_to_human`.
6. If the customer asks for a high-risk action, such as refunding money, changing an address, cancelling an order, or modifying account data, the LLM must not claim the action happened unless a backend tool confirms it.
7. If a required tool argument is missing, ask one short follow-up question.
8. If a tool name is unknown or unavailable, do not execute it. Return a safe fallback or hand off to a human.

## Backend Tool Rules

Backend tools must enforce business rules even when the LLM requests a tool call.

For every tool call:

1. Validate required arguments.
2. Validate tenant context.
3. Validate customer ownership.
4. Execute only known tools.
5. Record the tool name, arguments, and result summary.
6. Return only safe customer-facing facts to the final response path.

The LLM suggests tool usage. The backend decides whether and how to execute it.

## OpenAI Integration Rules

The OpenAI integration lives behind:

```csharp
IOpenAiResponsesClient
IAgentPlanner