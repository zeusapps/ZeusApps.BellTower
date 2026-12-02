using BellTower.Core;
using BellTower.Tray;
using Xunit;

namespace BellTower.Tests.Tray;

public sealed class StripViewModelTests
{
    private static readonly IReadOnlyCollection<(string, string)> NoReminders = [];

    private static ChipView Chip(string key, string episode = "e1", string elapsed = "00:00:10", bool unverified = false, bool viewed = false,
        AttentionReason reason = AttentionReason.Question, string client = "Claude Code") =>
        new(key, episode, "name " + key, new("#101c27", "#4b91bb", "#000000"), "has a question", elapsed, "", "", unverified,
            unverified ? null : reason, client, viewed);

    private static void Update(StripViewModel strip, IReadOnlyList<ChipView> chips, IReadOnlyCollection<(string, string)>? reminders = null,
        bool motion = true, StripOrientation orientation = StripOrientation.Horizontal) =>
        strip.Update(chips, reminders ?? NoReminders, orientation, motion);

    private static StripViewModel Strip() => new(_ => { }, _ => { }, _ => { });

    [Fact]
    public void TimerTicksAndMetadataChangesKeepItemInstancesAndReorderMovesThem()
    {
        var strip = Strip();
        var invalidated = 0;
        strip.LayoutInvalidated += () => invalidated++;
        Update(strip, [Chip("a"), Chip("b")]);
        var (a, b) = (strip.Chips[0], strip.Chips[1]);
        Assert.Equal(1, invalidated);
        Update(strip, [Chip("a", elapsed: "00:00:11"), Chip("b", elapsed: "00:00:11")]);
        Assert.Same(a, strip.Chips[0]);
        Assert.Equal("00:00:11", a.Elapsed);
        Assert.Equal(1, invalidated);
        var raised = new List<string?>();
        a.PropertyChanged += (_, e) => raised.Add(e.PropertyName);
        Update(strip, [Chip("a", elapsed: "00:00:12"), Chip("b", elapsed: "00:00:12")]);
        Assert.Equal([nameof(ChipViewModel.Elapsed)], raised);
        Update(strip, [Chip("b"), Chip("a", viewed: true)]);
        Assert.Same(b, strip.Chips[0]);
        Assert.Same(a, strip.Chips[1]);
        Assert.True(a.Viewed);
        Assert.Equal(2, invalidated);
    }

    [Fact]
    public void ACompactTimerGainingADigitInvalidatesTheLayoutButOrdinaryTicksDoNot()
    {
        var strip = Strip();
        var invalidated = 0;
        strip.LayoutInvalidated += () => invalidated++;
        Update(strip, [Chip("a", elapsed: "00:09:58")]);
        Update(strip, [Chip("a", elapsed: "00:09:59")]);
        Assert.Equal(1, invalidated);
        Update(strip, [Chip("a", elapsed: "00:10:00")]);
        Assert.Equal(2, invalidated);
        Update(strip, [Chip("a", elapsed: "00:10:01")]);
        Assert.Equal(2, invalidated);
        Update(strip, [Chip("a", elapsed: "00:59:59")]);
        Update(strip, [Chip("a", elapsed: "01:00:00")]);
        Assert.Equal(3, invalidated);
    }

    [Fact]
    public void LeavingChipsStayUntilCompletedAndMotionOffRemovesThemAtOnce()
    {
        var strip = Strip();
        Update(strip, [Chip("a"), Chip("b")]);
        var a = strip.Chips[0];
        var dismissed = new List<string>();
        var guarded = new StripViewModel(_ => { }, dismissed.Add, _ => { });
        Update(guarded, [Chip("a")]);
        var leaving = guarded.Chips[0];
        Update(guarded, []);
        leaving.DismissCommand.Execute(null);
        Assert.Empty(dismissed);
        Update(strip, [Chip("b")]);
        Assert.True(a.IsLeaving);
        Assert.Equal(2, strip.Chips.Count);
        Assert.Equal(1, strip.Count);
        strip.CompleteLeaving(a);
        Assert.Single(strip.Chips);
        Update(strip, [], motion: false);
        Assert.Empty(strip.Chips);
    }

    [Fact]
    public void FitDrivesDensityVisibleAndOverflowCountsFromTheViewsLengths()
    {
        var strip = Strip();
        Update(strip, [Chip("a"), Chip("b"), Chip("c")]);
        Assert.Equal(0, strip.OverflowCount);
        strip.Fit([new(100, 60, 30), new(100, 60, 30), new(100, 60, 30)], 20, 25, 109);
        Assert.Equal(StripDensity.Minimal, strip.Density);
        Assert.Equal(2, strip.VisibleCount);
        Assert.Equal(1, strip.OverflowCount);
        Assert.Equal(["c"], strip.Overflow.Select(chip => chip.Key));
        Assert.True(strip.Chips[2].IsHidden);
    }

    [Fact]
    public void OrientationCollapseAndTheMostUrgentReasonAreExposed()
    {
        var strip = Strip();
        Update(strip, [Chip("a", reason: AttentionReason.Done), Chip("b", reason: AttentionReason.Permission), Chip("c", unverified: true)],
            orientation: StripOrientation.Vertical);
        Assert.Equal(StripOrientation.Vertical, strip.Orientation);
        Assert.Equal(AttentionReason.Permission, strip.MostUrgentReason);
        Assert.Equal("b", strip.MostUrgentChip!.Key);
        strip.ToggleCollapsedCommand.Execute(null);
        Assert.True(strip.Collapsed);
    }

    [Theory]
    [InlineData("Claude Code")]
    [InlineData("Codex")]
    public void AProgressOnlyUpdateKeepsTheChipItsEpisodeItsOrderAndWithoutAPulse(string client)
    {
        var strip = Strip();
        ChipView WithProgress(string key, ChangeProgress? progress) => Chip(key, client: client) with { Progress = progress };
        Update(strip, [WithProgress("a", new(ProgressState.InProgress, 1, 3)), WithProgress("b", null)]);
        var (a, b) = (strip.Chips[0], strip.Chips[1]);
        var invalidated = 0;
        strip.LayoutInvalidated += () => invalidated++;
        Update(strip, [WithProgress("a", new(ProgressState.InProgress, 2, 3)), WithProgress("b", ChangeProgress.Planning)]);
        Assert.Equal([a, b], strip.Chips);
        Assert.Equal("2 of 3 tasks", a.Progress.Text);
        Assert.Equal("Planning", b.Progress.Text);
        Assert.Equal("e1", a.Episode);
        Assert.Equal(0, invalidated);
        Assert.Equal([0, 0], strip.Chips.Select(chip => chip.PulseToken));
    }

    [Theory]
    [InlineData("Claude Code")]
    [InlineData("Codex")]
    public void OnlyAChipWhoseEpisodeIsNewOrWasRemindedPulsesAndTheFirstUpdateIsSilent(string client)
    {
        var strip = Strip();
        var other = client == "Codex" ? "Claude Code" : "Codex";
        Update(strip, [Chip("a", client: other)]);
        Assert.Equal(0, strip.Chips[0].PulseToken);
        Update(strip, [Chip("a", client: other), Chip("b", client: client)]);
        Assert.Equal([0, 1], strip.Chips.Select(chip => chip.PulseToken));
        Update(strip, [Chip("a", client: other), Chip("b", client: client)], [("b", "e1")]);
        Assert.Equal([0, 2], strip.Chips.Select(chip => chip.PulseToken));
        Update(strip, [Chip("a", episode: "e2", client: other), Chip("b", client: client)]);
        Assert.Equal([1, 2], strip.Chips.Select(chip => chip.PulseToken));
        Update(strip, [Chip("a", episode: "e2", client: other), Chip("b", client: client)]);
        Assert.Equal([1, 2], strip.Chips.Select(chip => chip.PulseToken));
    }

    [Fact]
    public void AnUnverifiedChipNeverPulsesAndCollapsedPulsesTheBellInstead()
    {
        var strip = Strip();
        Update(strip, []);
        Update(strip, [Chip("u", unverified: true)]);
        Assert.Equal(0, strip.Chips[0].PulseToken);
        Assert.Equal(0, strip.BellPulseToken);
        strip.Collapsed = true;
        Update(strip, [Chip("u", unverified: true), Chip("a")]);
        Assert.All(strip.Chips, chip => Assert.Equal(0, chip.PulseToken));
        Assert.Equal(1, strip.BellPulseToken);
        Update(strip, [Chip("u", unverified: true), Chip("a")], [("a", "e1")]);
        Assert.Equal(2, strip.BellPulseToken);
    }
}
