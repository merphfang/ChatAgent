namespace Ecommerce.CustomerService.Agent.Api;

public static class PromptFiles
{
    private const string DefaultInstructions = "You are a careful ecommerce customer-service agent.";

    public static string LoadSystemInstructions(IConfiguration configuration, IHostEnvironment environment)
    {
        var configuredPath = configuration["Agent:SystemInstructionsPath"];

        if (!string.IsNullOrWhiteSpace(configuredPath))
        {
            var absolutePath = Path.IsPathFullyQualified(configuredPath)
                ? configuredPath
                : Path.Combine(environment.ContentRootPath, configuredPath);

            if (File.Exists(absolutePath))
            {
                var content = File.ReadAllText(absolutePath);

                if (!string.IsNullOrWhiteSpace(content))
                {
                    return content;
                }
            }
        }

        var configuredInstructions = configuration["Agent:SystemInstructions"];
        return string.IsNullOrWhiteSpace(configuredInstructions)
            ? DefaultInstructions
            : configuredInstructions;
    }
}
