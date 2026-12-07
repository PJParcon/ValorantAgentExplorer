using System.Globalization;
using Microsoft.Playwright;
using NUnit.Framework;

namespace ValorantAgentExplorer.E2ETests;

[Category("MockedApi")]
public sealed class TeamBuilderTests : MockedBrowserTests
{
    private ILocator Slots => Page.GetByRole(AriaRole.List, new() { Name = "Team slots" })
        .GetByRole(AriaRole.Listitem);
    private ILocator EmptySlots => Slots.Filter(new() { HasText = "Empty slot" });
    private ILocator RoleRows => Page.GetByRole(AriaRole.List, new() { Name = "Role counts" })
        .GetByRole(AriaRole.Listitem);
    private ILocator Coverage => Page.GetByTestId("role-coverage");

    [Test]
    public async Task NavigatesToTeamBuilderWithFiveEmptySlots()
    {
        await OpenTeamBuilderAsync();

        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Team Builder", Level = 1 })).ToBeVisibleAsync();
        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/team-builder$"));
        await Expect(Slots).ToHaveCountAsync(5);
        await Expect(EmptySlots).ToHaveCountAsync(5);
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Your team 0/5" })).ToBeVisibleAsync();
        await Expect(Coverage).ToHaveTextAsync("0% role coverage");
    }

    [Test]
    public async Task AddsAndRemovesAnAgentAndPreventsADuplicate()
    {
        await OpenTeamBuilderAsync();
        await AddAgent("Gekko");

        var gekkoSlot = Slots.Filter(new() { HasText = "Gekko" });
        await Expect(gekkoSlot).ToHaveCountAsync(1);
        await Expect(gekkoSlot.GetByText("Initiator", new() { Exact = true })).ToBeVisibleAsync();
        await Expect(EmptySlots).ToHaveCountAsync(4);
        await Expect(AgentAction("Selected", "Gekko")).ToBeDisabledAsync();
        await ExpectRoleCountAsync("Initiator", 1);

        await gekkoSlot.GetByRole(AriaRole.Button, new() { Name = "Remove Gekko" }).ClickAsync();
        await Expect(EmptySlots).ToHaveCountAsync(5);
        await Expect(AgentAction("Add to team", "Gekko")).ToBeEnabledAsync();
        await ExpectRoleCountAsync("Initiator", 0);
    }

    [Test]
    public async Task CapsTheTeamAtFiveAndReportsFullRoleCoverage()
    {
        await OpenTeamBuilderAsync();

        foreach (var name in new[] { "Gekko", "Cypher", "Omen", "Jett", "Raze" })
        {
            await AddAgent(name);
        }

        await Expect(EmptySlots).ToHaveCountAsync(0);
        await Expect(Slots).ToHaveCountAsync(5);
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Your team 5/5" })).ToBeVisibleAsync();
        await Expect(AgentAction("Team full", "Fade")).ToBeDisabledAsync();
        await ExpectRoleCountAsync("Duelist", 2);
        await Expect(Coverage).ToHaveTextAsync("100% role coverage");
        await Expect(Page.GetByText("None. All four roles are covered.")).ToBeVisibleAsync();
        await Expect(Page.GetByText("Team complete. Remove an agent to make room.")).ToBeVisibleAsync();
    }

    [Test]
    public async Task ReportsMissingRolesAndResetClearsCompositionAndAnalysis()
    {
        await OpenTeamBuilderAsync();
        await AddAgent("Gekko");
        await AddAgent("Fade");
        await Expect(Coverage).ToHaveTextAsync("25% role coverage");
        await ExpectRoleCountAsync("Initiator", 2);

        await AddAgent("Cypher");
        await Expect(Coverage).ToHaveTextAsync("50% role coverage");
        await Expect(Page.GetByText("Initiator, Sentinel", new() { Exact = true })).ToBeVisibleAsync();
        await Expect(Page.GetByText("Duelist, Controller", new() { Exact = true })).ToBeVisibleAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Reset composition" }).ClickAsync();
        await Expect(EmptySlots).ToHaveCountAsync(5);
        await Expect(Coverage).ToHaveTextAsync("0% role coverage");
        await Expect(Page.GetByText("None yet", new() { Exact = true })).ToBeVisibleAsync();
        await Expect(Page.GetByText("Duelist, Controller, Initiator, Sentinel", new() { Exact = true })).ToBeVisibleAsync();
        foreach (var role in new[] { "Duelist", "Controller", "Initiator", "Sentinel" })
        {
            await ExpectRoleCountAsync(role, 0);
        }
    }

    private async Task OpenTeamBuilderAsync()
    {
        await OpenExplorerAsync();
        await Page.GetByRole(AriaRole.Link, new() { Name = "Team Builder" }).ClickAsync();
    }

    private Task AddAgent(string name) => AgentAction("Add to team", name).ClickAsync();

    private ILocator AgentAction(string action, string name) =>
        Page.GetByRole(AriaRole.Button, new() { Name = $"{action} · {name}", Exact = true });

    private Task ExpectRoleCountAsync(string role, int count) =>
        Expect(RoleRows.Filter(new() { Has = Page.GetByText(role, new() { Exact = true }) })
            .GetByText(count.ToString(CultureInfo.InvariantCulture), new() { Exact = true })).ToBeVisibleAsync();
}
