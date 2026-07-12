using Ecommerce.CustomerService.Agent.Core.Agent;
using Ecommerce.CustomerService.Agent.Core.Conversations;
using Ecommerce.CustomerService.Agent.Core.Knowledge;
using Ecommerce.CustomerService.Agent.Core.OpenAi;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.CustomerService.Agent.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class CustomerServiceAgentController(
    EcommerceSupportAgent agent,
    IConversationStore conversationStore,
    IConfiguration configuration,
    OpenAiAgentOptions openAiOptions) : ControllerBase
{
    [HttpPost("chat")]
    [ProducesResponseType<ChatResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ChatResponse>> ChatAsync(
        ChatRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return Problem(
                detail: "Message is required.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var tenantId = string.IsNullOrWhiteSpace(request.TenantId)
            ? configuration["Agent:TenantId"] ?? "demo"
            : request.TenantId;

        var conversationId = string.IsNullOrWhiteSpace(request.ConversationId)
            ? Guid.NewGuid().ToString("n")
            : request.ConversationId;

        var customerId = string.IsNullOrWhiteSpace(request.CustomerId)
            ? "anonymous"
            : request.CustomerId;

        var response = await agent.HandleAsync(
            new AgentRequest(tenantId, conversationId, customerId, request.Message),
            cancellationToken);

        return Ok(ChatResponse.FromAgentResponse(response));
    }

    [HttpGet("conversations/{tenantId}/{conversationId}/messages")]
    [ProducesResponseType<IReadOnlyList<ConversationMessageResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ConversationMessageResponse>>> GetConversationMessagesAsync(
        string tenantId,
        string conversationId,
        CancellationToken cancellationToken)
    {
        var messages = await conversationStore.GetRecentAsync(tenantId, conversationId, 25, cancellationToken);
        return Ok(messages.Select(ConversationMessageResponse.FromMessage).ToArray());
    }

    [HttpGet("tools")]
    [ProducesResponseType<IReadOnlyList<ToolDefinition>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<ToolDefinition>> GetTools()
    {
        var tools = OpenAiToolCatalog.All
            .Select(tool => new ToolDefinition(tool.Name, tool.Description))
            .ToArray();

        return Ok(tools);
    }

    [HttpGet("runtime")]
    [ProducesResponseType<RuntimeResponse>(StatusCodes.Status200OK)]
    public ActionResult<RuntimeResponse> GetRuntime()
    {
        return Ok(new RuntimeResponse(
            openAiOptions.Mode,
            openAiOptions.Model,
            OpenAiConfigured: !string.IsNullOrWhiteSpace(openAiOptions.ApiKey),
            SystemInstructionsCharacters: openAiOptions.SystemInstructions.Length));
    }
}

public sealed record ChatRequest(
    string? TenantId,
    string? ConversationId,
    string? CustomerId,
    string Message);

public sealed record ChatResponse(
    string ConversationId,
    string Reply,
    bool RequiresHuman,
    IReadOnlyList<ToolInvocation> ToolInvocations,
    IReadOnlyList<KnowledgeCitation> Citations)
{
    public static ChatResponse FromAgentResponse(AgentResponse response)
    {
        return new ChatResponse(
            response.ConversationId,
            response.Reply,
            response.RequiresHuman,
            response.ToolInvocations,
            response.Citations);
    }
}

public sealed record ConversationMessageResponse(
    string Role,
    string Content,
    DateTimeOffset CreatedAt)
{
    public static ConversationMessageResponse FromMessage(ConversationMessage message)
    {
        return new ConversationMessageResponse(message.Role, message.Content, message.CreatedAt);
    }
}

public sealed record ToolDefinition(string Name, string Description);

public sealed record RuntimeResponse(
    string OpenAiMode,
    string Model,
    bool OpenAiConfigured,
    int SystemInstructionsCharacters);
