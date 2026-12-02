using System.Text.Json;
using BellTower.Core;
using BellTower.IO;
using BellTower.Sessions;
using BellTower.Tests.Testing;
using Xunit;

namespace BellTower.Tests.Sessions;

// Generated titles are never user titles, the way back from a native title, history recovery that survives weak
// evidence, stored changes as pins, and forks as new conversations. Fixtures only (labelled isolated data); both clients.
public sealed class IdentityRecoveryPolicyTests : IDisposable
{
    private readonly TestWorkspace workspace = new();
    private readonly IdentityStore store;
    private readonly IdentityHistoryReader reader;

    public IdentityRecoveryPolicyTests()
    {
        store = new(workspace.Paths);
        reader = new(workspace.Paths);
    }

    public void Dispose() => workspace.Dispose();

    private string Transcript(string name) => Path.Combine(workspace.Root, name + ".jsonl");

    private SessionState Bind(string provider, string id, string path)
    {
        var session = IdentityFixtures.Session(provider, id, workspace.Root);
        store.Update(session.Key, workspace.Root, identity => HistoryState.Bind(identity, path));
        return session;
    }

    private SessionIdentity Get(SessionState session) => store.Get(session.Key, workspace.Root);

    private void Tick(SessionState session, int limit = 60)
    {
        for (var ticks = 0; ticks < limit && reader.Refresh(session); ticks++)
        { }
    }

    // ---- QA-001: generated titles never become NativeTitle, win precedence or pause sync ----

    [Fact]
    public void AGeneratedClaudeTitleRecordIsNeverAUserTitleAndAnExplicitOneIs()
    {
        IdentityFixtures.Change(workspace.Root, "change-a");
        var generated = Transcript("generated");
        IdentityFixtures.Write(generated,
            "{\"type\":\"ai-title\",\"aiTitle\":\"Generated summary title\",\"sessionId\":\"claude-one\"}",
            IdentityFixtures.Claude.Write("claude-one", "w1", workspace.Root, "change-a", 1),
            IdentityFixtures.Claude.Result("claude-one", "w1", 2));
        var claude = Bind("claude", "claude-one", generated);
        Tick(claude);
        var identity = Get(claude);
        Assert.Null(identity.NativeTitle);
        Assert.True(identity.NativeSyncEnabled);
        Assert.Equal("change-a", identity.Name);

        // A real custom-title record that is not Bell Tower's own is the verified explicit native title.
        IdentityFixtures.Append(generated, IdentityFixtures.Claude.Title("claude-one", "Mine"));
        Tick(claude);
        Assert.Equal("Mine", Get(claude).Name);
    }

    [Fact]
    public void GeneratedNamesNeverWinPrecedenceOrPauseSyncInAMixedClaudeAndCodexPair()
    {
        IdentityFixtures.Change(workspace.Root, "change-a");
        var claudePath = Transcript("claude");
        IdentityFixtures.Write(claudePath,
            "{\"type\":\"ai-title\",\"aiTitle\":\"Generated\",\"sessionId\":\"claude-one\"}",
            IdentityFixtures.Claude.Write("claude-one", "w1", workspace.Root, "change-a", 1),
            IdentityFixtures.Claude.Result("claude-one", "w1", 2));
        var claude = Bind("claude", "claude-one", claudePath);
        var codex = IdentityFixtures.Session("codex", "codex-one", workspace.Root);
        store.Update(codex.Key, workspace.Root, identity => { identity.ActiveWork = "change-a"; return true; });
        // A Codex name set outside Bell Tower pauses writes (shipped) but is not promoted to a user title.
        store.Update(codex.Key, workspace.Root, identity => { NativeNamePolicy.Pause(identity, "Generated codex name"); return true; });
        Tick(claude);
        foreach (var session in new[] { claude, codex })
        {
            var identity = Get(session);
            Assert.Null(identity.NativeTitle);
            Assert.Equal("change-a", identity.Name);
        }
        Assert.False(Get(codex).NativeSyncEnabled);
        Assert.True(Get(claude).NativeSyncEnabled);
    }

    // ---- QA-003: a path back from a native user title ----

    [Fact]
    public void UseBellTowerNameReleasesAClaudeNativeTitleAndOnlyANewerDifferentTitleReplacesIt()
    {
        IdentityFixtures.Change(workspace.Root, "change-a");
        var path = Transcript("title");
        IdentityFixtures.Write(path,
            IdentityFixtures.Claude.Title("claude-one", "Native user title"),
            IdentityFixtures.Claude.Write("claude-one", "w1", workspace.Root, "change-a", 1),
            IdentityFixtures.Claude.Result("claude-one", "w1", 2));
        var claude = Bind("claude", "claude-one", path);
        Tick(claude);
        Assert.Equal("Native user title", Get(claude).Name);

        // Reset keeps native explicit user titles (spec); it must not be the only way out.
        store.SetColor(claude.Key, workspace.Root, null, reset: true);
        Assert.Equal("Native user title", Get(claude).Name);

        NativeNameControl.UseBellTowerName(workspace.Paths, claude);
        var released = Get(claude);
        Assert.Null(released.NativeTitle);
        Assert.Equal("Native user title", released.NativeTitleReleased);
        Assert.Equal("change-a", released.Name);

        // The same title is not applied again, not by a later pass and not after the transcript restarts.
        IdentityFixtures.Append(path, IdentityFixtures.Claude.Chatter("claude-one", 5, 10));
        Tick(claude);
        Assert.Equal("change-a", Get(claude).Name);
        var rotated = Transcript("rotated");
        File.Copy(path, rotated);
        store.Update(claude.Key, workspace.Root, identity => HistoryState.Bind(identity, rotated));
        Tick(claude);
        Assert.Equal("change-a", Get(claude).Name);

        // A newer explicit title takes effect again.
        IdentityFixtures.Append(rotated, IdentityFixtures.Claude.Title("claude-one", "A newer title"));
        Tick(claude);
        Assert.Equal("A newer title", Get(claude).Name);
        Assert.Null(Get(claude).NativeTitleReleased);
    }

    // Shaped like a real transcript after /clear: the cleared title and agent name at the head, the title repeated around the
    // user message and later work, then work on another change. Another identity reading the same records without the mark
    // keeps treating the title as a user title.
    [Fact]
    public void AClearedClaudeTranscriptFollowsLaterWorkAndOnlyTheMarkedIdentityIgnoresTheCarriedTitle()
    {
        IdentityFixtures.Change(workspace.Root, "change-b");
        string Cleared(string session, string name)
        {
            var path = Transcript(name);
            IdentityFixtures.Write(path,
                IdentityFixtures.Claude.Title(session, "change-a"),
                "{\"type\":\"agent-name\",\"agentName\":\"change-a\",\"sessionId\":\"" + session + "\"}",
                IdentityFixtures.Claude.Title(session, "change-a"),
                "{\"type\":\"user\",\"message\":{\"role\":\"user\",\"content\":\"next task\"},\"sessionId\":\"" + session + "\"}",
                IdentityFixtures.Claude.Chatter(session, 3, 150_000),
                IdentityFixtures.Claude.Title(session, "change-a"),
                IdentityFixtures.Claude.Chatter(session, 4, 150_000),
                IdentityFixtures.Claude.Write(session, "w1", workspace.Root, "change-b", 5),
                IdentityFixtures.Claude.Result(session, "w1", 6),
                IdentityFixtures.Claude.Title(session, "change-a"));
            return path;
        }
        var cleared = Bind("claude", "claude-one", Cleared("claude-one", "cleared"));
        store.Update(cleared.Key, workspace.Root, identity => NativeNamePolicy.MarkClearedStart(identity));
        var ordinary = Bind("claude", "claude-two", Cleared("claude-two", "ordinary"));
        Tick(cleared);
        Tick(ordinary);

        var identity = Get(cleared);
        Assert.Null(identity.NativeTitle);
        Assert.True(identity.NativeSyncEnabled);
        Assert.Equal("change-b", identity.Name);
        Assert.Equal(NativeNamePolicy.StartClosed, identity.ClearedStart);
        Assert.Equal("change-a", Get(ordinary).NativeTitle);
    }

    [Fact]
    public void UseBellTowerNameWorksForBothClientsInAMixedPair()
    {
        var path = Transcript("mixed");
        IdentityFixtures.Write(path, IdentityFixtures.Claude.Title("claude-one", "Claude native"));
        var claude = Bind("claude", "claude-one", path);
        var codex = IdentityFixtures.Session("codex", "codex-one", workspace.Root);
        store.Update(codex.Key, workspace.Root, identity => { NativeNamePolicy.Pause(identity, "Codex native"); return true; });
        Tick(claude);
        var catalogClaude = Get(claude);
        Assert.Equal("Claude native", catalogClaude.Name);
        Assert.False(Get(codex).NativeSyncEnabled);

        // Neither control needs a live registered session store here: both resolve the same shared policy.
        NativeNameControl.UseBellTowerName(workspace.Paths, claude);
        NativeNameControl.UseBellTowerName(workspace.Paths, codex);
        Assert.Equal(Get(claude).DefaultName, Get(claude).Name);
        Assert.True(Get(codex).NativeSyncEnabled);
        Assert.True(Get(codex).NativeSyncTakeOwnership);
        Assert.Null(Get(claude).NativeTitle);
    }

    // ---- recovery survives weak evidence ----

    [Fact]
    public void AWeakNewestSkillWithACustomTitleDoesNotEndTheWalkBeforeOlderStrongWorkBeyondOneChunk()
    {
        IdentityFixtures.Change(workspace.Root, "change-a");
        IdentityFixtures.Change(workspace.Root, "change-b");
        var path = Transcript("weak");
        var lines = new List<string> { IdentityFixtures.Claude.Write("claude-one", "w1", workspace.Root, "change-a", 1), IdentityFixtures.Claude.Result("claude-one", "w1", 2) };
        lines.AddRange(Enumerable.Range(0, 12).Select(i => IdentityFixtures.Claude.Chatter("claude-one", 10 + i, 60_000)));
        lines.Add(IdentityFixtures.Claude.Title("claude-one", "My title"));
        lines.Add(IdentityFixtures.Claude.Use("claude-one", "e1", "Skill", new { skill = "explain-change", args = "change-b" }, workspace.Root, 60));
        lines.Add(IdentityFixtures.Claude.Result("claude-one", "e1", 61));
        IdentityFixtures.Write(path, lines.ToArray());
        var claude = Bind("claude", "claude-one", path);
        Assert.True(reader.Refresh(claude));
        Assert.Equal("change-b", Get(claude).ActiveWork);
        Assert.True(Get(claude).WorkWeak);
        Tick(claude);
        var identity = Get(claude);
        Assert.Equal("change-a", identity.ActiveWork);
        Assert.False(identity.WorkWeak);
        Assert.Equal("My title", identity.NativeTitle);
        Assert.Equal(0, identity.HistoryOffset);
    }

    private static string[] Edit(string provider, string session, string id, string root, string change, int at) => provider == "claude"
        ? [IdentityFixtures.Claude.Write(session, id, root, change, at), IdentityFixtures.Claude.Result(session, id, at + 1)]
        : [IdentityFixtures.Codex.Patch(id, root, change, at), IdentityFixtures.Codex.PatchResult(id, at + 1)];

    private static string Chatter(string provider, string session, int at, int bytes) =>
        provider == "claude" ? IdentityFixtures.Claude.Chatter(session, at, bytes) : IdentityFixtures.Codex.Chatter(at, bytes);

    private static DateTimeOffset FixtureTime(int seconds) => DateTimeOffset.Parse(IdentityFixtures.Timestamp(seconds), System.Globalization.CultureInfo.InvariantCulture);

    // A monitoring reset leaves only the transcript binding; recovery then rebuilds the change from history. The newest
    // strong work wins even when the older one lies in an earlier chunk that the walk never needs to read.
    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void RecoveryAfterAMonitoringResetPicksTheNewestStrongEvidence(string provider)
    {
        IdentityFixtures.Change(workspace.Root, "change-a");
        IdentityFixtures.Change(workspace.Root, "change-b");
        var id = provider + "-one";
        var path = Transcript(provider + "-reset");
        var lines = new List<string>(Edit(provider, id, "w1", workspace.Root, "change-a", 1));
        lines.AddRange(Enumerable.Range(0, 6).Select(i => Chatter(provider, id, 10 + i, 60_000)));
        lines.AddRange(Edit(provider, id, "w2", workspace.Root, "change-b", 60));
        IdentityFixtures.Write(path, lines.ToArray());
        var session = Bind(provider, id, path);
        Tick(session);
        Assert.Equal("change-b", Get(session).ActiveWork);
        Assert.Equal("change-b", Get(session).Subject);
    }

    // A branch switch only refreshes the observed branch. The association stays until newer strong evidence selects another change.
    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void ABranchSwitchKeepsTheChangeUntilNewerEvidenceSelectsAnother(string provider)
    {
        IdentityFixtures.Change(workspace.Root, "change-a");
        IdentityFixtures.Change(workspace.Root, "change-b");
        var id = provider + "-one";
        var path = Transcript(provider + "-switch");
        IdentityFixtures.Write(path, Edit(provider, id, "w1", workspace.Root, "change-a", 1));
        var session = Bind(provider, id, path);
        Tick(session);
        store.Update(session.Key, workspace.Root, identity => { identity.ObservedBranch = "other-branch"; return true; });
        Tick(session);
        Assert.Equal("change-a", Get(session).Subject);

        IdentityFixtures.Append(path, Edit(provider, id, "w2", workspace.Root, "change-b", 90));
        Tick(session);
        Assert.Equal("change-b", Get(session).Subject);
    }

    // A fork is a new conversation: its own identity and palette, resolved by the ordinary rules from its own transcript,
    // whose copied records carry the parent's work. Nothing is inherited and no parent is recorded.
    [Theory]
    [InlineData("claude", "claude-sdk-0.3.309-fork.jsonl", "FORK-SESSION", "PARENT-SESSION")]
    [InlineData("codex", "codex-rollout-0.164.0-fork-boundary.jsonl", "codex-fork-thread", "codex-parent-thread")]
    public void AForkIsANewSessionWithItsOwnPaletteThatResolvesTheChangeOfItsCopiedHistory(string provider, string fixture, string forkId, string parentId)
    {
        IdentityFixtures.Change(workspace.Root, "change-a");
        var parent = IdentityFixtures.Session(provider, parentId, workspace.Root);
        store.Update(parent.Key, workspace.Root, identity => { identity.ManualName = "Parent name"; return true; });
        var path = Transcript(provider + "-fork");
        File.WriteAllText(path, IdentityFixtures.Load(fixture, workspace.Root));
        var fork = Bind(provider, forkId, path);
        Tick(fork);

        var identity = Get(fork);
        Assert.Equal("change-a", identity.ActiveWork);
        Assert.Null(identity.ManualName);
        Assert.NotEqual(Get(parent).Palette, identity.Palette);
        if (provider == "claude")
        { Assert.Equal("Parent title (fork)", identity.NativeTitle); }
        Assert.DoesNotContain("forkParent", Json.Encode(identity), StringComparison.OrdinalIgnoreCase);
        Assert.Null(Get(parent).ActiveWork);
    }

    private string IdentityPath(string key) => Path.Combine(workspace.Paths.Identities, ContentHash.Compute(key) + ".json");

    // An identity file of an earlier build: a change without origin, fields that no longer exist, a retained checkout and one unknown field.
    private void WriteEarlierIdentity(string key)
    {
        var node = new Dictionary<string, object?>
        {
            ["key"] = key,
            ["defaultName"] = "repo",
            ["change"] = "old-change",
            ["changeSource"] = "legacy-selection",
            ["changeSourceValue"] = "old-change",
            ["selectionEvent"] = "old-event",
            ["role"] = "PM",
            ["forkParent"] = "parent",
            ["forkInheritedFrom"] = "parent",
            ["forkBoundaryOffset"] = 12,
            ["workFloorAt"] = "2026-10-01T10:00:00Z",
            ["workBranch"] = "feature",
            ["checkoutWork"] = "old-change",
            ["checkoutSource"] = "retained",
            ["palette"] = new { background = "#101c27", accent = "#4b91bb", foreground = "#ffffff" },
            ["selectionEvidence"] = Array.Empty<object>(),
            ["futureField"] = new { keep = "me" }
        };
        Directory.CreateDirectory(workspace.Paths.Identities);
        AtomicFile.Write(IdentityPath(key), JsonSerializer.Serialize(node));
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void StoredFieldsOfEarlierBuildsAreIgnoredAndDroppedOnTheNextSaveAndWorkEvidenceThenSetsTheChange(string provider)
    {
        IdentityFixtures.Change(workspace.Root, "new-work");
        var key = provider + ":earlier";
        WriteEarlierIdentity(key);

        var identity = store.Get(key, workspace.Root);
        Assert.Null(identity.Change);
        Assert.Null(identity.PinnedChange);
        Assert.Equal("repo", identity.Subject);
        Assert.Equal(CheckoutPolicy.Launch, identity.CheckoutSource);

        store.Update(key, workspace.Root, value => WorkPolicy.Apply(value, new("new-work", workspace.Root, "Write", false, FixtureTime(5))));
        Assert.Equal("new-work", store.Get(key, workspace.Root).Subject);
        var text = File.ReadAllText(IdentityPath(key));
        foreach (var removed in new[] { "old-change", "legacy-selection", "selectionEvent", "role", "forkParent", "forkInheritedFrom", "forkBoundaryOffset", "workFloorAt", "workBranch", "checkoutWork", "retained" })
        { Assert.DoesNotContain(removed, text, StringComparison.OrdinalIgnoreCase); }
        Assert.Contains("futureField", text);
    }

    // A user pin and a launch value are the only stored changes; both win over work evidence.
    [Theory]
    [InlineData("claude", ChangeOrigin.User)]
    [InlineData("claude", ChangeOrigin.Launch)]
    [InlineData("codex", ChangeOrigin.User)]
    [InlineData("codex", ChangeOrigin.Launch)]
    public void AUserPinAndALaunchChangeWinOverWorkEvidence(string provider, string origin)
    {
        var session = IdentityFixtures.Session(provider, "pinned", workspace.Root);
        store.Update(session.Key, workspace.Root, identity =>
        {
            ChangeOrigin.Pin(identity, "pinned-change", origin);
            return WorkPolicy.Apply(identity, new("work-change", workspace.Root, "Write", false, FixtureTime(5)));
        });
        var identity = Get(session);
        Assert.Equal("work-change", identity.ActiveWork);
        Assert.Equal("pinned-change", identity.Subject);
        Assert.Equal(origin, ChangeOrigin.Of(identity));
    }
}
