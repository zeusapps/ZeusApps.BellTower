using System.Diagnostics;
using System.Text.Json;
using BellTower.Core;
using BellTower.IO;
using BellTower.Protocol;
using BellTower.Tests.Testing;
using Xunit;

namespace BellTower.Tests.Providers;

// The hook ingress prints a Claude session title only from a fresh snapshot the tray published; everything else is neutral.
public sealed class HookOutputTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 30, 12, 0, 0, TimeSpan.Zero);

    private static JsonElement Input(string hook, string? source = null) =>
        JsonDocument.Parse(JsonSerializer.Serialize(new { session_id = "one", hook_event_name = hook, source })).RootElement;

    private static void Publish(TestWorkspace workspace, string key, string? name, DateTimeOffset at) =>
        new IdentityPresentationStore(workspace.Paths).Save(
            new SessionIdentity { Key = key, DefaultName = "Repo", Palette = Palette.Create() }, new GitContext(), at, name);

    [Theory]
    [InlineData("UserPromptSubmit", null, 0, true)]
    [InlineData("SessionStart", "startup", 0, true)]
    [InlineData("SessionStart", "resume", 0, true)]
    [InlineData("SessionStart", "clear", 0, true)]
    [InlineData("SessionStart", "compact", 0, false)]
    [InlineData("Stop", null, 0, false)]
    [InlineData("UserPromptSubmit", null, 31, false)]
    public void OnlyAFreshSnapshotAtSessionStartResumeOrPromptYieldsAClaudeTitle(string hook, string? source, int ageSeconds, bool emitted)
    {
        using var workspace = new TestWorkspace();
        Publish(workspace, "claude:one", "Change A | worktree: x", Now.AddSeconds(-ageSeconds));
        var output = HookOutput.For(workspace.Paths.Root, "claude", Input(hook, source), Now);
        if (!emitted)
        {
            Assert.Equal("{}", output);
            return;
        }
        using var document = JsonDocument.Parse(output);
        var specific = document.RootElement.GetProperty("hookSpecificOutput");
        Assert.Equal(hook, specific.GetProperty("hookEventName").GetString());
        Assert.Equal("Change A | worktree: x", specific.GetProperty("sessionTitle").GetString());
        Assert.Single(document.RootElement.EnumerateObject());
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("no-name")]
    [InlineData("codex")]
    public void AMissingSnapshotNoPublishedNameOrACodexSessionYieldsNeutralOutput(string case_)
    {
        using var workspace = new TestWorkspace();
        var provider = case_ == "codex" ? "codex" : "claude";
        if (case_ == "no-name")
        { Publish(workspace, "claude:one", null, Now); }
        if (case_ == "codex")
        { Publish(workspace, "codex:one", "Change A", Now); }
        Assert.Equal("{}", HookOutput.For(workspace.Paths.Root, provider, Input("UserPromptSubmit"), Now));
    }

    [Fact]
    public void AClearedStartReturnsASnapshotThatAppearsDuringTheWait()
    {
        using var workspace = new TestWorkspace();
        var pauses = 0;
        var output = HookOutput.For(workspace.Paths.Root, "claude", Input("SessionStart", "clear"), Now, _ =>
        {
            if (++pauses == 3)
            { Publish(workspace, "claude:one", "Change B", Now.AddMilliseconds(300)); }
        });
        Assert.Equal(3, pauses);
        using var document = JsonDocument.Parse(output);
        Assert.Equal("Change B", document.RootElement.GetProperty("hookSpecificOutput").GetProperty("sessionTitle").GetString());
    }

    [Fact]
    public void AClearedStartWithoutASnapshotWaitsOnlyTheBoundThenReturnsNeutral()
    {
        using var workspace = new TestWorkspace();
        var waited = TimeSpan.Zero;
        var output = HookOutput.For(workspace.Paths.Root, "claude", Input("SessionStart", "clear"), Now, pause => waited += pause);
        Assert.Equal("{}", output);
        Assert.Equal(HookOutput.ClearWait, waited);
    }

    [Theory]
    [InlineData("SessionStart", "startup")]
    [InlineData("SessionStart", "resume")]
    [InlineData("UserPromptSubmit", null)]
    public void OtherStartsAndPromptsNeverWait(string hook, string? source)
    {
        using var workspace = new TestWorkspace();
        var output = HookOutput.For(workspace.Paths.Root, "claude", Input(hook, source), Now, _ => Assert.Fail("must not wait"));
        Assert.Equal("{}", output);
    }

    [Theory]
    [InlineData("claude", "UserPromptSubmit", true)]
    [InlineData("codex", "UserPromptSubmit", false)]
    public async Task TheIngressExecutablePrintsTheTitleForClaudeOnlyAndOtherwiseNeutral(string provider, string hook, bool emitted)
    {
        using var workspace = new TestWorkspace();
        Publish(workspace, provider + ":one", "Unicode Δ name", DateTimeOffset.UtcNow);
        var start = new ProcessStartInfo(BuiltApplication.Ingress)
        { UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (var argument in new[] { "--provider", provider, "--data-dir", workspace.Paths.Root })
        { start.ArgumentList.Add(argument); }
        StandIns.ScrubEnvironment(start, workspace);
        using var process = Process.Start(start)!;
        process.StandardInput.Write(JsonSerializer.Serialize(new { session_id = "one", cwd = workspace.Root, hook_event_name = hook }));
        process.StandardInput.Close();
        var stdout = process.StandardOutput.ReadToEndAsync();
        Assert.True(process.WaitForExit(10000));
        var text = (await stdout).Trim();
        Assert.Equal(0, process.ExitCode);
        if (!emitted)
        {
            Assert.Equal("{}", text);
            return;
        }
        using var document = JsonDocument.Parse(text);
        Assert.Equal("Unicode Δ name", document.RootElement.GetProperty("hookSpecificOutput").GetProperty("sessionTitle").GetString());
    }
}
