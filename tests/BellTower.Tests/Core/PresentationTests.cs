using BellTower.Core;
using BellTower.IO;
using BellTower.Tests.Testing;
using Xunit;

namespace BellTower.Tests.Core;

public sealed class PresentationTests
{
    [Fact]
    public void ContextAndTitleShowTheWorktreeBeforeTheBranch()
    {
        Assert.Equal("worktree: focus-tree  branch: feature/focus", new GitContext("feature/focus", "focus-tree").ToString());
        Assert.Equal("branch: feature/focus", new GitContext("feature/focus").ToString());
        Assert.Equal("Fix navigation | worktree: focus-tree | feature/focus", SessionPresentation.Title("Fix navigation", new("feature/focus", "focus-tree")));
        Assert.Equal("Fix navigation | feature/focus", SessionPresentation.Title("Fix navigation", new("feature/focus")));
        Assert.Equal("Task", SessionPresentation.Title("Task", new()));
        Assert.DoesNotContain('\u001b', SessionPresentation.Title("Task\u001b", new("branch\n", "tree\r")));
    }

    [Theory]
    [InlineData("main", "main", "linked-main", "Task | worktree: linked-main")]
    [InlineData("work", "main", "linked-work", "Task | worktree: linked-work | branch: work")]
    [InlineData("work", "main", null, "Task | branch: work")]
    [InlineData("main", "main", null, "Task")]
    public void CodexNameCarriesTheWorkingBranchOnlyWhenTheProcessFolderIsOnAnotherBranch(string branch, string processBranch, string? worktree, string expected)
    {
        Assert.Equal(expected, SessionPresentation.CodexName("Task", new(branch, worktree), new(processBranch)));
    }

    [Fact]
    public void CodexNameStaysWithinTheLimitByShorteningTheNameBeforeTheContext()
    {
        var name = SessionPresentation.CodexName(new string('n', 100), new(new string('b', 90), new string('w', 90)), new("main"));
        Assert.Equal(100, name.Length);
        Assert.StartsWith(new string('n', 20) + " | worktree: " + new string('w', 40) + " | branch: b", name);
        Assert.DoesNotContain('\u001b', SessionPresentation.CodexName("Task\u001b", new("b", "tree\n"), new("main")));
    }

    [Fact]
    public void LaunchPaletteIsConsumedOnceAndExistingConversationPaletteWinsOnResume()
    {
        using var workspace = new TestWorkspace();
        var shell = ProcessProbe.Identify(Environment.ProcessId)!;
        var launches = new LaunchPresentationStore(workspace.Paths);
        var launch = launches.Prepare("launch", shell);
        var palette = launches.Consume("launch", shell);
        Assert.Equal(launch.Palette, palette);
        Assert.Null(launches.Consume("launch", shell));
        var identities = new IdentityStore(workspace.Paths);
        var first = identities.Get("codex:new", workspace.Root, initialPalette: palette);
        Assert.Equal(launch.Palette, first.Palette);
        Assert.Equal(first.Palette, identities.Get(first.Key, workspace.Root, initialPalette: Palette.Create()).Palette);
        var stale = launches.Prepare("stale", shell with { StartedUtcTicks = 1 });
        Assert.Null(launches.Consume(stale.AttachmentId, shell));
    }
}
