using Microsoft.Playwright;
using NUnit.Framework;

namespace ValorantAgentExplorer.E2ETests;

[Category("MockedApi")]
public sealed class AgentExplorerTests : MockedBrowserTests
{
    private static readonly string[] AlphabeticalRoster = ["Cypher", "Fade", "Gekko", "Jett", "Omen", "Raze"];

    private ILocator Search => Page.GetByRole(AriaRole.Searchbox, new() { Name = "Search agents" });
    private ILocator RoleFilter => Page.GetByRole(AriaRole.Combobox, new() { Name = "Role" });
    private ILocator Sort => Page.GetByRole(AriaRole.Combobox, new() { Name = "Sort by name" });
    private ILocator CardNames => AgentCards.GetByRole(AriaRole.Heading, new() { Level = 2 });

    [Test]
    public async Task LoadsAgentCards()
    {
        await OpenExplorerAsync();

        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Agent Explorer", Level = 1 })).ToBeVisibleAsync();
        await Expect(AgentCards).ToHaveCountAsync(6);
        await Expect(CardNames).ToHaveTextAsync(AlphabeticalRoster);
        await Expect(AgentCards.First.Locator("img").First).ToBeVisibleAsync();
    }

    [Test]
    public async Task SearchesForAnAgentRegardlessOfCase()
    {
        await OpenExplorerAsync();

        await Search.FillAsync("Fade");
        await Expect(CardNames).ToHaveTextAsync(new[] { "Fade" });

        await Search.FillAsync("fAdE");
        await Expect(CardNames).ToHaveTextAsync(new[] { "Fade" });
    }

    [Test]
    public async Task FiltersByAgentRole()
    {
        await OpenExplorerAsync();

        await RoleFilter.SelectOptionAsync("Initiator");

        await Expect(CardNames).ToHaveTextAsync(new[] { "Fade", "Gekko" });
        await Expect(AgentCards.GetByText("Initiator", new() { Exact = true })).ToHaveCountAsync(2);
    }

    [Test]
    public async Task SortsInBothAlphabeticalDirections()
    {
        await OpenExplorerAsync();

        await Sort.SelectOptionAsync("Descending");
        await Expect(CardNames).ToHaveTextAsync(AlphabeticalRoster.Reverse().ToArray());

        await Sort.SelectOptionAsync("Ascending");
        await Expect(CardNames).ToHaveTextAsync(AlphabeticalRoster);
    }

    [Test]
    public async Task ShowsNoResultsAndResetRestoresRoster()
    {
        await OpenExplorerAsync();

        await RoleFilter.SelectOptionAsync("Controller");
        await Sort.SelectOptionAsync("Descending");
        await Search.FillAsync("missing-agent");
        await Expect(Page.GetByText("No agents match your search and role filters.")).ToBeVisibleAsync();
        await Expect(AgentCards).ToHaveCountAsync(0);

        await Page.GetByRole(AriaRole.Button, new() { Name = "Reset filters" }).ClickAsync();
        await Expect(Search).ToHaveValueAsync("");
        await Expect(RoleFilter).ToHaveValueAsync("");
        await Expect(Sort).ToHaveValueAsync("Ascending");
        await Expect(CardNames).ToHaveTextAsync(AlphabeticalRoster);
    }

    [Test]
    public async Task ShowsAnApiErrorAndRetriesSuccessfully()
    {
        await OpenExplorerAsync(failFirstRequest: true);

        await Expect(Page.GetByRole(AriaRole.Alert)).ToContainTextAsync("load agents from the Valorant API.");
        await Expect(AgentCards).ToHaveCountAsync(0);

        await Page.GetByRole(AriaRole.Button, new() { Name = "Try again" }).ClickAsync();
        await Expect(CardNames).ToHaveTextAsync(AlphabeticalRoster);
        await Expect(Page.GetByRole(AriaRole.Alert)).ToBeHiddenAsync();
    }
}
