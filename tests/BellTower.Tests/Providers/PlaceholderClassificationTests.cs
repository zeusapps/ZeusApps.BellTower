using BellTower.Core;
using BellTower.Hosts;
using BellTower.IO;
using BellTower.Providers;
using BellTower.Tests.FieldAcceptance;
using BellTower.Tests.Testing;
using Xunit;

namespace BellTower.Tests.Providers;

// fix-null-process-hook-identity tasks 1.1 and 1.2: a capture with no agent process and no proven shared backend is a placeholder with the
// stable session-derived identifier, whichever producer wrote it (current ingress, or a 0.1.11-shaped capture), and a proven shared backend
// never is.
[Collection(ProcessEnvironmentCollection.Name)]
public sealed class PlaceholderClassificationTests
{
    private const string Session = "classified";

    // Captures as the producers shaped them: (provider, capture, ownership, id, expected as a placeholder).
    public static TheoryData<string, string, string, string?> ProcessLessShapes => new()
    {
        // A plain Claude capture of the 0.1.11 ingress: a random identifier per hook, no process.
        { "claude", AgentModes.Unknown, "observed", "0f0f0f0f0f0f0f0f0f0f0f0f0f0f0f0f" },
        // A Codex unknown-mode capture, with and without an inherited launch identifier.
        { "codex", AgentModes.Unknown, "observed", "0f0f0f0f0f0f0f0f0f0f0f0f0f0f0f0f" },
        { "codex", AgentModes.Unknown, "managed", "att-launch" },
        { "codex", AgentModes.Unknown, "observed", null }
    };

    private static NativeAdoption.Outcome Outcome(string provider, string mode, string ownership, string? id, ProcessIdentity? process = null) =>
        NativeAdoption.Apply(NativeAdoptionTests.Captured(provider, process, id ?? "inherited", ownership), Session, mode, AgentModeClassifier.MayShareBackend(provider));

    [Theory]
    [MemberData(nameof(ProcessLessShapes))]
    public void AProcessLessCaptureOfEitherShapeIsOnePlaceholderIdentifierPerConversation(string provider, string mode, string ownership, string? id)
    {
        using var workspace = new TestWorkspace();
        var attachments = new AttachmentStore(workspace.Paths);
        var identifiers = new HashSet<string>();
        for (var hook = 0; hook < 3; hook++)
        {
            // The wire identifier differs per hook for a random identifier; the adopted one never does.
            var wire = Outcome(provider, mode, ownership, id is null ? null : hook == 0 ? id : Guid.NewGuid().ToString("N"));
            var adopted = CaptureAdoption.Adopt(attachments, wire.Attachment, wire.Dedicated, "Launch name", "launch-change", Session, DateTimeOffset.UtcNow, resume: false);
            Assert.True(adopted.Placeholder);
            Assert.False(adopted.Launch);
            Assert.Null(adopted.Name);
            Assert.Null(adopted.Change);
            Assert.Null(adopted.Supersedes);
            Assert.Equal("shared-runtime", adopted.Attachment.Ownership);
            Assert.Null(adopted.Attachment.Process);
            identifiers.Add(adopted.Attachment.Id);
        }
        Assert.Equal([NativeAdoption.SharedId(provider, Session)], identifiers);
        Assert.Single(attachments.List());
    }

    [Fact]
    public void AClaudeBellTowerCaptureWithNoProcessKeepsItsLaunchIdentifierAndACodexOneBecomesAPlaceholder()
    {
        using var workspace = new TestWorkspace();
        var attachments = new AttachmentStore(workspace.Paths);
        // Claude Code cannot share a backend, so the shared policy keeps the launch capture direct: not a placeholder.
        var claude = Outcome("claude", AgentModes.Unknown, "managed", "att-launch");
        Assert.True(claude.Dedicated);
        var kept = CaptureAdoption.Adopt(attachments, claude.Attachment, claude.Dedicated, "Launch name", "launch-change", Session, DateTimeOffset.UtcNow, resume: false);
        Assert.False(kept.Placeholder);
        Assert.True(kept.Launch);
        Assert.Equal("att-launch", kept.Attachment.Id);
        Assert.Equal("managed", kept.Attachment.Ownership);
        Assert.Equal("Launch name", kept.Name);
        // Codex may share a backend, so the same capture fails closed and is a placeholder that gets its presentation at the upgrade.
        var codex = Outcome("codex", AgentModes.Unknown, "managed", "att-launch");
        Assert.False(codex.Dedicated);
        var held = CaptureAdoption.Adopt(attachments, codex.Attachment, codex.Dedicated, "Launch name", "launch-change", Session, DateTimeOffset.UtcNow, resume: false);
        Assert.True(held.Placeholder);
        Assert.False(held.Launch);
        Assert.Equal(NativeAdoption.SharedId("codex", Session), held.Attachment.Id);
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void ADirectCaptureAndAProvenSharedBackendAreNotPlaceholders(string provider)
    {
        using var workspace = new TestWorkspace();
        using var sleeper = DisposableSleeper.Start();
        var attachments = new AttachmentStore(workspace.Paths);
        var agent = ProcessProbe.Identify(sleeper.Id)!;
        var direct = Outcome(provider, provider == "claude" ? AgentModes.InteractiveClient : AgentModes.EmbeddedRuntime, "observed", NativeAdoption.OwnId(provider, agent), agent);
        var adopted = CaptureAdoption.Adopt(attachments, direct.Attachment, direct.Dedicated, null, null, Session, DateTimeOffset.UtcNow, resume: false);
        Assert.False(adopted.Placeholder);
        Assert.False(NativeAdoption.IsPlaceholder(adopted.Attachment));
        Assert.Null(adopted.Supersedes);

        // A proven shared backend has the shared-shaped identifier and no process, but its mode says it is not a placeholder.
        var backend = NativeAdoption.Apply(NativeAdoptionTests.Captured(provider, null, "inherited"), "backend-conversation", AgentModes.SharedBackend,
            AgentModeClassifier.MayShareBackend(provider));
        var shared = CaptureAdoption.Adopt(attachments, backend.Attachment, backend.Dedicated, null, null, "backend-conversation", DateTimeOffset.UtcNow, resume: false);
        Assert.False(shared.Placeholder);
        Assert.Equal(NativeAdoption.SharedId(provider, "backend-conversation"), shared.Attachment.Id);
        Assert.Equal(AgentModes.SharedBackend, shared.Attachment.Evidence!.Mode);
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void TheIngressGivesEveryProcessLessCaptureOfOneSessionOneIdentifierAndOneAttachmentFile(string provider)
    {
        var inherited = Environment.GetEnvironmentVariable("BELLTOWER_ATTACHMENT");
        try
        {
            Environment.SetEnvironmentVariable("BELLTOWER_ATTACHMENT", null);
            using var workspace = new TestWorkspace();
            var attachments = new AttachmentStore(workspace.Paths);
            string Capture(string session)
            {
                var wire = AttachmentCapture.Resolve(provider, workspace.Root, session, ProcessTable.Unavailable());
                return CaptureAdoption.Adopt(attachments, wire.Attachment, wire.Dedicated, null, null, session, DateTimeOffset.UtcNow, resume: false).Attachment.Id;
            }
            var first = new[] { Capture("one"), Capture("one"), Capture("one") };
            Assert.Single(first.Distinct());
            Assert.Equal(NativeAdoption.SharedId(provider, "one"), first[0]);
            Assert.Single(attachments.List());
            Assert.Equal(NativeAdoption.SharedId(provider, "two"), Capture("two"));
            Assert.Equal(2, attachments.List().Count);
            // The identifier is already the placeholder's on the wire, so an image that predates the consumer rule and this one agree.
            Assert.Equal(NativeAdoption.SharedId(provider, "one"), AttachmentCapture.Resolve(provider, workspace.Root, "one", ProcessTable.Unavailable()).Attachment.Id);
        }
        finally
        {
            Environment.SetEnvironmentVariable("BELLTOWER_ATTACHMENT", inherited);
        }
    }
}
