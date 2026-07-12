using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.CustomerService.Agent.Data.Conversations;

internal sealed class ConversationMessageEntityConfiguration : IEntityTypeConfiguration<ConversationMessageEntity>
{
    public void Configure(EntityTypeBuilder<ConversationMessageEntity> builder)
    {
        builder.ToTable("ConversationMessages");

        builder.HasKey(message => message.Id);

        builder.Property(message => message.TenantId)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(message => message.ConversationId)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(message => message.Role)
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(message => message.Content)
            .HasMaxLength(8000)
            .IsRequired();

        builder.Property(message => message.CreatedAt)
            .IsRequired();

        builder.HasIndex(message => new
        {
            message.TenantId,
            message.ConversationId,
            message.CreatedAt
        });
    }
}
