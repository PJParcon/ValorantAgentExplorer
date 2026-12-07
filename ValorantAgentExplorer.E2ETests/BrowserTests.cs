using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using NUnit.Framework.Interfaces;

namespace ValorantAgentExplorer.E2ETests;

public abstract class BrowserTests : PageTest
{
    protected const string AgentsApi = "https://valorant-api.com/v1/agents?isPlayableCharacter=true";

    protected ILocator AgentCards => Page.GetByTestId("agent-card");

    public override BrowserNewContextOptions ContextOptions()
    {
        var baseUrl = Environment.GetEnvironmentVariable("VALORANT_E2E_BASE_URL");

        return new()
        {
            BaseURL = string.IsNullOrWhiteSpace(baseUrl) ? "http://localhost:5137" : baseUrl,
            ServiceWorkers = ServiceWorkerPolicy.Block
        };
    }

    [TearDown]
    public async Task CaptureFailureAsync()
    {
        var context = TestContext.CurrentContext;
        if (context.Result.Outcome.Status != TestStatus.Failed || Page is null || Page.IsClosed)
        {
            return;
        }

        try
        {
            var directory = Path.Combine(context.WorkDirectory, "TestResults", "screenshots");
            Directory.CreateDirectory(directory);
            var path = Path.Combine(directory, $"{context.Test.ID}-{context.Test.MethodName}.png");

            await Page.ScreenshotAsync(new() { Path = path, Timeout = 3_000 });
            TestContext.AddTestAttachment(path, "Browser screenshot at failure");
        }
        catch (Exception exception) when (exception is PlaywrightException or IOException or UnauthorizedAccessException)
        {
            TestContext.Progress.WriteLine($"Failure screenshot was unavailable: {exception.Message}");
        }
    }
}

public abstract class MockedBrowserTests : BrowserTests
{
    protected async Task OpenExplorerAsync(bool failFirstRequest = false)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "agents.json");
        var fixture = await File.ReadAllTextAsync(path);
        var shouldFail = failFirstRequest;

        await Page.RouteAsync(AgentsApi, async route =>
        {
            var fail = shouldFail;
            shouldFail = false;

            await route.FulfillAsync(new()
            {
                Status = fail ? 503 : 200,
                ContentType = "application/json",
                Body = fail ? """{"status":503}""" : fixture,
                Headers = new Dictionary<string, string> { ["Access-Control-Allow-Origin"] = "*" }
            });
        });

        await Page.GotoAsync("/");
    }
}
