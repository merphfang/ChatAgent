using Ecommerce.CustomerService.Agent.Core.Conversations;
using Ecommerce.CustomerService.Agent.Data.Conversations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ecommerce.CustomerService.Agent.Data;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddEcommerceAgentData(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SqlServer");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'SqlServer' is required.");
        }

        services.AddDbContext<EcommerceAgentDbContext>(options =>
            options.UseSqlServer(
                connectionString,
                sqlServer => sqlServer.EnableRetryOnFailure()));

        services.AddScoped<IConversationStore, EfConversationStore>();

        return services;
    }
}
