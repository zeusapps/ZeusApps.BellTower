using BellTower.Core;
using BellTower.Tray;
using BellTower.Tray.Shell;
using Xunit;
using static BellTower.Tests.Tray.Shell.ShellFixtures;

namespace BellTower.Tests.Tray.Shell;

public sealed class SessionDetailViewModelTests
{
    private static (SessionDetailViewModel Detail, RecordingActions Actions, List<string> Reports) Open(string provider, Action<SessionCard>? adjust = null)
    {
        var card = Card(provider, "one", Kind.Working);
        adjust?.Invoke(card);
        var actions = new RecordingActions();
        var reports = new List<string>();
        return (new SessionDetailViewModel(card, Now, actions, reports.Add), actions, reports);
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void SaveAppliesAllFourValuesWithConfigureFirstAndRenameSecond(string provider)
    {
        var (detail, actions, reports) = Open(provider);
        Assert.False(detail.CanSave);
        detail.DraftName = "Login work";
        detail.DraftChange = "DEP-1";
        detail.DraftCheckout = @"C:\Code\Other";
        detail.SelectColorCommand.Execute(detail.Swatches[3]);
        Assert.True(detail.CanSave);
        detail.SaveCommand.Execute(null);
        Assert.Equal([$"configure {provider}:one C:\\Code\\Other {Palette.Series[3].Accent} False", $"rename {provider}:one Login work DEP-1"], actions.Calls);
        Assert.False(detail.IsDirty);
        Assert.Equal(["Saved"], reports);
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void AnInvalidCheckoutIsShownNextToItAndKeepsOtherEdits(string provider)
    {
        var (detail, actions, _) = Open(provider);
        actions.ConfigureFails = new ArgumentException("Checkout must be an existing absolute directory.");
        detail.DraftName = "Login work";
        detail.DraftCheckout = @"C:\missing";
        detail.Save();
        Assert.Equal("Checkout must be an existing absolute directory.", detail.CheckoutError);
        Assert.Equal("Login work", detail.DraftName);
        Assert.Equal(@"C:\missing", detail.DraftCheckout);
        Assert.Empty(actions.Calls);
        Assert.True(detail.IsDirty);
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void RevertDiscardsUnsavedEdits(string provider)
    {
        var (detail, _, _) = Open(provider);
        detail.DraftName = "Typed";
        detail.RandomColorCommand.Execute(null);
        detail.Revert();
        Assert.Equal("", detail.DraftName);
        Assert.Equal(Palette.Series[1].Accent, detail.DraftColor);
        Assert.False(detail.IsDirty);
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void ARefreshReplacesLiveTextAndKeepsTheDraft(string provider)
    {
        var (detail, _, _) = Open(provider);
        detail.DraftName = "Typed";
        var refreshed = Card(provider, "one", Kind.Question, 120);
        refreshed.Identity.ManualName = "Changed elsewhere";
        refreshed.Identity.CheckoutPin = @"C:\Code\Pinned";
        detail.Update(refreshed, Now.AddSeconds(2));
        Assert.Equal("Has a question, waiting 00:02:02", detail.Headline);
        Assert.Equal("Typed", detail.DraftName);
        Assert.True(detail.IsDirty);
        // A field that was not edited follows the stored value.
        Assert.Equal(@"C:\Code\Pinned", detail.DraftCheckout);
        Assert.Equal(@"C:\Code\Pinned", detail.Checkout);
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void AnEndedSessionKeepsEditsAndDisablesSaveAndGo(string provider)
    {
        var (detail, actions, _) = Open(provider);
        detail.DraftName = "Typed";
        detail.Update(null, Now.AddSeconds(2));
        Assert.True(detail.Ended);
        Assert.Equal("Typed", detail.DraftName);
        Assert.False(detail.CanSave);
        Assert.False(detail.SaveCommand.CanExecute(null));
        Assert.False(detail.GoCommand.CanExecute(null));
        detail.GoToSession();
        Assert.Empty(actions.Calls);
    }

    [Theory]
    [InlineData("claude", false)]
    [InlineData("codex", true)]
    public void NativeTitleControlsFollowTheCapabilityWhileOtherSectionsMatch(string provider, bool supported)
    {
        var (detail, actions, reports) = Open(provider);
        Assert.Equal(supported, detail.NativeSupported);
        Assert.Equal(!supported, detail.NativeStatus == NativeNameCapability.ClaudeUnsupported);
        Assert.Equal(supported, detail.CanUseBellTowerName);
        Assert.Equal(Palette.Series.Count, detail.Swatches.Count);
        Assert.Equal(@"C:\Code\Project-worktrees\DEP-1", detail.Checkout);
        if (supported)
        {
            detail.UseNativeNameCommand.Execute(null);
            detail.PauseNativeNamesCommand.Execute(null);
            detail.UseBellTowerNameCommand.Execute(null);
            Assert.Equal([$"native {provider}:one True", $"native {provider}:one False", $"release {provider}:one"], actions.Calls);
            Assert.Equal("Codex native name update requested", reports[0]);
        }
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void ResetPinsIsADraftChoiceAppliedBySaveAndClearedByRevert(string provider)
    {
        var (detail, actions, _) = Open(provider, card => { card.Identity.ManualName = "Mine"; card.Identity.CheckoutPin = @"C:\Code\Pinned"; });
        detail.DraftChange = "DEP-2";
        detail.ResetPinsCommand.Execute(null);
        Assert.Empty(actions.Calls);
        Assert.True(detail.ResetPending);
        Assert.True(detail.IsDirty);
        Assert.Equal("", detail.DraftName);
        detail.Revert();
        Assert.False(detail.ResetPending);
        Assert.Equal("Mine", detail.DraftName);
        Assert.Empty(actions.Calls);
        detail.ResetPinsCommand.Execute(null);
        detail.DraftName = "After reset";
        detail.Save();
        Assert.Equal([$"configure {provider}:one - - True", $"rename {provider}:one After reset -"], actions.Calls);
        Assert.False(detail.ResetPending);
        Assert.False(detail.IsDirty);
    }
}
