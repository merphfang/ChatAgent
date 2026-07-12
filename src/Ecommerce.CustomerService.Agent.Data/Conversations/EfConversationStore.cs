using Ecommerce.CustomerService.Agent.Core.Conversations;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.CustomerService.Agent.Data.Conversations;

public sealed class EfConversationStore(EcommerceAgentDbContext dbContext) : IConversationStore
{
    public async Task AppendAsync(ConversationMessage message, CancellationToken cancellationToken)
    {
        dbContext.ConversationMessages.Add(new ConversationMessageEntity
        {
            TenantId = message.TenantId,
            ConversationId = message.ConversationId,
            Role = message.Role,
            Content = message.Content,
            CreatedAt = message.CreatedAt
        });

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ConversationMessage>> GetRecentAsync(
        string tenantId,
        string conversationId,
        int take,
        CancellationToken cancellationToken)
    {
        var messages = await dbContext.ConversationMessages
            .AsNoTracking()
            .Where(message => message.TenantId == tenantId && message.ConversationId == conversationId)
            .OrderByDescending(message => message.CreatedAt)
            .Take(take)
            .OrderBy(message => message.CreatedAt)
            .Select(message => new ConversationMessage(
                message.TenantId,
                message.ConversationId,
                message.Role,
                message.Content,
                message.CreatedAt))
            .ToArrayAsync(cancellationToken);

        return messages;
    }
}
