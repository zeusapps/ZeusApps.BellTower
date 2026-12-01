using BellTower.Core;
using Xunit;
using static BellTower.Tests.Tray.Shell.ShellFixtures;

namespace BellTower.Tests.Tray.Shell;

public sealed class SessionPresentationTests
{
    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void SessionsFallIntoTheGroupTheyNeed(string provider)
    {
        Assert.Equal(SessionGroup.NeedsYou, SessionPresentation.GroupOf(Card(provider, "a", Kind.Question).State, Now));
        // An unverified possible wait counts as Needs you once its grace has passed, and says so.
        var unverified = Card(provider, "b", Kind.Unverified).State;
        Assert.Equal(SessionGroup.NeedsYou, SessionPresentation.GroupOf(unverified, Now));
        Assert.Contains("Unverified", SessionPresentation.Headline(unverified, Now));
        Assert.Contains("silent", SessionPresentation.Headline(unverified, Now));
        Assert.Equal(SessionGroup.Working, SessionPresentation.GroupOf(Card(provider, "c", Kind.Working).State, Now));
        Assert.Equal(SessionGroup.Working, SessionPresentation.GroupOf(Card(provider, "d", Kind.Background).State, Now));
        Assert.Equal(SessionGroup.Idle, SessionPresentation.GroupOf(Card(provider, "e", Kind.Idle).State, Now));
        Assert.Equal(SessionGroup.Idle, SessionPresentation.GroupOf(Card(provider, "f", Kind.Unavailable).State, Now));
    }

    [Theory]
    [InlineData("claude", false, "Has a question")]
    [InlineData("codex", false, "Has a question")]
    [InlineData("claude", true, SessionPresentation.UnverifiedWaitText)]
    [InlineData("codex", true, SessionPresentation.UnverifiedWaitText)]
    public void AViewedWaitIsIdleWithoutATimerAndItsReasonStays(string provider, bool unverified, string headline)
    {
        var state = Card(provider, "v", unverified ? Kind.Unverified : Kind.Question).State;
        state.ViewedEpisode = state.Episode;
        state.ForegroundStopped = false;
        Assert.Equal(SessionGroup.Idle, SessionPresentation.GroupOf(state, Now));
        Assert.Null(SessionPresentation.WaitingSince(state, Now));
        Assert.Equal(headline, SessionPresentation.Headline(state, Now));
        Assert.Equal(!unverified, state.RequiresAttention(Now));
    }

    [Theory]
    [InlineData("claude", "Claude Code")]
    [InlineData("codex", "Codex")]
    public void TheHeadlineStatesTheReasonWithTheElapsedWait(string provider, string client)
    {
        Assert.Equal(client, SessionPresentation.ProviderLabel(provider));
        Assert.Equal("Has a question, waiting 00:01:00", SessionPresentation.Headline(Card(provider, "a", Kind.Question).State, Now));
        Assert.Equal("Working in the background", SessionPresentation.Headline(Card(provider, "b", Kind.Background).State, Now));
    }

    [Theory]
    [InlineData("window only", "Left-click to focus the window only; select the session's tab or pane.", "Go to session opens the window only")]
    [InlineData("exact terminal", "Left-click to focus this terminal.", "Go to session focuses this terminal.")]
    [InlineData("tab or window", "Left-click to locate the session's tab; falls back to the window if it cannot be identified.", "falls back to the window")]
    [InlineData("exact tab", "Left-click to select this tab. Split-pane focus is unchanged.", "Go to session selects this tab.")]
    [InlineData("unavailable", "Terminal navigation is unavailable.", "Terminal navigation is unavailable.")]
    public void NavigationIsDescribedInPlainWordsAndTheChipTooltipKeepsItsText(string precision, string chip, string card)
    {
        Assert.Equal(chip, SessionPresentation.ChipNavigation(precision));
        Assert.Contains(card, SessionPresentation.CardNavigation(precision));
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void NativeTitleSupportComesFromOneCapability(string provider)
    {
        var support = NativeNameCapability.For(provider);
        Assert.True(support.Supported);
        Assert.Null(support.Reason);
    }
}
