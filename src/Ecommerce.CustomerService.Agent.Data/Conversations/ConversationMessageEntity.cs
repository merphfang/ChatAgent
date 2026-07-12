namespace Ecommerce.CustomerService.Agent.Data.Conversations;

public sealed class ConversationMessageEntity
{
    public long Id { get; set; }

    public required string TenantId { get; set; }

    public required string ConversationId { get; set; }

    public required string Role { get; set; }

    public required string Content { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}
