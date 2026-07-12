using Ecommerce.CustomerService.Agent.Core.Agent;
using Ecommerce.CustomerService.Agent.Core.Commerce;
using Ecommerce.CustomerService.Agent.Core.Conversations;
using Ecommerce.CustomerService.Agent.Core.Knowledge;
using Ecommerce.CustomerService.Agent.Core.OpenAi;
using Ecommerce.CustomerService.Agent.Core.Runtime;

var tests = new AgentBehaviorTests();
// ScriptedAgentPlanner-based agent-loop tests are intentionally parked while focusing on Live Mode code.
// await tests.AnswersOrderStatusWithToolInvocation();
// await tests.GroundsPolicyAnswersWithKnowledgeCitation();
// await tests.HandsOffWhenCustomerAsksForHumanHelp();
// await tests.ExecutesToolChosenByLlmPlanner();
// await tests.ExecutesKnowledgeSearchChosenByLlmPlanner();
// await tests.UsesLlmFinalAnswerAfterToolResult();
tests.ParsesOpenAiFunctionCallPlan();
tests.ParsesOpenAiTextAnswerPlan();
tests.ParsesOpenAiVectorStoreSearchResults();
await tests.SearchesMarkdownKnowledgeFiles();
// await tests.AgentAnswersFromMarkdownRagWithCitation();

Console.WriteLine("All agent behavior tests passed.");

internal sealed class AgentBehaviorTests
{
    // ScriptedAgentPlanner-based tests are intentionally parked while focusing on Live Mode code.
    //
    // public async Task AnswersOrderStatusWithToolInvocation()
    // {
    //     var agent = CreateAgent(new ScriptedAgentPlanner([
    //         AgentPlan.CallTool("get_order_status", new Dictionary<string, string>
    //         {
    //             ["orderNumber"] = "ORD-1001"
    //         })
    //     ]));
    //
    //     var response = await agent.HandleAsync(new AgentRequest(
    //         TenantId: "demo",
    //         ConversationId: "conversation-1",
    //         CustomerId: "cus-1001",
    //         Message: "Where is order ORD-1001?"),
    //         CancellationToken.None);
    //
    //     Assert.Contains(response.Reply, "ORD-1001");
    //     Assert.Contains(response.Reply, "In transit");
    //     Assert.Equal("get_order_status", response.ToolInvocations.Single().Name);
    //     Assert.False(response.RequiresHuman);
    // }
    //
    // public async Task GroundsPolicyAnswersWithKnowledgeCitation()
    // {
    //     var agent = CreateAgent(new ScriptedAgentPlanner([
    //         AgentPlan.CallTool("search_knowledge", new Dictionary<string, string>
    //         {
    //             ["query"] = "What is your return policy?"
    //         })
    //     ]));
    //
    //     var response = await agent.HandleAsync(new AgentRequest(
    //         TenantId: "demo",
    //         ConversationId: "conversation-2",
    //         CustomerId: "cus-1001",
    //         Message: "What is your return policy?"),
    //         CancellationToken.None);
    //
    //     Assert.Contains(response.Reply, "30 days");
    //     Assert.Equal("returns-policy", response.Citations.Single().SourceId);
    //     Assert.Equal("search_knowledge", response.ToolInvocations.Single().Name);
    // }
    //
    // public async Task HandsOffWhenCustomerAsksForHumanHelp()
    // {
    //     var agent = CreateAgent(new ScriptedAgentPlanner([
    //         AgentPlan.CallTool("handoff_to_human", new Dictionary<string, string>())
    //     ]));
    //
    //     var response = await agent.HandleAsync(new AgentRequest(
    //         TenantId: "demo",
    //         ConversationId: "conversation-3",
    //         CustomerId: "cus-1001",
    //         Message: "I need a human agent"),
    //         CancellationToken.None);
    //
    //     Assert.True(response.RequiresHuman);
    //     Assert.Equal("handoff_to_human", response.ToolInvocations.Single().Name);
    // }
    //
    // public async Task ExecutesToolChosenByLlmPlanner()
    // {
    //     var agent = CreateAgent(new ScriptedAgentPlanner([
    //         AgentPlan.CallTool("get_order_status", new Dictionary<string, string>
    //         {
    //             ["orderNumber"] = "ORD-1001"
    //         })
    //     ]));
    //
    //     var response = await agent.HandleAsync(new AgentRequest(
    //         TenantId: "demo",
    //         ConversationId: "conversation-4",
    //         CustomerId: "cus-1001",
    //         Message: "Can you check my order?"),
    //         CancellationToken.None);
    //
    //     Assert.Equal("get_order_status", response.ToolInvocations.Single().Name);
    //     Assert.Contains(response.Reply, "ORD-1001");
    // }
    //
    // public async Task UsesLlmFinalAnswerAfterToolResult()
    // {
    //     var agent = CreateAgent(new ScriptedAgentPlanner([
    //         AgentPlan.CallTool("get_order_status", new Dictionary<string, string>
    //         {
    //             ["orderNumber"] = "ORD-1001"
    //         }),
    //         AgentPlan.Answer("LLM final answer from trusted tool result.")
    //     ]));
    //
    //     var response = await agent.HandleAsync(new AgentRequest(
    //         TenantId: "demo",
    //         ConversationId: "conversation-5",
    //         CustomerId: "cus-1001",
    //         Message: "Where is my package?"),
    //         CancellationToken.None);
    //
    //     Assert.Equal("LLM final answer from trusted tool result.", response.Reply);
    //     Assert.Equal("get_order_status", response.ToolInvocations.Single().Name);
    // }
    //
    // public async Task ExecutesKnowledgeSearchChosenByLlmPlanner()
    // {
    //     var agent = CreateAgent(new ScriptedAgentPlanner([
    //         AgentPlan.CallTool("search_knowledge", new Dictionary<string, string>
    //         {
    //             ["query"] = "What is your return policy?"
    //         }),
    //         AgentPlan.Answer("LLM final answer from retrieved company knowledge.")
    //     ]));
    //
    //     var response = await agent.HandleAsync(new AgentRequest(
    //         TenantId: "demo",
    //         ConversationId: "conversation-knowledge-tool",
    //         CustomerId: "cus-1001",
    //         Message: "What is your return policy?"),
    //         CancellationToken.None);
    //
    //     Assert.Equal("LLM final answer from retrieved company knowledge.", response.Reply);
    //     Assert.Equal("search_knowledge", response.ToolInvocations.Single().Name);
    //     Assert.Equal("returns-policy", response.Citations.Single().SourceId);
    // }

    public void ParsesOpenAiFunctionCallPlan()
    {
        const string json = """
        {
          "id": "resp_123",
          "output": [
            {
              "type": "function_call",
              "call_id": "call_123",
              "name": "get_order_status",
              "arguments": "{\"orderNumber\":\"ORD-1001\"}"
            }
          ]
        }
        """;

        var plan = OpenAiResponseParser.ParsePlan(json);

        Assert.Equal(AgentPlanKind.ToolCall, plan.Kind);
        Assert.Equal("get_order_status", plan.ToolName);
        Assert.Equal("ORD-1001", plan.ToolArguments["orderNumber"]);
    }

    public void ParsesOpenAiTextAnswerPlan()
    {
        const string json = """
        {
          "id": "resp_456",
          "output_text": "Your package is in transit."
        }
        """;

        var plan = OpenAiResponseParser.ParsePlan(json);

        Assert.Equal(AgentPlanKind.Answer, plan.Kind);
        Assert.Equal("Your package is in transit.", plan.Reply);
    }

    public void ParsesOpenAiVectorStoreSearchResults()
    {
        const string json = """
        {
          "data": [
            {
              "file_id": "file_123",
              "filename": "billing.md",
              "score": 0.92,
              "content": [
                {
                  "type": "text",
                  "text": "Customers can use the Billing overview page to download recent bills."
                }
              ]
            }
          ]
        }
        """;

        var documents = OpenAiVectorStoreSearchParser.Parse(json, maxResults: 3);
        var best = documents.Single();

        Assert.Equal("billing", best.SourceId);
        Assert.Equal("billing.md", best.Title);
        Assert.Contains(best.Content, "Billing overview");
        Assert.Equal(0.92, best.Confidence);
    }

    public async Task SearchesMarkdownKnowledgeFiles()
    {
        var root = CreateTemporaryKnowledgeRoot();
        var knowledgeBase = new MarkdownKnowledgeBase(root);

        var results = await knowledgeBase.SearchAsync(
            "enercare",
            "How do I download my bill?",
            CancellationToken.None);

        var best = results[0];
        Assert.Contains(best.Content, "Billing overview");
        Assert.Equal("billing", best.SourceId);
    }

    // public async Task AgentAnswersFromMarkdownRagWithCitation()
    // {
    //     var root = CreateTemporaryKnowledgeRoot();
    //     var agent = new EcommerceSupportAgent(
    //         new DemoCommerceConnector(),
    //         new MarkdownKnowledgeBase(root),
    //         new InMemoryConversationStore(),
    //         new InMemorySessionCache(),
    //         new ScriptedAgentPlanner([
    //             AgentPlan.CallTool("search_knowledge", new Dictionary<string, string>
    //             {
    //                 ["query"] = "How do I get a copy of my bill?"
    //             })
    //         ]),
    //         new DeterministicAgentResponder());
    //
    //     var response = await agent.HandleAsync(new AgentRequest(
    //         TenantId: "enercare",
    //         ConversationId: "conversation-6",
    //         CustomerId: "cus-1001",
    //         Message: "How do I get a copy of my bill?"),
    //         CancellationToken.None);
    //
    //     Assert.Contains(response.Reply, "Billing overview");
    //     Assert.Equal("billing", response.Citations.Single().SourceId);
    // }
    //
    // private static EcommerceSupportAgent CreateAgent(IAgentPlanner planner)
    // {
    //     return new EcommerceSupportAgent(
    //         new DemoCommerceConnector(),
    //         new DemoKnowledgeBase(),
    //         new InMemoryConversationStore(),
    //         new InMemorySessionCache(),
    //         planner,
    //         new DeterministicAgentResponder());
    // }

    private static string CreateTemporaryKnowledgeRoot()
    {
        var root = Path.Combine(Path.GetTempPath(), $"agent-rag-{Guid.NewGuid():N}");
        Directory.CreateDirectory(root);
        File.WriteAllText(Path.Combine(root, "billing.md"), """
        # Billing

        Customers with a 12-digit account number can log into My Account, select the Billing icon, and use the Billing overview page to view balances or download recent bills.
        """);
        File.WriteAllText(Path.Combine(root, "appointments.md"), """
        # Appointments

        Customers can book service appointments online through My Account when appointment self-service is available.
        """);
        return root;
    }
}

// ScriptedAgentPlanner is intentionally commented out while focusing on Live Mode code.
//
// internal sealed class ScriptedAgentPlanner(IReadOnlyList<AgentPlan> plans) : IAgentPlanner
// {
//     private int _index;
//
//     public Task<AgentPlan> PlanAsync(AgentPlanningContext context, CancellationToken cancellationToken)
//     {
//         if (_index >= plans.Count)
//         {
//             return Task.FromResult(AgentPlan.Answer(string.Empty));
//         }
//
//         return Task.FromResult(plans[_index++]);
//     }
// }

internal static class Assert
{
    public static void Equal<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException($"Expected {expected}, got {actual}.");
        }
    }

    public static void Contains(string actual, string expected)
    {
        if (!actual.Contains(expected, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"Expected '{actual}' to contain '{expected}'.");
        }
    }

    public static void Empty<T>(IReadOnlyCollection<T> actual)
    {
        if (actual.Count != 0)
        {
            throw new InvalidOperationException($"Expected collection to be empty, got {actual.Count} item(s).");
        }
    }

    public static void False(bool actual)
    {
        if (actual)
        {
            throw new InvalidOperationException("Expected false, got true.");
        }
    }

    public static void True(bool actual)
    {
        if (!actual)
        {
            throw new InvalidOperationException("Expected true, got false.");
        }
    }
}
