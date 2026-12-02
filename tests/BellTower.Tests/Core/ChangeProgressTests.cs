using BellTower.Core;
using Xunit;

namespace BellTower.Tests.Core;

public sealed class ChangeProgressTests
{
    public static TheoryData<string, ChangeProgress> Files => new()
    {
        { "# Tasks\n\n## 1. First\n\n- [x] a\n- [X] b\n  - [ ] c\n\n## 2. Second\n* [ ] d\n* [x] e\n", new(ProgressState.InProgress, 3, 5, "1. First") },
        { "## 1. First\n- [x] a\n## 2. Second\n- [x] b\n", new(ProgressState.AllChecked, 2, 2) },
        { "- [ ] before any heading\n## 1. Later\n- [x] a\n", new(ProgressState.InProgress, 1, 2, "") },
        { "# Tasks\n\nNothing to tick yet. [ ] not a task, - [] neither\n", ChangeProgress.Planning },
    };

    [Theory]
    [MemberData(nameof(Files))]
    public void TasksAreCountedFromListLinesAndTheSectionIsTheFirstOpenTasksHeading(string text, ChangeProgress expected) =>
        Assert.Equal(expected, TaskProgress.Parse(text));

    [Fact]
    public void EveryStateHasOneWordingAndOnlyOpenTasksHaveAShortCountAndFraction()
    {
        ChangeProgress[] states = [ChangeProgress.None, ChangeProgress.Planning, new(ProgressState.InProgress, 13, 20, "x"), new(ProgressState.AllChecked, 4, 4), ChangeProgress.Archived];
        Assert.Equal(["", "Planning", "13 of 20 tasks", "All tasks checked", "Archived"], states.Select(SessionPresentation.ProgressText));
        Assert.Equal(["", "", "13/20", "", ""], states.Select(SessionPresentation.ProgressShort));
        Assert.Equal([0, 0, .65, 1, 0], states.Select(SessionPresentation.ProgressFraction));
    }
}
