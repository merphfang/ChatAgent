using Ecommerce.CustomerService.Agent.Core.Agent;
using Ecommerce.CustomerService.Agent.Core.Commerce;
using Ecommerce.CustomerService.Agent.Core.Conversations;
using Ecommerce.CustomerService.Agent.Core.Knowledge;
using Ecommerce.CustomerService.Agent.Core.OpenAi;
using Ecommerce.CustomerService.Agent.Core.Runtime;
using Ecommerce.CustomerService.Agent.Api;
using Ecommerce.CustomerService.Agent.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();
builder.Services.AddSingleton<ICommerceConnector, DemoCommerceConnector>();
builder.Services.AddEcommerceAgentData(builder.Configuration);
builder.Services.AddSingleton<ISessionCache, InMemorySessionCache>();
builder.Services.AddSingleton<IAgentResponder, DeterministicAgentResponder>();

var openAiApiKey = builder.Configuration["OpenAI:ApiKey"];
if (string.IsNullOrWhiteSpace(openAiApiKey))
{
    openAiApiKey = builder.Configuration["OPENAI_API_KEY"];
}

var openAiOptions = new OpenAiAgentOptions(
    Model: builder.Configuration["OpenAI:Model"] ?? "gpt-5.6",
    Mode: builder.Configuration["OpenAI:Mode"] ?? "Live",
    ApiKey: openAiApiKey,
    SystemInstructions: PromptFiles.LoadSystemInstructions(builder.Configuration, builder.Environment));

builder.Services.AddSingleton(openAiOptions);
builder.Services.AddHttpClient<OpenAiResponsesClient>();
builder.Services.AddHttpClient<OpenAiVectorStoreKnowledgeBase>();
builder.Services.AddSingleton(new OpenAiVectorStoreOptions(
    VectorStoreId: builder.Configuration["Knowledge:OpenAI:VectorStoreId"] ?? string.Empty,
    ApiKey: openAiApiKey,
    MaxResults: int.TryParse(builder.Configuration["Knowledge:OpenAI:MaxResults"], out var maxResults)
        ? maxResults
        : 3));
builder.Services.AddSingleton<IKnowledgeBase>(serviceProvider =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    var environment = serviceProvider.GetRequiredService<IHostEnvironment>();
    var provider = configuration["Knowledge:Provider"] ?? "Markdown";

    if (provider.Equals("OpenAI", StringComparison.OrdinalIgnoreCase))
    {
        var vectorStoreOptions = serviceProvider.GetRequiredService<OpenAiVectorStoreOptions>();

        if (!string.IsNullOrWhiteSpace(vectorStoreOptions.ApiKey) &&
            !string.IsNullOrWhiteSpace(vectorStoreOptions.VectorStoreId))
        {
            return serviceProvider.GetRequiredService<OpenAiVectorStoreKnowledgeBase>();
        }
    }

    var configuredPath = configuration["Knowledge:Path"];

    if (provider.Equals("Markdown", StringComparison.OrdinalIgnoreCase) &&
        !string.IsNullOrWhiteSpace(configuredPath))
    {
        var absolutePath = Path.IsPathFullyQualified(configuredPath)
            ? configuredPath
            : Path.Combine(environment.ContentRootPath, configuredPath);

        return new MarkdownKnowledgeBase(absolutePath);
    }

    return new DemoKnowledgeBase();
});
builder.Services.AddSingleton<IOpenAiResponsesClient>(serviceProvider =>
{
    if (openAiOptions.Mode.Equals("Live", StringComparison.OrdinalIgnoreCase) &&
        !string.IsNullOrWhiteSpace(openAiOptions.ApiKey))
    {
        return serviceProvider.GetRequiredService<OpenAiResponsesClient>();
    }

    return new NotConfiguredOpenAiResponsesClient();
});
builder.Services.AddSingleton<IAgentPlanner>(serviceProvider =>
{
    // DeterministicAgentPlanner fallback is intentionally disabled while the project
    // focuses on the Live Mode OpenAI tool-calling path.
    //
    // if (openAiOptions.Mode.Equals("Live", StringComparison.OrdinalIgnoreCase) &&
    //     !string.IsNullOrWhiteSpace(openAiOptions.ApiKey))
    // {
    //     return new OpenAiToolCallingPlanner(serviceProvider.GetRequiredService<IOpenAiResponsesClient>());
    // }
    //
    // return new DeterministicAgentPlanner();

    return new OpenAiToolCallingPlanner(serviceProvider.GetRequiredService<IOpenAiResponsesClient>());
});
builder.Services.AddScoped<EcommerceSupportAgent>();

var app = builder.Build();

// Database auto-migration is intentionally disabled while focusing on Live Mode agent behavior.
// Run migrations explicitly when needed:
// dotnet ef database update --project src\Ecommerce.CustomerService.Agent.Data\Ecommerce.CustomerService.Agent.Data.csproj --startup-project src\Ecommerce.CustomerService.Agent.Api\Ecommerce.CustomerService.Agent.Api.csproj --context EcommerceAgentDbContext
// await ApplyDatabaseMigrationsAsync(app);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler();
}

app.UseStatusCodePages();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

// static async Task ApplyDatabaseMigrationsAsync(WebApplication app)
// {
//     await using var scope = app.Services.CreateAsyncScope();
//     var dbContext = scope.ServiceProvider.GetRequiredService<EcommerceAgentDbContext>();
//     var logger = scope.ServiceProvider
//         .GetRequiredService<ILoggerFactory>()
//         .CreateLogger("DatabaseMigrations");
//
//     logger.LogInformation("Applying pending EF Core database migrations.");
//     await dbContext.Database.MigrateAsync();
//     logger.LogInformation("EF Core database migrations are up to date.");
// }

public partial class Program;
