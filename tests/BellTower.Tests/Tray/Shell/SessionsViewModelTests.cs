using BellTower.Core;
using BellTower.Tray.Shell;
using Xunit;
using static BellTower.Tests.Tray.Shell.ShellFixtures;

namespace BellTower.Tests.Tray.Shell;

public sealed class SessionsViewModelTests
{
    private static List<string> Names(SessionsViewModel page, SessionGroup group) => page.Groups.Single(entry => entry.Group == group).Cards.Select(card => card.Key).ToList();

    [Theory]
    [InlineData("claude", "codex")]
    [InlineData("codex", "claude")]
    public void CardsAreGroupedOrderedAndCounted(string provider, string other)
    {
        var page = new SessionsViewModel(new RecordingActions());
        Assert.True(page.IsEmpty);
        page.Apply([Card(provider, "idle", Kind.Idle), Card(other, "short", Kind.Question, 30), Card(provider, "long", Kind.Question, 300), Card(other, "busy", Kind.Working)], Now);
        Assert.False(page.IsEmpty);
        Assert.Equal([provider + ":long", other + ":short"], Names(page, SessionGroup.NeedsYou));
        Assert.Equal([other + ":busy"], Names(page, SessionGroup.Working));
        Assert.Equal([provider + ":idle"], Names(page, SessionGroup.Idle));
        Assert.Equal("Needs you (2)", page.Groups[0].Header);
        Assert.True(page.Groups.All(group => group.IsVisible));
        page.Apply([], Now);
        Assert.True(page.IsEmpty);
        Assert.DoesNotContain(page.Groups, group => group.IsVisible);
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void ARefreshKeepsCardInstancesMovesGroupsAndDropsEndedSessions(string provider)
    {
        var page = new SessionsViewModel(new RecordingActions());
        page.Apply([Card(provider, "one", Kind.Working), Card(provider, "two", Kind.Idle), Card(provider, "three", Kind.Idle)], Now);
        var working = page.Groups[1].Cards.Single();
        var idle = page.Groups[2].Cards.First(card => card.Key == provider + ":three");
        var changed = new List<string>();
        idle.PropertyChanged += (_, e) => changed.Add(e.PropertyName!);
        page.Apply([Card(provider, "one", Kind.Question), Card(provider, "three", Kind.Idle)], Now.AddSeconds(2));
        Assert.Same(working, page.Groups[0].Cards.Single());
        Assert.Empty(page.Groups[1].Cards);
        Assert.Same(idle, page.Groups[2].Cards.Single());
        // Only text that depends on time may change for an untouched card.
        Assert.DoesNotContain(nameof(SessionCardViewModel.Group), changed);
        Assert.DoesNotContain(nameof(SessionCardViewModel.Name), changed);
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void ARefreshUpdatesCardAndDetailProgressWhileTheDetailKeepsUnsavedEdits(string provider)
    {
        var page = new SessionsViewModel(new RecordingActions());
        var key = provider + ":one";
        page.Apply([Card(provider, "one", Kind.Working) with { Progress = new(ProgressState.InProgress, 13, 20, "4. Tray") }], Now);
        page.OpenDetail(key);
        page.Detail!.DraftName = "Renamed";
        Assert.Equal("13 of 20 tasks", page.Groups[1].Cards.Single().Progress.Text);
        Assert.Equal("4. Tray", page.Detail.Progress.Section);
        page.Apply([Card(provider, "one", Kind.Working) with { Progress = new(ProgressState.AllChecked, 20, 20) }], Now.AddSeconds(2));
        Assert.Equal("All tasks checked", page.Groups[1].Cards.Single().Progress.Text);
        Assert.Equal("All tasks checked", page.Detail.Progress.Text);
        Assert.Equal("Renamed", page.Detail.DraftName);
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void GoToSessionAndDetailsActOnTheKeyedCard(string provider)
    {
        var actions = new RecordingActions();
        var page = new SessionsViewModel(actions);
        page.Apply([Card(provider, "one", Kind.Working)], Now);
        var card = page.Groups[1].Cards.Single();
        card.GoCommand.Execute(null);
        Assert.Equal(["navigate " + provider + ":one"], actions.Calls);
        card.DetailsCommand.Execute(null);
        Assert.Equal(provider + ":one", page.Detail!.Key);
        Assert.True(page.IsDetailOpen);
        Assert.False(page.IsListOpen);
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void LeavingTheDetailWithUnsavedEditsAsksFirst(string provider)
    {
        var page = new SessionsViewModel(new RecordingActions());
        page.Apply([Card(provider, "one", Kind.Working)], Now);
        page.OpenDetail(provider + ":one");
        Assert.True(page.TryCloseDetail(() => throw new InvalidOperationException("no prompt without edits")));
        page.OpenDetail(provider + ":one");
        page.Detail!.DraftName = "Renamed";
        Assert.False(page.TryCloseDetail(() => false));
        Assert.Equal("Renamed", page.Detail.DraftName);
        Assert.True(page.TryCloseDetail(() => true));
        Assert.Null(page.Detail);
    }
}
