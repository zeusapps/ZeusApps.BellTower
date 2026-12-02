using BellTower.Core;
using BellTower.Sessions;
using BellTower.Tests.Testing;
using Xunit;

namespace BellTower.Tests.Sessions;

public sealed class ChangeProgressReaderTests
{
    private static string Tasks(string root, string change, string text)
    {
        var folder = Path.Combine(root, "openspec", "changes", change);
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, "tasks.md");
        File.WriteAllText(path, text);
        return path;
    }

    private static SessionIdentity Identity(string change, string? working = null, string? planning = null, string? launch = null) =>
        new() { Key = "claude:one", Palette = Palette.Series[0], Change = change, ChangeSource = "user", WorkingCheckout = working, SelectionRoot = planning, LaunchDirectory = launch };

    [Fact]
    public void TheWorkingCheckoutCopyWinsOverThePlanningRootAndTheLaunchDirectory()
    {
        using var workspace = new TestWorkspace();
        var (worktree, planning) = (Path.Combine(workspace.Root, "wt"), Path.Combine(workspace.Root, "main"));
        Tasks(worktree, "add-x", "- [x] a\n- [x] b\n- [ ] c\n");
        Tasks(planning, "add-x", "- [ ] a\n- [ ] b\n- [ ] c\n");
        var identity = Identity("add-x", worktree, planning, planning);
        Assert.Equal(new(ProgressState.InProgress, 2, 3), new ChangeProgressReader().Read(identity, planning));
        Assert.Equal(new(ProgressState.InProgress, 0, 3), new ChangeProgressReader().Read(Identity("add-x", null, planning, worktree), worktree));
    }

    [Fact]
    public void MissingFilesAndFoldersReadAsPlanningArchivedOrNothing()
    {
        using var workspace = new TestWorkspace();
        var root = workspace.Root;
        Directory.CreateDirectory(Path.Combine(root, "openspec", "changes", "planned"));
        Directory.CreateDirectory(Path.Combine(root, "openspec", "changes", "archive", "2026-12-02-x"));
        Directory.CreateDirectory(Path.Combine(root, "openspec", "changes", "archive", "2026-12-02-add-x"));
        var reader = new ChangeProgressReader();
        Assert.Equal(ChangeProgress.Planning, reader.Read(Identity("planned", root), root));
        Assert.Equal(ChangeProgress.Archived, reader.Read(Identity("x", root), root));
        Assert.Equal(ChangeProgress.None, reader.Read(Identity("add", root), root));
        Assert.Equal(ChangeProgress.None, reader.Read(Identity("unknown", root), root));
        Assert.Equal(ChangeProgress.None, reader.Read(new SessionIdentity { Key = "codex:one", Palette = Palette.Series[0] }, root));
    }

    [Fact]
    public void AnUnchangedFileIsNotReadAgainAndAnUnreadableOneKeepsTheLastGoodValue()
    {
        using var workspace = new TestWorkspace();
        var path = Tasks(workspace.Root, "add-x", "- [x] a\n- [ ] b\n");
        var reads = 0;
        var fail = false;
        var reader = new ChangeProgressReader(readText: file =>
        {
            reads++;
            return fail ? throw new IOException("locked") : File.ReadAllText(file);
        });
        var identity = Identity("add-x", workspace.Root);
        Assert.Equal(1, reader.Read(identity, workspace.Root).Checked);
        reader.Read(identity, workspace.Root);
        Assert.Equal(1, reads);
        File.WriteAllText(path, "- [x] a\n- [x] b\n- [ ] c\n");
        File.SetLastWriteTimeUtc(path, DateTime.UtcNow.AddMinutes(1));
        Assert.Equal(2, reader.Read(identity, workspace.Root).Checked);
        fail = true;
        File.WriteAllText(path, "- [x] a\n");
        File.SetLastWriteTimeUtc(path, DateTime.UtcNow.AddMinutes(2));
        Assert.Equal(2, reader.Read(identity, workspace.Root).Checked);
        Assert.Equal(3, reads);
    }
}
