using System.Diagnostics;
using BellTower.Core;
using BellTower.Hosts;
using BellTower.IO;
using BellTower.Tests.Testing;
using Xunit;

namespace BellTower.Tests.Hosts;

public sealed class PresentationSchedulerTests
{
    private sealed class RecordingWriter : ITerminalPresentationWriter
    {
        public List<DesiredTerminalPresentation> Requests { get; } = [];
        public bool Success { get; set; } = true;
        public Task<bool> WriteAsync(DesiredTerminalPresentation desired, CancellationToken cancellation)
        {
            Requests.Add(desired);
            return Task.FromResult(Success);
        }
    }

    private sealed class PartialWriter(bool throws) : ITerminalPresentationWriter
    {
        public List<DesiredTerminalPresentation> Requests { get; } = [];
        public Dictionary<string, string> VisibleTitles { get; } = [];
        public Task<bool> WriteAsync(DesiredTerminalPresentation desired, CancellationToken cancellation)
        {
            Requests.Add(desired);
            VisibleTitles[desired.AttachmentId] = desired.Title;
            if (desired.Title == "B")
            {
                if (throws)
                {
                    throw new IOException("partial-write-result-unknown");
                }
                return Task.FromResult(false);
            }
            return Task.FromResult(true);
        }
    }

    private static SessionState Register(TestWorkspace workspace, string provider, ProcessIdentity? shell = null, bool managedBackground = false)
    {
        var current = ProcessProbe.Identify(Environment.ProcessId)!;
        new AttachmentStore(workspace.Paths).Save(new(provider, provider, current, new("windows-terminal", shell ?? current), workspace.Root,
            DateTimeOffset.UtcNow, ManagedTitle: true, ManagedBackground: managedBackground));
        new StateStore(workspace.Paths).Record(TestWorkspace.ConfirmedPermission() with
        {
            Provider = provider,
            AttachmentId = provider,
            Directory = workspace.Root
        });
        return new StateStore(workspace.Paths).Drain().Sessions[provider + ":session-1"];
    }

    [Theory]
    [InlineData("claude", false)]
    [InlineData("claude", true)]
    [InlineData("codex", false)]
    [InlineData("codex", true)]
    public async Task PartialFailedWriteInvalidatesOldReceiptAndRestoresFormerDesiredTitle(string provider, bool throws)
    {
        using var workspace = new TestWorkspace();
        var session = Register(workspace, provider);
        var independent = Register(workspace, provider == "claude" ? "codex" : "claude");
        var identities = new IdentityStore(workspace.Paths);
        var identity = identities.Get(session.Key, workspace.Root);
        identity.ManualName = "A";
        identities.Save(identity);
        var other = identities.Get(independent.Key, workspace.Root);
        other.ManualName = "Independent";
        identities.Save(other);
        var episode = session.Episode;
        var palette = identity.Palette;
        var now = DateTimeOffset.UtcNow;
        var writer = new PartialWriter(throws);
        using var pump = new TerminalTitlePump(workspace.Paths, new CheckoutCache(_ => new()), writer, () => now);
        await pump.RefreshAsync([session, independent]);
        Assert.Equal("A", writer.VisibleTitles[session.AttachmentId]);
        identity.ManualName = "B";
        identities.Save(identity);
        await pump.RefreshAsync([session, independent]);
        Assert.Equal("B", writer.VisibleTitles[session.AttachmentId]);
        await pump.RefreshAsync([session, independent]);
        Assert.Equal(2, writer.Requests.Count(request => request.AttachmentId == session.AttachmentId));
        identity.ManualName = "A";
        identities.Save(identity);
        await pump.RefreshAsync([session, independent]);
        Assert.Equal("A", writer.VisibleTitles[session.AttachmentId]);
        Assert.Equal(new[] { "A", "B", "A" }, writer.Requests.Where(request => request.AttachmentId == session.AttachmentId).Select(request => request.Title));
        await pump.RefreshAsync([session, independent]);
        Assert.Equal(3, writer.Requests.Count(request => request.AttachmentId == session.AttachmentId));
        Assert.Single(writer.Requests, request => request.AttachmentId == independent.AttachmentId);
        Assert.Equal("Independent", writer.VisibleTitles[independent.AttachmentId]);
        Assert.Equal(episode, new StateStore(workspace.Paths).Read().Sessions[session.Key].Episode);
        Assert.Equal(palette, identities.Get(session.Key, workspace.Root).Palette);
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public async Task FreshUnchangedTicksLaunchNoWriterOrGitAndChangedIdentityWritesOnce(string provider)
    {
        using var workspace = new TestWorkspace();
        var session = Register(workspace, provider);
        var identity = new IdentityStore(workspace.Paths).Get(session.Key, workspace.Root);
        var now = DateTimeOffset.UtcNow;
        var reads = 0;
        var cache = new CheckoutCache(_ => { reads++; return new("feature"); }, () => now);
        var writer = new RecordingWriter();
        using var pump = new TerminalTitlePump(workspace.Paths, cache, writer, () => now);
        await pump.RefreshAsync([session]);
        for (var tick = 0; tick < 100; tick++)
        {
            await pump.RefreshAsync([session]);
            // Overview and title scheduling share the same cache.
            Assert.Equal("feature", (await cache.ReadAsync(workspace.Root)).Branch);
        }
        Assert.Single(writer.Requests);
        Assert.Equal(1, reads);
        var palette = identity.Palette;
        var episode = session.Episode;
        identity.ManualName = "Changed";
        new IdentityStore(workspace.Paths).Save(identity);
        await pump.RefreshAsync([session]);
        await pump.RefreshAsync([session]);
        Assert.Equal(2, writer.Requests.Count);
        Assert.Equal("Changed | feature", writer.Requests[1].Title);
        Assert.Equal(1, reads);
        Assert.Equal(episode, new StateStore(workspace.Paths).Read().Sessions[session.Key].Episode);
        Assert.Equal(palette, new IdentityStore(workspace.Paths).Get(session.Key, workspace.Root).Palette);
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public async Task UnchangedPresentationIsWrittenAgainOnceAfterTheReassertionIntervalWithoutGit(string provider)
    {
        using var workspace = new TestWorkspace();
        var session = Register(workspace, provider);
        var start = DateTimeOffset.UtcNow;
        var now = start;
        var reads = 0;
        // The checkout cache keeps its own fresh clock, so only the rewrite path is observed.
        var cache = new CheckoutCache(_ => { reads++; return new("feature"); }, () => start);
        var writer = new RecordingWriter();
        using var pump = new TerminalTitlePump(workspace.Paths, cache, writer, () => now);
        await pump.RefreshAsync([session]);
        now = start.AddSeconds(119);
        await pump.RefreshAsync([session]);
        Assert.Single(writer.Requests);
        now = start.AddSeconds(120);
        await pump.RefreshAsync([session]);
        await pump.RefreshAsync([session]);
        Assert.Equal(2, writer.Requests.Count);
        Assert.Equal(writer.Requests[0], writer.Requests[1]);
        Assert.Equal(1, reads);
    }

    [Fact]
    public async Task FailedRewriteFallsIntoBackoffAndASuccessRestartsTheInterval()
    {
        using var workspace = new TestWorkspace();
        var session = Register(workspace, "claude");
        var start = DateTimeOffset.UtcNow;
        var now = start;
        var writer = new RecordingWriter();
        using var pump = new TerminalTitlePump(workspace.Paths, new CheckoutCache(_ => new()), writer, () => now);
        await pump.RefreshAsync([session]);
        writer.Success = false;
        now = start.AddSeconds(120);
        await pump.RefreshAsync([session]);
        Assert.Equal(2, writer.Requests.Count);
        now = start.AddSeconds(121);
        await pump.RefreshAsync([session]);
        Assert.Equal(2, writer.Requests.Count);
        writer.Success = true;
        now = start.AddSeconds(122);
        await pump.RefreshAsync([session]);
        Assert.Equal(3, writer.Requests.Count);
        now = start.AddSeconds(241);
        await pump.RefreshAsync([session]);
        Assert.Equal(3, writer.Requests.Count);
        now = start.AddSeconds(242);
        await pump.RefreshAsync([session]);
        Assert.Equal(4, writer.Requests.Count);
    }

    [Fact]
    public async Task SimultaneousProvidersAreRewrittenEachWithTheirOwnPresentation()
    {
        using var workspace = new TestWorkspace();
        var second = Process.Start(new ProcessStartInfo("ping", "-n 60 127.0.0.1") { CreateNoWindow = true, UseShellExecute = false, RedirectStandardOutput = true })!;
        try
        {
            var shells = new Dictionary<string, ProcessIdentity>
            {
                ["claude"] = ProcessProbe.Identify(Environment.ProcessId)!,
                ["codex"] = ProcessProbe.Identify(second.Id)!
            };
            var claude = Register(workspace, "claude", shells["claude"], managedBackground: true);
            var codex = Register(workspace, "codex", shells["codex"], managedBackground: true);
            var identities = new IdentityStore(workspace.Paths);
            var backgrounds = new Dictionary<string, string>
            {
                ["claude"] = identities.Get(claude.Key, workspace.Root).Palette.Background,
                ["codex"] = identities.Get(codex.Key, workspace.Root).Palette.Background
            };
            var start = DateTimeOffset.UtcNow;
            var now = start;
            var writer = new RecordingWriter();
            using var pump = new TerminalTitlePump(workspace.Paths, new CheckoutCache(_ => new()), writer, () => now);
            await pump.RefreshAsync([claude, codex]);
            now = start.AddMinutes(2);
            await pump.RefreshAsync([claude, codex]);
            Assert.Equal(4, writer.Requests.Count);
            foreach (var provider in new[] { "claude", "codex" })
            {
                var own = writer.Requests.Where(request => request.AttachmentId == provider).ToArray();
                Assert.Equal(2, own.Length);
                Assert.Equal(own[0], own[1]);
                Assert.Equal(provider, own[1].Provider);
                Assert.Equal(shells[provider], own[1].Shell);
                Assert.Equal(backgrounds[provider], own[1].Background);
            }
            Assert.NotEqual(shells["claude"], shells["codex"]);
        }
        finally
        {
            second.Kill();
            second.Dispose();
        }
    }

    private sealed class RestoringWriter(DataPaths paths) : ITerminalPresentationWriter
    {
        public Task<bool> WriteAsync(DesiredTerminalPresentation desired, CancellationToken cancellation) => Task.FromResult(true);
        public Task<bool> RestoreAsync(string attachmentId, CancellationToken cancellation)
        {
            var records = new TitleRestoreStore(paths);
            foreach (var record in records.OwnedBy(attachmentId))
            {
                records.Remove(record.Shell);
            }
            return Task.FromResult(true);
        }
    }

    [Fact]
    public async Task EndingAPresentedSessionLogsTheRestoreOnce()
    {
        using var workspace = new TestWorkspace();
        var session = Register(workspace, "claude");
        new TitleRestoreStore(workspace.Paths).Save(new("claude", ProcessProbe.Identify(Environment.ProcessId)!, "before", "written") { Colored = true });
        var logs = new List<string>();
        using var pump = new TerminalTitlePump(workspace.Paths, new CheckoutCache(_ => new()), new RestoringWriter(workspace.Paths), log: logs.Add);
        await pump.RefreshAsync([session]);
        Assert.DoesNotContain("title-restored", logs);
        session.Ended = true;
        await pump.RefreshAsync([session]);
        await pump.RefreshAsync([session]);
        Assert.Single(logs, "title-restored");
    }

    private sealed class PartlyRestoringWriter(DataPaths paths, ProcessIdentity failing) : ITerminalPresentationWriter
    {
        public Task<bool> WriteAsync(DesiredTerminalPresentation desired, CancellationToken cancellation) => Task.FromResult(true);
        public Task<bool> RestoreAsync(string attachmentId, CancellationToken cancellation)
        {
            var records = new TitleRestoreStore(paths);
            foreach (var record in records.OwnedBy(attachmentId).Where(record => record.Shell != failing))
            {
                records.Remove(record.Shell);
            }
            return Task.FromResult(false);
        }
    }

    [Fact]
    public async Task PartialRestoreStillLogsTheShellGivenBack()
    {
        using var workspace = new TestWorkspace();
        var session = Register(workspace, "claude");
        var failing = new ProcessIdentity(Environment.ProcessId + 1, 1);
        var store = new TitleRestoreStore(workspace.Paths);
        store.Save(new("claude", ProcessProbe.Identify(Environment.ProcessId)!, "before", "written") { Colored = true });
        store.Save(new("claude", failing, "before", "written") { Colored = true });
        var logs = new List<string>();
        using var pump = new TerminalTitlePump(workspace.Paths, new CheckoutCache(_ => new()), new PartlyRestoringWriter(workspace.Paths, failing), log: logs.Add);
        await pump.RefreshAsync([session]);
        session.Ended = true;
        await pump.RefreshAsync([session]);
        Assert.Single(logs, "title-restored");
        Assert.Single(logs, "title-restore-unavailable");
    }

    [Fact]
    public async Task CacheFreshnessAndExplicitInvalidationObserveBranchChangeWithoutParallelReaders()
    {
        using var workspace = new TestWorkspace();
        var now = DateTimeOffset.UtcNow;
        var branch = "first";
        var reads = 0;
        var active = 0;
        var peak = 0;
        var cache = new CheckoutCache(_ =>
        {
            var concurrent = Interlocked.Increment(ref active);
            peak = Math.Max(peak, concurrent);
            Interlocked.Increment(ref reads);
            Interlocked.Decrement(ref active);
            return new(branch);
        }, () => now);
        await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => cache.ReadAsync(workspace.Root)));
        Assert.Equal(1, reads);
        Assert.Equal(1, peak);
        branch = "second";
        Assert.Equal("first", (await cache.ReadAsync(workspace.Root)).Branch);
        now = now.AddSeconds(5);
        Assert.Equal("second", (await cache.ReadAsync(workspace.Root)).Branch);
        branch = "third";
        await cache.InvalidateAsync(workspace.Root);
        Assert.Equal("third", (await cache.ReadAsync(workspace.Root)).Branch);
        Assert.Equal(3, reads);
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public async Task FailedTargetBacksOffAndLogsAtMostOnceAMinuteAndChangesResetRetry(string provider)
    {
        using var workspace = new TestWorkspace();
        var session = Register(workspace, provider);
        var now = DateTimeOffset.UtcNow;
        var origin = now;
        var writer = new RecordingWriter { Success = false };
        var logs = new List<string>();
        using var pump = new TerminalTitlePump(workspace.Paths, new CheckoutCache(_ => new()), writer, () => now, logs.Add);
        var attempts = new List<int>();
        for (var second = 0; second <= 180; second++)
        {
            var before = writer.Requests.Count;
            now = origin.AddSeconds(second);
            await pump.RefreshAsync([session]);
            if (writer.Requests.Count != before)
            {
                attempts.Add(second);
            }
        }
        Assert.Equal(new[] { 0, 2, 7, 22, 52, 112, 172 }, attempts);
        Assert.Equal(3, logs.Count);
        var identity = new IdentityStore(workspace.Paths).Get(session.Key, workspace.Root);
        identity.ManualName = "Retry changed";
        new IdentityStore(workspace.Paths).Save(identity);
        writer.Success = true;
        await pump.RefreshAsync([session]);
        Assert.Equal(8, writer.Requests.Count);
        await pump.RefreshAsync([session]);
        Assert.Equal(8, writer.Requests.Count);
    }

    [Fact]
    public async Task MixedProvidersSkipDeadAndUnavailableTargetsAndDoNotCrossReusePresentation()
    {
        using var workspace = new TestWorkspace();
        var claude = Register(workspace, "claude");
        var codex = Register(workspace, "codex");
        var writer = new RecordingWriter();
        var reads = 0;
        using var pump = new TerminalTitlePump(workspace.Paths, new CheckoutCache(_ => { reads++; return new(); }), writer);
        await pump.RefreshAsync([claude, codex]);
        Assert.Equal(2, writer.Requests.Count);
        Assert.Equal(2, writer.Requests.Select(request => request.AttachmentId).Distinct().Count());
        Assert.Equal(1, reads);
        new BellTower.Sessions.AttachmentLifecycle(workspace.Paths).Detach("claude");
        codex.AttachmentHealth = "unavailable";
        await pump.RefreshAsync([claude, codex]);
        Assert.Equal(2, writer.Requests.Count);
        Assert.Equal(1, reads);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TimeoutAndCancellationReapOnlyOwnedHelperAndAllowTheNextLaunch(bool cancel)
    {
        using var workspace = new TestWorkspace();
        var pidFile = Path.Combine(workspace.Root, "owned-pid.txt");
        var script = Path.Combine(workspace.Root, "sleep.ps1");
        // Write under a temporary name and rename, so the test never reads a half-written PID file.
        File.WriteAllText(script, "$f = '" + pidFile.Replace("'", "''") + "'\n[IO.File]::WriteAllText($f + '.tmp', [string]$PID)\n[IO.File]::Move($f + '.tmp', $f)\nStart-Sleep -Seconds 30");
        var start = new ProcessStartInfo("powershell.exe") { WorkingDirectory = workspace.Root };
        foreach (var argument in new[] { "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass", "-File", script })
        {
            start.ArgumentList.Add(argument);
        }
        using var runner = new OwnedProcessRunner();
        using var cancellation = new CancellationTokenSource();
        var run = runner.RunAsync(start, "", TimeSpan.FromSeconds(8), cancellation.Token);
        var deadline = DateTime.UtcNow.AddSeconds(5);
        while (!File.Exists(pidFile) && DateTime.UtcNow < deadline)
        {
            await Task.Delay(20);
        }
        Assert.True(File.Exists(pidFile));
        var pid = int.Parse(File.ReadAllText(pidFile));
        var helper = ProcessProbe.Identify(pid)!;
        if (cancel)
        {
            cancellation.Cancel();
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => run);
        }
        else
        {
            Assert.False(await run);
        }
        Assert.Null(runner.ActiveProcessId);
        Assert.Equal(ProcessLiveness.Ended, ProcessProbe.Inspect(helper));
        Assert.Equal(ProcessLiveness.Live, ProcessProbe.Inspect(ProcessProbe.Identify(Environment.ProcessId)!));
        var next = new ProcessStartInfo("powershell.exe") { WorkingDirectory = workspace.Root };
        foreach (var argument in new[] { "-NoProfile", "-NonInteractive", "-Command", "exit 0" })
        {
            next.ArgumentList.Add(argument);
        }
        Assert.True(await runner.RunAsync(next, "", TimeSpan.FromSeconds(5), CancellationToken.None));
        Assert.Equal(2, runner.LaunchCount);
        Assert.Null(runner.ActiveProcessId);
    }
}
