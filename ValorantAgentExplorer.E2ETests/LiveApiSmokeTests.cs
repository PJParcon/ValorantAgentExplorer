using Microsoft.Playwright;
using NUnit.Framework;

namespace ValorantAgentExplorer.E2ETests;

[Category("LiveApi")]
public sealed class LiveApiSmokeTests : BrowserTests
{
    [Test]
    public async Task LiveApiReturnsPlayableAgents()
    {
        var response = await Page.RunAndWaitForResponseAsync(
            async () => { await Page.GotoAsync("/"); },
            response => response.Url == AgentsApi);

        Assert.That(response.Ok, Is.True, $"Valorant API returned HTTP {response.Status}.");
        await Expect(AgentCards.First).ToBeVisibleAsync(new() { Timeout = 20_000 });
        await Expect(AgentCards.First.GetByRole(AriaRole.Heading, new() { Level = 2 })).Not.ToBeEmptyAsync();
    }
}
