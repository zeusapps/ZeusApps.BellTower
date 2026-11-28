using System.Text.Json;
using BellTower.Core;
using BellTower.Diagnostics;
using BellTower.IO;
using BellTower.Tests.Providers;
using BellTower.Tests.Testing;
using Xunit;

namespace BellTower.Tests.Diagnostics;

// fix-null-process-hook-identity task 4.1: doctor describes a placeholder (no agent process, mode unknown) as "agent process not yet
// identified", apart from a proven shared backend, and the capability matrix states the repaired behavior for both providers.
public sealed class PlaceholderDiagnosticsTests
{
    private static void Track(TestWorkspace workspace, string provider, string session, Attachment attachment)
    {
        new AttachmentStore(workspace.Paths).Save(attachment);
        var state = new StateSnapshotStore(workspace.Paths).Read();
        state.Sessions[provider + ":" + session] = new SessionState { Key = provider + ":" + session, Provider = provider, SessionId = session, AttachmentId = attachment.Id };
        new StateSnapshotStore(workspace.Paths).Save(state);
    }

    [Fact]
    public void DoctorCountsPlaceholdersApartFromProvenSharedBackendsAndDirectAttachments()
    {
        using var workspace = new TestWorkspace();
        using var sleeper = DisposableSleeper.Start();
        var agent = ProcessProbe.Identify(sleeper.Id)!;
        foreach (var provider in new[] { "claude", "codex" })
        {
            Track(workspace, provider, "placeholder", NativeAdoption.AsPlaceholder(NativeAdoptionTests.Captured(provider, null, Guid.NewGuid().ToString("N")), "placeholder"));
        }
        var backend = NativeAdoption.Apply(NativeAdoptionTests.Captured("codex", null, "inherited"), "backend", AgentModes.SharedBackend, true).Attachment;
        Track(workspace, "codex", "backend", backend);
        Track(workspace, "claude", "direct", NativeAdoptionTests.Captured("claude", agent, NativeAdoption.OwnId("claude", agent)));

        using var report = JsonDocument.Parse(Json.Encode(new CaptureHealthReporter(workspace.Paths).Report()));
        var ownership = report.RootElement.GetProperty("ownership");
        Assert.Equal(2, ownership.GetProperty(CaptureHealthReporter.PlaceholderLabel).GetInt32());
        Assert.Equal(1, ownership.GetProperty("shared-runtime").GetInt32());
        Assert.Equal(1, ownership.GetProperty("observed").GetInt32());
        Assert.Contains("agent process not yet identified", CaptureHealthReporter.PlaceholderLabel);
        Assert.DoesNotContain("shared", CaptureHealthReporter.PlaceholderLabel);
    }

    [Fact]
    public void TheCapabilityMatrixStatesTheRepairedBehaviorForBothProvidersAndNoLongerCallsItARegression()
    {
        var row = CapabilityMatrix.Rows.Single(item => item.Surface == "Conversation whose first hook cannot identify the agent process");
        foreach (var provider in new[] { row.Claude, row.Codex })
        {
            Assert.Equal(CapabilityMatrix.Supported, provider.Status);
            Assert.Contains("placeholder", provider.Detail);
            Assert.Contains("agent process not yet identified", provider.Detail);
            Assert.DoesNotContain("known 0.1.11 regression", provider.Detail);
            Assert.DoesNotContain("restart the conversation", provider.Detail, StringComparison.OrdinalIgnoreCase);
        }
        Assert.Contains("ANALYSIS-265", row.Codex.Detail);
        Assert.Contains("ANALYSIS-242", row.Claude.Detail);
        Assert.Null(row.Proof);
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "ZeusApps.BellTower.slnx")))
        {
            directory = directory.Parent;
        }
        var document = File.ReadAllText(Path.Combine(directory!.FullName, "docs", "compatibility.md"));
        var line = document.Split('\n').Single(text => text.StartsWith("| Conversation whose first hook cannot identify the agent process |", StringComparison.Ordinal));
        Assert.Contains("agent process not yet identified", line);
        Assert.DoesNotContain("known 0.1.11 regression", line);
        Assert.Contains("supported", line.Split('|')[2]);
        Assert.Contains("supported", line.Split('|')[3]);
    }
}
