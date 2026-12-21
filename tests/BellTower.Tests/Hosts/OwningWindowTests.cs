using BellTower.Core;
using BellTower.Hosts;
using BellTower.IO;
using BellTower.Tests.Testing;
using Xunit;

namespace BellTower.Tests.Hosts;

public sealed class OwningWindowTests
{
    private static ProcessIdentity Self => ProcessProbe.Identify(Environment.ProcessId)!;

    private sealed class Host(string kind, long? window) : ITerminalNavigator
    {
        public string HostKind => kind;
        public string Precision(Attachment attachment) => "window only";
        public Task<FocusResult> FocusAsync(Attachment attachment) => throw new InvalidOperationException("Reading the owning window never focuses.");
        public long? OwningWindow(Attachment attachment) => window;
    }

    private static Attachment Captured(string provider, string hostKind, ProcessIdentity process) =>
        new Attachment("a", provider, process, new(hostKind, Self, Self, 1234, "terminal-session") { ShellSource = "ancestry" }, "D:/example", DateTimeOffset.UtcNow)
            .Owned("observed");

    [Theory]
    [InlineData("claude", "windows-terminal", 11)]
    [InlineData("codex", "vscode", 22)]
    public void TheNavigatorRoutesTheQueryByHostKind(string provider, string hostKind, long expected)
    {
        var navigator = new Navigator([new Host("windows-terminal", 11), new Host("vscode", 22)]);
        Assert.Equal(expected, navigator.OwningWindow(Captured(provider, hostKind, Self)));
    }

    [Fact]
    public void ThereIsNoOwningWindowForASharedBackendAnEndedOrGoneSessionOrAnUnknownHost()
    {
        var navigator = new Navigator([new Host("windows-terminal", 11)]);
        var shared = NativeAdoption.Shared(Captured("codex", "windows-terminal", Self), "session-1", AgentModes.SharedBackend);
        Assert.Null(navigator.OwningWindow(shared));
        Assert.Null(navigator.OwningWindow(Captured("claude", "windows-terminal", Self) with { EndedAt = DateTimeOffset.UtcNow }));
        Assert.Null(navigator.OwningWindow(Captured("claude", "windows-terminal", new(int.MaxValue, 1))));
        Assert.Null(navigator.OwningWindow(Captured("claude", "unknown-host", Self)));
        Assert.Null(navigator.OwningWindow(null));
    }
}
