using BellTower.Core;
using BellTower.Hosts;
using BellTower.IO;
using BellTower.Tests.Testing;
using BellTower.Tray;
using Xunit;

namespace BellTower.Tests.Tray;

public sealed class ChipViewFactoryTests
{
    [Theory]
    [InlineData("claude", "Claude Code")]
    [InlineData("codex", "Codex")]
    public void AChipCarriesTheClientTheViewedFlagTheReminderCountAndNavigationWords(string provider, string client)
    {
        using var workspace = new TestWorkspace();
        var now = DateTimeOffset.UtcNow;
        var state = new AppState();
        SessionReducer.Apply(state, TestWorkspace.ConfirmedPermission(now.AddMinutes(-1)) with { Provider = provider, Directory = workspace.Root });
        var session = state.Sessions.Values.Single();
        var factory = new SessionViewFactory(new IdentityStore(workspace.Paths), new AttachmentStore(workspace.Paths), new Navigator(workspace.Paths));
        var receipts = new Dictionary<string, ReminderReceipt>
        {
            [ReminderPolicy.Key(session)] = new(session.Key, session.Episode!, now, now, now, 2, "receipt")
        };
        var chip = Assert.Single(factory.Chips([session], now, new Dictionary<string, GitContext>(), receipts));
        Assert.Equal(client, chip.Client);
        Assert.Equal(AttentionReason.Permission, chip.Reason);
        Assert.False(chip.Viewed);
        Assert.Equal(2, chip.Reminders);
        Assert.Equal(SessionPresentation.CardNavigation("unavailable"), chip.NavigationText);
        session.ViewedEpisode = session.Episode;
        Assert.True(Assert.Single(factory.Chips([session], now, new Dictionary<string, GitContext>())).Viewed);
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void AChipAndACardCarryTheSessionsProgress(string provider)
    {
        using var workspace = new TestWorkspace();
        var now = DateTimeOffset.UtcNow;
        var state = new AppState();
        SessionReducer.Apply(state, TestWorkspace.ConfirmedPermission(now.AddMinutes(-1)) with { Provider = provider, Directory = workspace.Root });
        var session = state.Sessions.Values.Single();
        var factory = new SessionViewFactory(new IdentityStore(workspace.Paths), new AttachmentStore(workspace.Paths), new Navigator(workspace.Paths));
        var progress = new Dictionary<string, ChangeProgress> { [session.Key] = new(ProgressState.InProgress, 13, 20, "4. Tray") };
        var contexts = new Dictionary<string, GitContext>();
        Assert.Equal(progress[session.Key], Assert.Single(factory.Chips([session], now, contexts, progress: progress)).Progress);
        Assert.Equal(progress[session.Key], Assert.Single(factory.Cards([session], contexts, progress)).Progress);
        Assert.Null(Assert.Single(factory.Chips([session], now, contexts)).Progress);
    }
}
