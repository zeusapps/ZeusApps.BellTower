using BellTower.Core;
using BellTower.IO;
using BellTower.Providers;
using BellTower.Sessions;
using BellTower.Tests.Testing;
using Xunit;

namespace BellTower.Tests.Sessions;

// Change-driven Codex native-name synchronization (the shipped write path), its ownership safeguards, and the rule that
// Claude has no native write in this release: the switches refuse it and no Claude session is ever visited.
// Fake provider clients only: no socket or real session is used.
public sealed class NativeNameTests : IDisposable
{
    private sealed class Clock
    {
        public DateTimeOffset Now { get; set; } = new(2026, 10, 24, 12, 0, 0, TimeSpan.Zero);
        public void Advance(TimeSpan span) => Now += span;
    }

    private sealed class FakeCodex : ICodexNameClient
    {
        public Dictionary<string, string?> Names { get; } = [];
        public int Reads { get; private set; }
        public int Writes { get; private set; }
        public bool Fail { get; set; }
        public Action<string, string>? AfterWrite { get; set; }
        public Task ConnectAsync(string endpoint, string token, CancellationToken cancellation) =>
            Fail ? throw new IOException("test failure") : Task.CompletedTask;
        public Task<string?> ReadNameAsync(string thread, CancellationToken cancellation)
        {
            Reads++;
            return Task.FromResult(Names.GetValueOrDefault(thread));
        }
        public Task SetNameAsync(string thread, string name, CancellationToken cancellation)
        {
            Writes++;
            Names[thread] = name;
            AfterWrite?.Invoke(thread, name);
            return Task.CompletedTask;
        }
        public void Dispose() { }
    }

    private readonly TestWorkspace workspace = new();
    private readonly Clock clock = new();
    private readonly FakeCodex codexClient = new();

    public void Dispose() => workspace.Dispose();

    private IdentityStore Identities => new(workspace.Paths);

    private SessionState ClaudeSession(string id = "one", string name = "First")
    {
        var session = IdentityFixtures.Session("claude", id, workspace.Root);
        Identities.Update(session.Key, workspace.Root, value => { value.ManualName = name; return true; });
        return session;
    }

    private SessionState CodexSession(string id = "one", string name = "First")
    {
        var process = ProcessProbe.Identify(Environment.ProcessId)!;
        var attachment = "attachment-codex-" + id;
        var runtimes = new CodexRuntimeStore(workspace.Paths);
        Directory.CreateDirectory(Path.GetDirectoryName(runtimes.TokenPath(attachment))!);
        AtomicFile.Write(runtimes.RecordPath(attachment), Json.Encode(new CodexRuntime(attachment, "ws://127.0.0.1:12345", process, process)));
        File.WriteAllText(runtimes.TokenPath(attachment), "test-token");
        new AttachmentStore(workspace.Paths).Save(new(attachment, "codex", process, new("unknown", process), workspace.Root, DateTimeOffset.UtcNow));
        var session = IdentityFixtures.Session("codex", id, workspace.Root);
        session.AttachmentId = attachment;
        Identities.Update(session.Key, workspace.Root, value => { value.ManualName = name; return true; });
        return session;
    }

    private (CodexNameService Service, NativeNameSchedule Schedule) Codex()
    {
        var schedule = new NativeNameSchedule(CodexNameService.VerifyEvery, () => clock.Now);
        return (new CodexNameService(workspace.Paths, async (_, cancellation) => { await codexClient.ConnectAsync("", "", cancellation); return codexClient; }, schedule), schedule);
    }

    [Fact]
    public void CodexUsesTheChangeDrivenScheduleAndBackoff()
    {
        var session = CodexSession();
        var (service, _) = Codex();
        for (var tick = 0; tick < 25; tick++)
        { service.Sync(session, (new GitContext(), new GitContext())); }
        Assert.Equal(1, codexClient.Reads);
        Assert.Equal(1, codexClient.Writes);
        clock.Advance(CodexNameService.VerifyEvery + TimeSpan.FromSeconds(1));
        service.Sync(session, (new GitContext(), new GitContext()));
        service.Sync(session, (new GitContext(), new GitContext()));
        Assert.Equal(2, codexClient.Reads);
        Assert.Equal(1, codexClient.Writes);
        Identities.Update(session.Key, workspace.Root, value => { value.ManualName = "Second"; return true; });
        service.Sync(session, (new GitContext(), new GitContext()));
        Assert.Equal(2, codexClient.Writes);
    }

    [Fact]
    public void CodexFailuresBackOffAndRecoverWithoutLosingTheName()
    {
        var codex = CodexSession();
        var (service, _) = Codex();
        codexClient.Fail = true;
        for (var tick = 0; tick < 10; tick++)
        { service.Sync(codex, (new GitContext(), new GitContext())); }
        Assert.StartsWith("unavailable", Identities.Get(codex.Key, workspace.Root).NativeSyncStatus);
        clock.Advance(TimeSpan.FromSeconds(7));
        codexClient.Fail = false;
        service.Sync(codex, (new GitContext(), new GitContext()));
        Assert.Equal("synchronized", Identities.Get(codex.Key, workspace.Root).NativeSyncStatus);
        Assert.Equal("First", codexClient.Names[codex.SessionId]);
    }

    [Fact]
    public void CodexRecordsTheIntendedNameBeforeTheWriteAndConfirmsAfterIt()
    {
        var session = CodexSession();
        string? pendingDuringWrite = null;
        codexClient.AfterWrite = (_, _) => pendingDuringWrite = Identities.Get(session.Key, workspace.Root).NativePendingName;
        var (service, _) = Codex();
        service.Sync(session, (new GitContext(), new GitContext()));
        Assert.Equal("First", pendingDuringWrite);
        var identity = Identities.Get(session.Key, workspace.Root);
        Assert.Equal("First", identity.NativeLastName);
        Assert.Null(identity.NativePendingName);
        Assert.True(identity.NativeSyncEnabled);
    }

    [Fact]
    public void ACodexWriteThatLandedBeforeAFailureIsRecognizedAsOurOwnOnTheNextAttempt()
    {
        var codex = CodexSession();
        codexClient.AfterWrite = (_, _) => throw new IOException("died after the write");
        var (service, _) = Codex();
        service.Sync(codex, (new GitContext(), new GitContext()));
        Assert.Equal("First", Identities.Get(codex.Key, workspace.Root).NativePendingName);
        codexClient.AfterWrite = null;
        clock.Advance(TimeSpan.FromSeconds(3));
        service.Sync(codex, (new GitContext(), new GitContext()));
        var identity = Identities.Get(codex.Key, workspace.Root);
        Assert.True(identity.NativeSyncEnabled, "our own landed name is not a user rename");
        Assert.Equal("synchronized", identity.NativeSyncStatus);
        Assert.Equal("First", identity.NativeLastName);
        Assert.Null(identity.NativePendingName);
        Assert.Equal(1, codexClient.Writes);
    }

    [Fact]
    public void ACodexNameSetOutsideBellTowerPausesWritesAndIsNeverOverwrittenNorPromotedToAUserTitle()
    {
        var codex = CodexSession();
        var (service, _) = Codex();
        service.Sync(codex, (new GitContext(), new GitContext()));
        codexClient.Names[codex.SessionId] = "Generated or typed outside";
        clock.Advance(TimeSpan.FromMinutes(1));
        service.Sync(codex, (new GitContext(), new GitContext()));
        var identity = Identities.Get(codex.Key, workspace.Root);
        Assert.False(identity.NativeSyncEnabled);
        Assert.StartsWith("paused", identity.NativeSyncStatus);
        // Shipped pause-only policy: whether the provider name was typed by the user is unverified, so it never
        // becomes NativeTitle or wins precedence.
        Assert.Null(identity.NativeTitle);
        Assert.Equal("First", identity.Name);
        Assert.Equal(1, codexClient.Writes);
        Assert.Equal("Generated or typed outside", codexClient.Names[codex.SessionId]);
    }

    [Fact]
    public void UseBellTowerNameTakesOwnershipOfACodexNameAndWritesTheBellTowerNameOnce()
    {
        var codex = CodexSession();
        var (service, _) = Codex();
        codexClient.Names[codex.SessionId] = "Typed outside";
        service.Sync(codex, (new GitContext(), new GitContext()));
        Assert.False(Identities.Get(codex.Key, workspace.Root).NativeSyncEnabled);
        NativeNameControl.UseBellTowerName(workspace.Paths, codex);
        service.Sync(codex, (new GitContext(), new GitContext()));
        var identity = Identities.Get(codex.Key, workspace.Root);
        Assert.True(identity.NativeSyncEnabled);
        Assert.Equal("synchronized", identity.NativeSyncStatus);
        Assert.Equal("First", codexClient.Names[codex.SessionId]);
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void PauseAndResumeActOnBothClientsForThatSessionOnly(string provider)
    {
        var session = provider == "claude" ? ClaudeSession() : CodexSession();
        var other = provider == "claude" ? CodexSession("two") : ClaudeSession("two");
        NativeNameControl.SetEnabled(workspace.Paths, session, false);
        var paused = Identities.Get(session.Key, workspace.Root);
        Assert.False(paused.NativeSyncEnabled);
        Assert.Equal("disabled", NativeNamePolicy.StatusFor(provider, paused));
        NativeNameControl.SetEnabled(workspace.Paths, session, true);
        var resumed = Identities.Get(session.Key, workspace.Root);
        Assert.True(resumed.NativeSyncEnabled);
        Assert.True(resumed.NativeSyncTakeOwnership);
        Assert.Equal("pending", NativeNamePolicy.StatusFor(provider, resumed));
        Assert.True(Identities.Get(other.Key, workspace.Root).NativeSyncEnabled);
    }

    [Theory]
    [InlineData("manual", true)]
    [InlineData("pinned-change", true)]
    [InlineData("fallback", false)]
    [InlineData("native-user", false)]
    [InlineData("disabled", false)]
    public void TheDesiredNativeNameIsNullForFallbackNativeUserOrDisabledSessions(string case_, bool written)
    {
        var identity = new SessionIdentity { Key = "claude:one", DefaultName = "Repo", Palette = Palette.Create() };
        switch (case_)
        {
            case "manual":
                identity.ManualName = "Mine";
                break;
            case "pinned-change":
                ChangeOrigin.Pin(identity, "change-a");
                break;
            case "native-user":
                identity.NativeTitle = "Typed";
                break;
            case "disabled":
                identity.ManualName = "Mine";
                identity.NativeSyncEnabled = false;
                break;
        }
        var name = SessionPresentation.NativeName(identity, new GitContext("main", "wt"), new GitContext("main", null));
        Assert.Equal(written, name is not null);
        if (written)
        { Assert.Equal(identity.Name + " | worktree: wt", name); }
    }

    [Fact]
    public void ANameSwitchedAwayFromBeforeItWasReadBackStaysOursWhileADifferentNamePauses()
    {
        var identity = new SessionIdentity { Key = "claude:one", Palette = Palette.Create() };
        NativeNamePolicy.RecordIntent(identity, "A");
        NativeNamePolicy.RecordIntent(identity, "B");
        Assert.False(NativeNamePolicy.Conflict(identity, "A"));
        Assert.False(NativeNamePolicy.Conflict(identity, "B"));
        Assert.True(NativeNamePolicy.Conflict(identity, "User"));
        foreach (var name in new[] { "C", "D", "E" })
        { NativeNamePolicy.RecordIntent(identity, name); }
        Assert.Equal(NativeNamePolicy.RecentLimit, identity.NativeRecentNames.Count);
        Assert.True(NativeNamePolicy.Conflict(identity, "A"));
    }

    private void StartCleared(SessionState session) =>
        Identities.Update(session.Key, workspace.Root, value => NativeNamePolicy.MarkClearedStart(value));

    private SessionState ClearedSession(string provider, string name, string? carried)
    {
        var session = provider == "claude" ? ClaudeSession("cleared", name) : CodexSession("cleared", name);
        StartCleared(session);
        if (provider == "claude" && carried is not null)
        {
            var path = Path.Combine(workspace.Root, "cleared.jsonl");
            IdentityFixtures.Write(path, IdentityFixtures.Claude.Title(session.SessionId, carried));
            Identities.Update(session.Key, workspace.Root, value => HistoryState.Bind(value, path));
        }
        else if (carried is not null)
        { codexClient.Names[session.SessionId] = carried; }
        return session;
    }

    // Both clients: the provider-carried name of a cleared conversation is neither a user title nor a pause, repeats are ignored,
    // and only a different name set later is a user rename.
    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void ACarriedOverNameIsInheritedRepeatsAreIgnoredAndALaterDifferentNamePauses(string provider)
    {
        var session = ClearedSession(provider, "Change B", "Change A");
        var (service, _) = Codex();
        var reader = new IdentityHistoryReader(workspace.Paths);
        void Observe(string? name)
        {
            if (provider == "claude")
            {
                var path = Identities.Get(session.Key, workspace.Root).TranscriptPath!;
                if (name is not null)
                { IdentityFixtures.Append(path, IdentityFixtures.Claude.Title(session.SessionId, name)); }
                for (var tick = 0; tick < 5 && reader.Refresh(session); tick++)
                { }
            }
            else
            {
                if (name is not null)
                { codexClient.Names[session.SessionId] = name; }
                clock.Advance(CodexNameService.VerifyEvery + TimeSpan.FromSeconds(1));
                service.Sync(session, (new GitContext(), new GitContext()));
            }
        }

        Observe(null);
        var identity = Identities.Get(session.Key, workspace.Root);
        Assert.Null(identity.NativeTitle);
        Assert.Equal("Change A", identity.NativeTitleReleased);
        Assert.True(identity.NativeSyncEnabled);
        Assert.Equal("Change B", identity.Name);

        Observe("Change A");
        Assert.True(Identities.Get(session.Key, workspace.Root).NativeSyncEnabled);
        Assert.Null(Identities.Get(session.Key, workspace.Root).NativeTitle);

        Observe("My own name");
        identity = Identities.Get(session.Key, workspace.Root);
        Assert.False(identity.NativeSyncEnabled);
        Assert.StartsWith("paused", identity.NativeSyncStatus);
    }

    // Both clients: a cleared conversation with only a fallback name replaces the carried-over name once and writes no later fallback.
    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void AClearedConversationWithAFallbackNameWritesItOnceInPlaceOfTheCarriedOverName(string provider)
    {
        var session = ClearedSession(provider, "Change A", "Old name");
        Identities.Update(session.Key, workspace.Root, value => { value.ManualName = null; return true; });
        var claude = new ClaudeNameService(workspace.Paths);
        var (codex, _) = Codex();
        string? Write(GitContext working)
        {
            if (provider == "claude")
            { return claude.Prepare(session, working, new GitContext()); }
            clock.Advance(CodexNameService.VerifyEvery + TimeSpan.FromSeconds(1));
            codex.Sync(session, (working, new GitContext()));
            return codexClient.Names[session.SessionId];
        }

        if (provider == "claude")
        { new IdentityHistoryReader(workspace.Paths).Refresh(session); }
        var first = Write(new GitContext());
        Assert.Equal(Identities.Get(session.Key, workspace.Root).DefaultName, first);
        Assert.Equal(first, Write(new GitContext()));
        var second = Write(new GitContext("feature", null));
        if (provider == "claude")
        { Assert.Null(second); }
        else
        {
            Assert.Equal(first, second);
            Assert.Equal(1, codexClient.Writes);
        }
    }

    [Fact]
    public void ACodexSessionWithAFallbackNameIssuesNoWriteWhileAChangeNamedOneStillDoes()
    {
        var fallback = CodexSession("fallback");
        Identities.Update(fallback.Key, workspace.Root, value => { value.ManualName = null; return true; });
        var named = CodexSession("named");
        var (service, _) = Codex();
        service.Sync(fallback, (new GitContext(), new GitContext()));
        Assert.Equal(0, codexClient.Writes);
        service.Sync(named, (new GitContext(), new GitContext()));
        Assert.Equal(1, codexClient.Writes);
        Assert.Equal("First", codexClient.Names[named.SessionId]);
    }

    [Fact]
    public async Task ThePumpSynchronizesCodexAndNeverVisitsAClaudeSession()
    {
        var claude = ClaudeSession("c1");
        var codex = CodexSession("x1");
        var (codexService, codexSchedule) = Codex();
        using var pump = new NativeNamePump(workspace.Paths, new CheckoutCache(_ => new GitContext()), codexService, codexSchedule);
        for (var tick = 0; tick < 10; tick++)
        { await pump.RunAsync([claude, codex]); }
        Assert.Equal(1, codexClient.Reads);
        Assert.Equal(1, codexClient.Writes);
        Assert.Equal("First", codexClient.Names[codex.SessionId]);
        var claudeIdentity = Identities.Get(claude.Key, workspace.Root);
        Assert.Equal("unavailable", claudeIdentity.NativeSyncStatus);
        Assert.Null(claudeIdentity.NativeLastName);
        Assert.Null(claudeIdentity.NativePendingName);
        Assert.Equal("First", claudeIdentity.Name);
    }

    [Fact]
    public void OursRecognizesBothTheLastWrittenAndThePendingName()
    {
        var identity = new SessionIdentity { Key = "codex:one", Palette = Palette.Create(), NativeLastName = "Old", NativePendingName = "New" };
        Assert.True(NativeNamePolicy.Ours(identity, "Old"));
        Assert.True(NativeNamePolicy.Ours(identity, "New"));
        Assert.False(NativeNamePolicy.Ours(identity, "User"));
        Assert.False(NativeNamePolicy.Ours(identity, null));
        Assert.False(NativeNamePolicy.Conflict(identity, "New"));
        Assert.True(NativeNamePolicy.Conflict(identity, "User"));
    }

    [Fact]
    public void ScheduleBackoffFollowsTheSharedTable()
    {
        var clock = new Clock();
        var schedule = new NativeNameSchedule(TimeSpan.FromMinutes(5), () => clock.Now);
        Assert.True(schedule.Due("k", "a"));
        foreach (var seconds in NativeNameSchedule.BackoffSeconds.Concat([60]))
        {
            schedule.Failed("k", "a");
            Assert.False(schedule.Due("k", "a"));
            clock.Advance(TimeSpan.FromSeconds(seconds - 1));
            Assert.False(schedule.Due("k", "a"));
            clock.Advance(TimeSpan.FromSeconds(1));
            Assert.True(schedule.Due("k", "a"));
        }
        Assert.True(schedule.Due("k", "changed"));
        schedule.Succeeded("k", "a");
        Assert.Equal(0, schedule.Failures("k"));
        Assert.False(schedule.Due("k", "a"));
        Assert.True(schedule.Due("k", "a", force: true));
    }
}
