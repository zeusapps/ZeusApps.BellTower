using BellTower.IO;
using BellTower.Tests.Testing;
using Xunit;

namespace BellTower.Tests.IO;

// The tray refresh failure log: one entry per reason change, a recovery entry, and a health record written on transitions only.
// The refresh is the shared state drain, so the policy is the same for Claude Code and Codex sessions.
public sealed class RefreshHealthTests
{
    private sealed class ManualTime(DateTimeOffset now) : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = now;
        public override DateTimeOffset GetUtcNow() => Now;
    }

    private static string[] Log(TestWorkspace workspace, string code)
    {
        var path = Path.Combine(workspace.Paths.Root, "bell-tower.log");
        return File.Exists(path) ? File.ReadAllLines(path).Where(line => line.Contains(code, StringComparison.Ordinal)).ToArray() : [];
    }

    private static DateTimeOffset Start => new(2026, 11, 20, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void ARepeatedFailureIsLoggedOnceUntilItsReasonChanges()
    {
        using var workspace = new TestWorkspace();
        var clock = new ManualTime(Start);
        var health = new RefreshHealth(workspace.Paths, clock);
        for (var tick = 0; tick < 100; tick++)
        {
            health.Failed(new InvalidDataException("same reason"));
            clock.Now = clock.Now.AddSeconds(2);
        }
        Assert.Single(Log(workspace, "tray-refresh-failed"));
        Assert.Contains("tray-refresh-failed: InvalidDataException: same reason", Log(workspace, "tray-refresh-failed")[0]);

        health.Failed(new IOException("another reason"));
        Assert.Equal(2, Log(workspace, "tray-refresh-failed").Length);
        Assert.EndsWith("IOException: another reason", Log(workspace, "tray-refresh-failed")[1]);
        // The record keeps the first occurrence while the reason follows the latest one.
        var failing = RefreshHealth.Read(workspace.Paths)!;
        Assert.Equal(Start, failing.FailingSince);
        Assert.Equal("IOException: another reason", failing.Reason);
    }

    [Fact]
    public void RecoveryLogsOneLineAndTheRecordCarriesLastSuccess()
    {
        using var workspace = new TestWorkspace();
        var clock = new ManualTime(Start);
        var health = new RefreshHealth(workspace.Paths, clock);
        health.Succeeded();
        Assert.False(File.Exists(workspace.Paths.RefreshHealth));

        clock.Now = Start.AddMinutes(1);
        health.Failed(new InvalidDataException("first"));
        var failing = RefreshHealth.Read(workspace.Paths)!;
        Assert.Equal(clock.Now, failing.FailingSince);
        Assert.Equal(Start, failing.LastSuccess);

        clock.Now = Start.AddMinutes(3);
        health.Succeeded();
        health.Succeeded();
        Assert.Single(Log(workspace, "tray-refresh-recovered"));
        var recovered = RefreshHealth.Read(workspace.Paths)!;
        Assert.Null(recovered.FailingSince);
        Assert.Null(recovered.Reason);
        Assert.Equal(clock.Now, recovered.LastSuccess);
    }

    [Fact]
    public void ARestartedTrayRecoversAFailureRecordedByTheEarlierRunAndTheReasonIsBounded()
    {
        using var workspace = new TestWorkspace();
        var clock = new ManualTime(Start);
        new RefreshHealth(workspace.Paths, clock).Failed(new InvalidDataException(new string('x', 5000) + "\nsecond line"));
        var recorded = RefreshHealth.Read(workspace.Paths)!;
        Assert.Equal(RefreshHealth.MaxReasonLength, recorded.Reason!.Length);
        Assert.DoesNotContain('\n', recorded.Reason);

        clock.Now = Start.AddMinutes(2);
        new RefreshHealth(workspace.Paths, clock).Succeeded();
        Assert.Single(Log(workspace, "tray-refresh-recovered"));
        Assert.Null(RefreshHealth.Read(workspace.Paths)!.FailingSince);
    }
}
