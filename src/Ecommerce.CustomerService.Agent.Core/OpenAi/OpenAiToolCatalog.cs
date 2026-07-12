namespace Ecommerce.CustomerService.Agent.Core.OpenAi;

public static class OpenAiToolCatalog
{
    public static readonly IReadOnlyList<OpenAiToolDefinition> All =
    [
        new(
            "get_order_status",
            "Fetch order, carrier, tracking, and delivery status for an order that belongs to the current customer.",
            CreateObjectSchema(new Dictionary<string, object>
            {
                ["orderNumber"] = new Dictionary<string, object>
                {
                    ["type"] = "string",
                    ["description"] = "The ecommerce order number, for example ORD-1001."
                }
            }, ["orderNumber"])),
        new(
            "get_return_eligibility",
            "Check whether an order is eligible for return or refund.",
            CreateObjectSchema(new Dictionary<string, object>
            {
                ["orderNumber"] = new Dictionary<string, object>
                {
                    ["type"] = "string",
                    ["description"] = "The ecommerce order number, for example ORD-1001."
                }
            }, ["orderNumber"])),
        new(
            "handoff_to_human",
            "Queue the conversation for a human support specialist when the customer asks for a person or the model cannot safely continue.",
            CreateObjectSchema(new Dictionary<string, object>(), [])),
        new(
            "search_knowledge",
            "Search approved company knowledge for policy, billing, appointment, product, service, shipping, warranty, and general support questions.",
            CreateObjectSchema(new Dictionary<string, object>
            {
                ["query"] = new Dictionary<string, object>
                {
                    ["type"] = "string",
                    ["description"] = "A concise search query that preserves the customer's question."
                }
            }, ["query"]))
    ];

    public static object ToResponsesTool(OpenAiToolDefinition tool)
    {
        return new
        {
            type = "function",
            name = tool.Name,
            description = tool.Description,
            parameters = tool.Parameters,
            strict = true
        };
    }

    private static IReadOnlyDictionary<string, object> CreateObjectSchema(
        IReadOnlyDictionary<string, object> properties,
        IReadOnlyList<string> required)
    {
        return new Dictionary<string, object>
        {
            ["type"] = "object",
            ["properties"] = properties,
            ["required"] = required,
            ["additionalProperties"] = false
        };
    }
}
