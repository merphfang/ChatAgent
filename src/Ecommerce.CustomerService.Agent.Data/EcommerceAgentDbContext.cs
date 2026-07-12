using Ecommerce.CustomerService.Agent.Data.Conversations;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.CustomerService.Agent.Data;

public sealed class EcommerceAgentDbContext(DbContextOptions<EcommerceAgentDbContext> options) : DbContext(options)
{
    public DbSet<ConversationMessageEntity> ConversationMessages => Set<ConversationMessageEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ConversationMessageEntityConfiguration());
    }
}
