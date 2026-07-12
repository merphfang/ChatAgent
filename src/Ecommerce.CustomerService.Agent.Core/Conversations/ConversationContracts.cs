using Ecommerce.CustomerService.Agent.Core.Agent;

namespace Ecommerce.CustomerService.Agent.Core.Conversations;

public interface IConversationStore
{
    Task AppendAsync(ConversationMessage message, CancellationToken cancellationToken);

    Task<IReadOnlyList<ConversationMessage>> GetRecentAsync(
        string tenantId,
        string conversationId,
        int take,
        CancellationToken cancellationToken);
}

public sealed record ConversationMessage(
    string TenantId,
    string ConversationId,
    string Role,
    string Content,
    DateTimeOffset CreatedAt)
{
    public static ConversationMessage FromUser(AgentRequest request)
    {
        return new ConversationMessage(
            request.TenantId,
            request.ConversationId,
            "user",
            request.Message,
            DateTimeOffset.UtcNow);
    }

    public static ConversationMessage FromAssistant(AgentRequest request, AgentResponse response)
    {
        return new ConversationMessage(
            request.TenantId,
            request.ConversationId,
            "assistant",
            response.Reply,
            DateTimeOffset.UtcNow);
    }
}

public sealed class InMemoryConversationStore : IConversationStore
{
    private readonly List<ConversationMessage> _messages = [];

    public Task AppendAsync(ConversationMessage message, CancellationToken cancellationToken)
    {
        lock (_messages)
        {
            _messages.Add(message);
        }

        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<ConversationMessage>> GetRecentAsync(
        string tenantId,
        string conversationId,
        int take,
        CancellationToken cancellationToken)
    {
        lock (_messages)
        {
            var recent = _messages
                .Where(message => message.TenantId == tenantId && message.ConversationId == conversationId)
                .OrderByDescending(message => message.CreatedAt)
                .Take(take)
                .Reverse()
                .ToArray();

            return Task.FromResult<IReadOnlyList<ConversationMessage>>(recent);
        }
    }
}
