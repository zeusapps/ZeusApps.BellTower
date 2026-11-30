using System.Text.Json;
using BellTower.Diagnostics;
using BellTower.IO;
using BellTower.Providers;
using BellTower.Sessions;
using BellTower.Tests.Testing;
using Xunit;

namespace BellTower.Tests.Diagnostics;

// Doctor prints one short fact per surface and provider (state and a one-sentence reason); the evidence lives only in
// docs/compatibility.md, which has a row of the same surface name. These tests check states, not prose.
public sealed class CapabilityMatrixTests
{
    private static readonly string[] States = [CapabilityMatrix.Supported, CapabilityMatrix.Unverified, CapabilityMatrix.Restricted, CapabilityMatrix.Unfinished];

    private static string Name(JsonElement element, string wanted) =>
        element.EnumerateObject().Single(property => string.Equals(property.Name, wanted, StringComparison.OrdinalIgnoreCase)).Name;

    [Fact]
    public void EveryRowIsOneSurfaceAndProviderWithAKnownStateAndAShortReason()
    {
        Assert.NotEmpty(CapabilityMatrix.Rows);
        Assert.Equal(CapabilityMatrix.Rows.Count, CapabilityMatrix.Rows.Select(row => (row.Surface, row.Provider)).Distinct().Count());
        foreach (var row in CapabilityMatrix.Rows)
        {
            Assert.Contains(row.Provider, new[] { "claude", "codex" });
            Assert.Contains(row.State, States);
            Assert.InRange(row.Reason.Length, 1, 200);
        }
        // Nothing is recorded as a proven restriction: a restriction needs the proof, fallback and regression row in the document first.
        Assert.DoesNotContain(CapabilityMatrix.Rows, row => row.State == CapabilityMatrix.Restricted);
    }

    [Fact]
    public void ASurfaceThatOneProviderLacksHasNoRowForIt()
    {
        // Claude Code has no Bell Tower runtime and no shared backend, so those surfaces carry a Codex row only.
        Assert.DoesNotContain(CapabilityMatrix.Rows, row => row.Provider == "claude" && row.Surface.StartsWith("Native name and runtime status: Codex", StringComparison.Ordinal));
        Assert.DoesNotContain(CapabilityMatrix.Rows, row => row.Provider == "claude" && row.Surface.StartsWith("Plain default codex", StringComparison.Ordinal));
        Assert.Contains(CapabilityMatrix.Rows, row => row.Provider == "codex" && row.Surface == "Native name and runtime status: Codex owned runtime");
    }

    // docs/compatibility.md is the one place for evidence: every surface doctor prints is a row there, and the state each provider cell
    // leads with is the state doctor prints.
    [Fact]
    public void EverySurfaceIsARowOfTheCompatibilityDocumentWithTheSameStates()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "ZeusApps.BellTower.slnx")))
        {
            directory = directory.Parent;
        }
        var table = File.ReadAllLines(Path.Combine(directory!.FullName, "docs", "compatibility.md"))
            .Where(line => line.StartsWith("| ", StringComparison.Ordinal)).Select(line => line.Split('|').Select(cell => cell.Trim()).ToArray())
            .Where(cells => cells.Length >= 4).GroupBy(cells => cells[1], StringComparer.Ordinal).ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);
        static string First(string cell) =>
            States.OrderBy(word => cell.Replace("*", "").IndexOf(word, StringComparison.OrdinalIgnoreCase) is var at && at < 0 ? int.MaxValue : at).First();
        foreach (var row in CapabilityMatrix.Rows)
        {
            Assert.True(table.TryGetValue(row.Surface, out var cells), "docs/compatibility.md lacks the row: " + row.Surface);
            Assert.Equal(row.State, First(cells![row.Provider == "claude" ? 2 : 3]));
        }
    }

    [Fact]
    public void DoctorReportsTheRowsTheDeferredClaudeNativeWriteAndTheIdentityDocument()
    {
        using var workspace = new TestWorkspace();
        using var report = JsonDocument.Parse(Json.Encode(new DiagnosticsReporter(workspace.Paths).Report()));
        var root = report.RootElement;
        var matrix = root.GetProperty(Name(root, "capabilityMatrix"));
        Assert.Equal(CapabilityMatrix.Rows.Count, matrix.GetProperty(Name(matrix, "rows")).GetArrayLength());
        var claude = root.GetProperty(Name(root, "claude"));
        var naming = claude.GetProperty(Name(claude, "nameSynchronization")).GetString()!;
        Assert.Contains("sync-native-session-titles", naming);
        Assert.Equal("docs/session-identity.md", root.GetProperty(Name(root, "identityDocumentation")).GetString());
    }

    [Theory]
    [InlineData(false, "off", "window only (Windows Terminal)", false)]
    [InlineData(true, "on", "window only (Windows Terminal), the provider owns the tab title", false)]
    [InlineData(true, "on", "tab (Windows Terminal) for sessions started after the setting took effect", true)]
    public void DoctorReportsTheNativePresentationStateAndBothPrecisionsPerProvider(bool enabled, string state, string now, bool titleStep)
    {
        using var workspace = new TestWorkspace();
        new ConfigStore(workspace.Paths).Update(config => config.NativePresentation = enabled);
        if (titleStep)
        {
            ProviderTitleFixture.Apply(workspace.Paths, "claude", "codex");
        }
        using var report = JsonDocument.Parse(Json.Encode(new DiagnosticsReporter(workspace.Paths).Report()));
        var native = report.RootElement.GetProperty(Name(report.RootElement, "nativeSessions"));
        Assert.Equal(state, native.GetProperty(Name(native, "setting")).GetString());
        foreach (var provider in new[] { "claudeDirect", "codexNoDaemon" })
        {
            var item = native.GetProperty(Name(native, provider));
            Assert.Equal(now, item.GetProperty(Name(item, "navigationNow")).GetString());
            Assert.Contains(titleStep ? "Bell Tower title for sessions started after" : "provider-owned", item.GetProperty(Name(item, "title")).GetString());
        }
    }

    // No refusal label claims a restriction or a completed capability: each states an unavailable access with its own reason.
    [Fact]
    public void EveryAccessRefusalLabelNamesAnUnavailableReasonAndNeverClaimsRestrictionOrCompletion()
    {
        var labels = new List<string> { CodexAccessStatus.NoRuntime, CodexAccessStatus.ConnectionFailed, CodexAccessStatus.Mismatch, CodexAccessStatus.Unverified };
        var shared = new List<string>();
        foreach (var failure in Enum.GetValues<CodexTransportFailure>())
        {
            var label = CodexAccessStatus.For(new CodexAccess.Shared("home"), new CodexTransportException(failure, "message"));
            if (failure == CodexTransportFailure.BackedOff)
            {
                Assert.Null(label);
                continue;
            }
            if (failure is not (CodexTransportFailure.ThreadUnmapped or CodexTransportFailure.ThreadUnverified))
            {
                shared.Add(label!);
            }
            labels.Add(label!);
        }
        Assert.Equal(shared.Count, shared.Distinct().Count());
        foreach (var label in labels)
        {
            Assert.StartsWith("unavailable: ", label, StringComparison.Ordinal);
            Assert.DoesNotContain("restrict", label, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotMatch(@"\bsupported\b", label);
            Assert.DoesNotContain("complete", label, StringComparison.OrdinalIgnoreCase);
        }
        var elevated = CodexAccessStatus.For(new CodexAccess.Shared("home"), new CodexTransportException(CodexTransportFailure.ElevatedPeer, "m"));
        Assert.Equal("unavailable: shared backend runs elevated", elevated);
    }
}
