using System.Text.RegularExpressions;
using Microsoft.Playwright;
using NUnit.Framework;

namespace ValorantAgentExplorer.E2ETests;

[Category("MockedApi")]
public sealed class AgentDetailsTests : MockedBrowserTests
{
    private ILocator Dialog => Page.GetByRole(AriaRole.Dialog, new() { Name = "Gekko details" });
    private ILocator AbilityDescription => Dialog.GetByTestId("ability-description");

    [Test]
    public async Task OpensModalWithAgentAndAbilityDetails()
    {
        await OpenGekkoDetailsAsync();

        await Expect(Dialog.GetByRole(AriaRole.Heading, new() { Name = "Gekko", Exact = true })).ToBeVisibleAsync();
        await Expect(Dialog.GetByRole(AriaRole.Heading, new() { Name = "Initiator", Exact = true })).ToBeVisibleAsync();
        await Expect(Dialog.GetByText("Gekko sends his creatures to help his team.")).ToBeVisibleAsync();
        await Expect(Dialog.GetByText("Initiators help the team enter contested ground.")).ToBeVisibleAsync();
        await Expect(AbilityButton("Wingman")).ToBeVisibleAsync();
        await Expect(AbilityButton("Dizzy")).ToBeVisibleAsync();
        await Expect(AbilityButton("Globule")).ToBeVisibleAsync();
        await Expect(AbilityDescription).ToContainTextAsync("Send Wingman ahead.");
    }

    [Test]
    public async Task SelectingAnAbilityUpdatesItsDescription()
    {
        await OpenGekkoDetailsAsync();

        await Expect(AbilityButton("Wingman")).ToHaveAttributeAsync("aria-pressed", "true");
        await AbilityButton("Dizzy").ClickAsync();

        await Expect(Dialog).ToBeVisibleAsync();
        await Expect(AbilityButton("Dizzy")).ToHaveAttributeAsync("aria-pressed", "true");
        await Expect(AbilityButton("Wingman")).ToHaveAttributeAsync("aria-pressed", "false");
        await Expect(AbilityDescription).ToContainTextAsync("Throw Dizzy to blind enemies.");
    }

    [TestCase("close button")]
    [TestCase("backdrop")]
    public async Task ClosesModal(string target)
    {
        await OpenGekkoDetailsAsync();

        if (target == "backdrop")
        {
            await Page.GetByTestId("details-backdrop").ClickAsync(new() { Position = new() { X = 4, Y = 4 } });
        }
        else
        {
            await Dialog.GetByRole(AriaRole.Button, new() { Name = "Close" }).ClickAsync();
        }

        await Expect(Dialog).ToBeHiddenAsync();
    }

    private ILocator AbilityButton(string name) =>
        Dialog.GetByRole(AriaRole.Button, new() { NameRegex = new Regex($"^{Regex.Escape(name)}\\b") });

    private async Task OpenGekkoDetailsAsync()
    {
        await OpenExplorerAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "View details for Gekko" }).ClickAsync();
        await Expect(Dialog).ToBeVisibleAsync();
    }
}
