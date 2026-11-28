using System.Text.Json;
using BellTower.Core;
using BellTower.IO;
using BellTower.Providers;
using BellTower.Tests.FieldAcceptance;
using BellTower.Tests.Testing;
using Xunit;

namespace BellTower.Tests.Providers;

// fix-null-process-hook-identity: a hook capture with no agent process is a stable per-session placeholder for both providers, and a later
// verified direct capture upgrades the session while it keeps its state. Every scenario runs for Claude Code and Codex through both
// ingestion paths (the tray's capture consumer over spooled envelopes, and `bell-tower event`). The Bell Tower launch values travel in
// the process environment on the second path, so these tests run alone.
[Collection(ProcessEnvironmentCollection.Name)]
public sealed class PlaceholderAdoptionTests
{
    public static TheoryData<string, bool> Matrix => new()
    {
        { "claude", false }, { "claude", true }, { "codex", false }, { "codex", true }
    };

    // A Bell Tower launch with no process is a placeholder only where the shared policy fails it closed (Codex). Claude Code keeps it direct.
    public static TheoryData<string, bool> CodexMatrix => new()
    {
        { "codex", false }, { "codex", true }
    };

    private const string LaunchId = "att-launch";

    private static ProcessIdentity Self => ProcessProbe.Identify(Environment.ProcessId)!;

    private sealed class Rig(string provider, bool viaIngestor, string session = "conversation", TestWorkspace? shared = null) : IDisposable
    {
        public TestWorkspace Workspace { get; } = shared ?? new();
        public string Provider => provider;
        public string Session => session;
        public string Key => provider + ":" + session;
        public DataPaths Paths => Workspace.Paths;
        private readonly List<DisposableSleeper> agents = [];

        public ProcessIdentity Agent()
        {
            var sleeper = DisposableSleeper.Start();
            agents.Add(sleeper);
            return ProcessProbe.Identify(sleeper.Id)!;
        }

        public string Payload(string hook, string extra = "") => "{\"session_id\":" + JsonSerializer.Serialize(session) + ",\"cwd\":" +
            JsonSerializer.Serialize(Workspace.Root) + ",\"hook_event_name\":\"" + hook + "\"" + extra + "}";

        // The capture's directory is the hook's working directory, as the capture protocol requires.
        public Attachment Captured(ProcessIdentity? agent, string id, string ownership, ProcessIdentity? shell = null, string? shellSource = null) =>
            NativeAdoptionTests.Captured(provider, agent, id, ownership, shell, shellSource) with { Directory = Workspace.Root };

        public NativeAdoption.Outcome Missing(string id = "unused", string ownership = "observed") =>
            NativeAdoption.Apply(Captured(null, id, ownership), session, AgentModes.Unknown, AgentModeClassifier.MayShareBackend(provider));

        public NativeAdoption.Outcome Found(ProcessIdentity agent) => NativeAdoption.Apply(
            Captured(agent, NativeAdoption.OwnId(provider, agent), "observed"), session,
            provider == "claude" ? AgentModes.InteractiveClient : AgentModes.EmbeddedRuntime, AgentModeClassifier.MayShareBackend(provider));

        // The launch's own agent, in the shell the launch record names, as AttachmentCapture.Resolve reports it.
        public NativeAdoption.Outcome Launched(ProcessIdentity agent, string id = LaunchId, string? name = null, string? change = null)
        {
            var outcome = NativeAdoption.Apply(Captured(agent, id, "managed", Self, "launch-env"), session, AgentModes.Unknown,
                AgentModeClassifier.MayShareBackend(provider), Self, [Self]);
            return outcome.Attachment.Evidence?.Candidate is { } candidate
                ? outcome with { Attachment = outcome.Attachment with { Evidence = outcome.Attachment.Evidence with { Candidate = candidate with { Name = name, Change = change } } } }
                : outcome;
        }

        public void Hook(string hook, NativeAdoption.Outcome outcome, string extra = "", string? name = null, string? change = null)
        {
            var json = Payload(hook, extra);
            if (!viaIngestor)
            {
                NativeAdoptionTests.Capture(Workspace, provider, json, outcome, name, change);
                return;
            }
            var (oldName, oldChange) = (Environment.GetEnvironmentVariable("BELLTOWER_NAME"), Environment.GetEnvironmentVariable("BELLTOWER_CHANGE"));
            try
            {
                Environment.SetEnvironmentVariable("BELLTOWER_NAME", name);
                Environment.SetEnvironmentVariable("BELLTOWER_CHANGE", change);
                new HookIngestor(Paths, (_, _, _) => outcome).Ingest(provider, new StringReader(json));
            }
            finally
            {
                Environment.SetEnvironmentVariable("BELLTOWER_NAME", oldName);
                Environment.SetEnvironmentVariable("BELLTOWER_CHANGE", oldChange);
            }
        }

        public void Permission(NativeAdoption.Outcome outcome, string command, string? name = null, string? change = null) =>
            Hook("PermissionRequest", outcome, ",\"tool_name\":\"Bash\",\"tool_input\":{\"command\":" + JsonSerializer.Serialize(command) + "}", name, change);

        public SessionState State() => new StateStore(Paths).Drain().Sessions[Key];
        // Reads drain first, so spooled captures have been applied as the tray would.
        public SessionIdentity Identity() => Drained(() => new IdentityStore(Paths).Get(Key, Workspace.Root));
        public Attachment Attachment(string id) => Drained(() => new AttachmentStore(Paths).Get(id)!);
        private T Drained<T>(Func<T> read)
        {
            new StateStore(Paths).Drain();
            return read();
        }
        public int AttachmentFiles() => Directory.GetFiles(Paths.Attachments, "*.json").Length;
        public string PlaceholderId => NativeAdoption.SharedId(provider, session);

        public void Dispose()
        {
            foreach (var agent in agents)
            {
                agent.Dispose();
            }
            if (shared is null)
            {
                Workspace.Dispose();
            }
        }
    }

    private static readonly string[] Commands = ["one", "two", "three", "four"];

    // 0.1.11-shaped and current captures: a random per-hook identifier (plain Claude), an inherited launch identifier with no process (Bell
    // Tower Claude and Codex) and the fail-closed shared form (Codex unknown mode).
    public static TheoryData<string, bool, bool> ProcessLess => new()
    {
        { "claude", false, false }, { "claude", true, false },
        { "codex", false, false }, { "codex", true, false }, { "codex", false, true }, { "codex", true, true }
    };

    [Theory]
    [MemberData(nameof(ProcessLess))]
    public void EveryHookOfAConversationThatNeverFindsItsProcessSharesOnePlaceholderAndOneAttachmentFile(string provider, bool viaIngestor, bool launchIdentifier)
    {
        using var rig = new Rig(provider, viaIngestor);
        NativeAdoption.Outcome Hook() => launchIdentifier ? rig.Missing(LaunchId, "managed") : rig.Missing(Guid.NewGuid().ToString("N"));
        rig.Hook("SessionStart", Hook(), ",\"source\":\"startup\"", "Launch name", "launch-change");
        rig.Hook("UserPromptSubmit", Hook(), ",\"prompt\":\"private\"");
        rig.Permission(Hook(), Commands[0]);

        var session = rig.State();
        Assert.Equal(rig.PlaceholderId, session.AttachmentId);
        Assert.Single(session.Waits);
        Assert.Equal(1, rig.AttachmentFiles());
        var placeholder = rig.Attachment(rig.PlaceholderId);
        Assert.Null(placeholder.Process);
        Assert.Equal("unknown", placeholder.Host.Kind);
        Assert.Null(placeholder.Host.Shell);
        Assert.False(placeholder.ManagedTitle);
        Assert.False(placeholder.ManagedBackground);
        Assert.Equal("shared-runtime", placeholder.Ownership);
        Assert.Equal(AgentModes.Unknown, placeholder.Evidence!.Mode);
        // A placeholder claims no presentation, even when the inherited launch metadata carried a name.
        var identity = rig.Identity();
        Assert.Null(identity.ManualName);
        Assert.Null(identity.Change);
        Assert.True(identity.LaunchPresentationPending);
        Assert.Equal(PaletteOrigins.Derived, identity.PaletteOrigin);
    }

    [Theory]
    [MemberData(nameof(Matrix))]
    public void ProcessLessConversationsKeepTheirOwnPlaceholdersEvenInOneDirectory(string provider, bool viaIngestor)
    {
        using var workspace = new TestWorkspace();
        var other = provider == "claude" ? "codex" : "claude";
        using var first = new Rig(provider, viaIngestor, "first", workspace);
        using var second = new Rig(other, viaIngestor, "first", workspace);
        using var third = new Rig(provider, viaIngestor, "second", workspace);
        first.Hook("SessionStart", first.Missing(Guid.NewGuid().ToString("N")), ",\"source\":\"startup\"");
        first.Permission(first.Missing(Guid.NewGuid().ToString("N")), Commands[0]);
        third.Hook("SessionStart", third.Missing(Guid.NewGuid().ToString("N")), ",\"source\":\"startup\"");
        second.Hook("SessionStart", second.Missing(Guid.NewGuid().ToString("N")), ",\"source\":\"startup\"");

        Assert.NotEqual(first.PlaceholderId, third.PlaceholderId);
        Assert.NotEqual(first.PlaceholderId, second.PlaceholderId);
        Assert.Single(first.State().Waits);
        Assert.Empty(third.State().Waits);
        Assert.Empty(second.State().Waits);
        Assert.Equal(3, first.AttachmentFiles());
    }

    [Theory]
    [MemberData(nameof(Matrix))]
    public void APlainLaunchWhoseFirstHookMissesTheProcessIsUpgradedToItsOwnAttachment(string provider, bool viaIngestor)
    {
        using var rig = new Rig(provider, viaIngestor);
        var agent = rig.Agent();
        rig.Hook("SessionStart", rig.Missing(Guid.NewGuid().ToString("N")), ",\"source\":\"startup\"");
        rig.Permission(rig.Missing(Guid.NewGuid().ToString("N")), Commands[0]);
        Assert.Equal(rig.PlaceholderId, rig.State().AttachmentId);

        rig.Permission(rig.Found(agent), Commands[1]);
        var upgraded = rig.State();
        var own = NativeAdoption.OwnId(provider, agent);
        Assert.Equal(own, upgraded.AttachmentId);
        // The wait shown before the upgrade is kept and the identified request adds its own.
        Assert.Equal(2, upgraded.Waits.Count);
        Assert.Equal(agent, rig.Attachment(own).Process);
        Assert.Equal(2, rig.AttachmentFiles());

        // Later prompts are applied: a new turn clears the waits.
        rig.Hook("UserPromptSubmit", rig.Found(agent), ",\"prompt\":\"private\"");
        Assert.Empty(rig.State().Waits);
        // A plain upgrade applies no launch name, change or palette.
        var identity = rig.Identity();
        Assert.Null(identity.ManualName);
        Assert.Null(identity.Change);
        Assert.Null(identity.LaunchPresentationPending);
        Assert.Equal(PaletteOrigins.Derived, identity.PaletteOrigin);
    }

    [Theory]
    [MemberData(nameof(Matrix))]
    public void AProcessLessHookAfterIdentificationIsAppliedToTheExistingAttachment(string provider, bool viaIngestor)
    {
        using var rig = new Rig(provider, viaIngestor);
        var agent = rig.Agent();
        var own = NativeAdoption.OwnId(provider, agent);
        rig.Hook("SessionStart", rig.Found(agent), ",\"source\":\"startup\"");
        var before = rig.Attachment(own);

        rig.Permission(rig.Missing(Guid.NewGuid().ToString("N")), Commands[0]);
        var session = rig.State();
        Assert.Equal(own, session.AttachmentId);
        Assert.Single(session.Waits);
        var after = rig.Attachment(own);
        Assert.Equal(before.Process, after.Process);
        Assert.Equal(before.Host, after.Host);
        Assert.Equal(before.ManagedTitle, after.ManagedTitle);
        // The process-less hook adds only the conversation's one placeholder record, never one per hook.
        rig.Permission(rig.Missing(Guid.NewGuid().ToString("N")), Commands[1]);
        Assert.Equal(2, rig.State().Waits.Count);
        Assert.Equal(2, rig.AttachmentFiles());
    }

    [Theory]
    [MemberData(nameof(CodexMatrix))]
    public void ABellTowerLaunchWhoseFirstHookMissesTheProcessIsUpgradedAndShowsItsPresentation(string provider, bool viaIngestor)
    {
        using var rig = new Rig(provider, viaIngestor);
        var agent = rig.Agent();
        var launch = new LaunchPresentationStore(rig.Paths).Prepare(LaunchId, Self);
        rig.Hook("SessionStart", rig.Missing(LaunchId, "managed"), ",\"source\":\"startup\"", "Launch task", "launch-change");
        rig.Permission(rig.Missing(LaunchId, "managed"), Commands[0]);
        Assert.Equal(rig.PlaceholderId, rig.State().AttachmentId);
        Assert.NotEqual(launch.Palette, rig.Identity().Palette);
        Assert.Null(rig.Identity().ManualName);

        rig.Permission(rig.Launched(agent, name: "Launch task", change: "launch-change"), Commands[1], "Launch task", "launch-change");
        var upgraded = rig.State();
        Assert.Equal(LaunchId, upgraded.AttachmentId);
        Assert.Equal(2, upgraded.Waits.Count);
        var attachment = rig.Attachment(LaunchId);
        Assert.Equal(agent, attachment.Process);
        Assert.Equal("managed", attachment.Ownership);
        var identity = rig.Identity();
        Assert.Equal("Launch task", identity.ManualName);
        Assert.Equal("launch-change", identity.PinnedChange);
        Assert.Equal(launch.Palette, identity.Palette);
        Assert.Equal(PaletteOrigins.Launch, identity.PaletteOrigin);
        Assert.Null(identity.LaunchPresentationPending);
        Assert.Null(new LaunchPresentationStore(rig.Paths).Read(LaunchId, Self));

        // Later prompt, request and completion of the launch are applied.
        rig.Hook("UserPromptSubmit", rig.Launched(agent, name: "Launch task", change: "launch-change"), ",\"prompt\":\"private\"");
        Assert.Empty(rig.State().Waits);
        rig.Permission(rig.Launched(agent, name: "Launch task", change: "launch-change"), Commands[2], "Launch task", "launch-change");
        Assert.Single(rig.State().Waits);
        rig.Hook("Stop", rig.Launched(agent, name: "Launch task", change: "launch-change"));
        Assert.True(rig.State().CompletionPending || rig.State().ForegroundStopped);
    }

    // ANALYSIS-001: a resumed conversation whose resume hook misses the process is not stuck on its ended attachment.
    [Theory]
    [MemberData(nameof(Matrix))]
    public void AResumeHookThatMissesTheProcessLetsTheResumedRunUpgradeAndShowItsWait(string provider, bool viaIngestor)
    {
        using var rig = new Rig(provider, viaIngestor);
        var first = rig.Agent();
        var second = rig.Agent();
        rig.Hook("SessionStart", rig.Found(first), ",\"source\":\"startup\"");
        rig.Hook("SessionEnd", rig.Found(first));
        Assert.True(rig.State().Ended);

        rig.Hook("SessionStart", rig.Missing(Guid.NewGuid().ToString("N")), ",\"source\":\"resume\"");
        Assert.Equal(rig.PlaceholderId, rig.State().AttachmentId);
        rig.Permission(rig.Found(second), Commands[0]);
        var session = rig.State();
        Assert.Equal(NativeAdoption.OwnId(provider, second), session.AttachmentId);
        Assert.False(session.Ended);
        Assert.Single(session.Waits);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AClaudeBellTowerLaunchWithNoProcessIsNotAPlaceholderAndKeepsItsLaunchIdentity(bool viaIngestor)
    {
        using var rig = new Rig("claude", viaIngestor);
        var agent = rig.Agent();
        var launch = new LaunchPresentationStore(rig.Paths).Prepare(LaunchId, Self);
        rig.Hook("SessionStart", rig.Missing(LaunchId, "managed"), ",\"source\":\"startup\"", "Launch task", "launch-change");
        rig.Permission(rig.Missing(LaunchId, "managed"), Commands[0], "Launch task", "launch-change");

        var session = rig.State();
        Assert.Equal(LaunchId, session.AttachmentId);
        Assert.Single(session.Waits);
        var record = rig.Attachment(LaunchId);
        Assert.Equal("managed", record.Ownership);
        Assert.False(NativeAdoption.IsPlaceholder(record));
        var identity = rig.Identity();
        Assert.Equal("Launch task", identity.ManualName);
        Assert.Equal(launch.Palette, identity.Palette);
        Assert.Null(identity.LaunchPresentationPending);
        Assert.Equal(1, rig.AttachmentFiles());

        // The later hook that identifies the process repairs the same incomplete managed attachment; the session never moves.
        rig.Permission(rig.Launched(agent, name: "Launch task", change: "launch-change"), Commands[1], "Launch task", "launch-change");
        session = rig.State();
        Assert.Equal(LaunchId, session.AttachmentId);
        Assert.Equal(2, session.Waits.Count);
        Assert.Equal(agent, rig.Attachment(LaunchId).Process);
    }

    [Theory]
    [MemberData(nameof(CodexMatrix))]
    public void ALaterIdentifiedHookDoesNotApplyTheLaunchValuesAgain(string provider, bool viaIngestor)
    {
        using var rig = new Rig(provider, viaIngestor);
        var agent = rig.Agent();
        new LaunchPresentationStore(rig.Paths).Prepare(LaunchId, Self);
        rig.Hook("SessionStart", rig.Missing(LaunchId, "managed"), ",\"source\":\"startup\"");
        rig.Hook("UserPromptSubmit", rig.Launched(agent, name: "Launch task", change: "launch-change"), ",\"prompt\":\"private\"", "Launch task", "launch-change");
        Assert.Equal("Launch task", rig.Identity().ManualName);

        // The user clears the name and the change; the next identified hook must not bring the launch values back.
        new IdentityStore(rig.Paths).Update(rig.Key, rig.Workspace.Root, identity =>
        {
            identity.ManualName = null;
            ChangeOrigin.Pin(identity, null);
            return true;
        });
        rig.Hook("UserPromptSubmit", rig.Launched(agent, name: "Launch task", change: "launch-change"), ",\"prompt\":\"private\"", "Launch task", "launch-change");
        var identity = rig.Identity();
        Assert.Null(identity.ManualName);
        Assert.Null(identity.Change);
    }

    [Theory]
    [MemberData(nameof(CodexMatrix))]
    public void ValuesTheUserSetBeforeTheUpgradeAreKept(string provider, bool viaIngestor)
    {
        using var rig = new Rig(provider, viaIngestor);
        var agent = rig.Agent();
        new LaunchPresentationStore(rig.Paths).Prepare(LaunchId, Self);
        rig.Hook("SessionStart", rig.Missing(LaunchId, "managed"), ",\"source\":\"startup\"");
        Assert.True(rig.Identity().LaunchPresentationPending);
        var identities = new IdentityStore(rig.Paths);
        identities.Update(rig.Key, rig.Workspace.Root, identity =>
        {
            identity.ManualName = "Mine";
            ChangeOrigin.Pin(identity, "my-change", ChangeOrigin.User);
            return true;
        });
        var chosen = identities.SetColor(rig.Key, rig.Workspace.Root, "#336699").Palette;

        rig.Hook("UserPromptSubmit", rig.Launched(agent, name: "Launch task", change: "launch-change"), ",\"prompt\":\"private\"", "Launch task", "launch-change");
        Assert.Equal(LaunchId, rig.State().AttachmentId);
        var identity = rig.Identity();
        Assert.Equal("Mine", identity.ManualName);
        Assert.Equal("my-change", identity.Change);
        Assert.Equal(chosen, identity.Palette);
        Assert.Equal(PaletteOrigins.User, identity.PaletteOrigin);
        Assert.Null(identity.LaunchPresentationPending);
    }

    [Theory]
    [MemberData(nameof(CodexMatrix))]
    public void AnIdentityWithoutAPaletteOriginKeepsItsPaletteAtTheUpgrade(string provider, bool viaIngestor)
    {
        using var rig = new Rig(provider, viaIngestor);
        var agent = rig.Agent();
        new LaunchPresentationStore(rig.Paths).Prepare(LaunchId, Self);
        rig.Hook("SessionStart", rig.Missing(LaunchId, "managed"), ",\"source\":\"startup\"");
        Assert.True(rig.Identity().LaunchPresentationPending);
        var identities = new IdentityStore(rig.Paths);
        identities.Update(rig.Key, rig.Workspace.Root, identity =>
        {
            identity.PaletteOrigin = null;
            return true;
        });
        var kept = rig.Identity().Palette;

        rig.Hook("UserPromptSubmit", rig.Launched(agent, name: "Launch task", change: "launch-change"), ",\"prompt\":\"private\"", "Launch task", "launch-change");
        var identity = rig.Identity();
        Assert.Equal(kept, identity.Palette);
        Assert.Equal("Launch task", identity.ManualName);
    }

    [Theory]
    [MemberData(nameof(CodexMatrix))]
    public void ANestedAgentInheritingTheLaunchIdentifierUpgradesOnlyToItsOwnAttachment(string provider, bool viaIngestor)
    {
        using var rig = new Rig(provider, viaIngestor);
        var launchAgent = rig.Agent();
        var nested = rig.Agent();
        var presentation = new LaunchPresentationStore(rig.Paths).Prepare(LaunchId, Self);
        // The launch's own record: a managed attachment whose agent is a different live process.
        new AttachmentStore(rig.Paths).Save(rig.Captured(launchAgent, LaunchId, "managed", Self) with { Evidence = AttachmentEvidence.ForManagedLaunch() });
        rig.Hook("SessionStart", rig.Missing(LaunchId, "managed"), ",\"source\":\"startup\"");
        rig.Permission(rig.Missing(LaunchId, "managed"), Commands[0]);
        var recordBefore = File.ReadAllBytes(Path.Combine(rig.Paths.Attachments, ContentHash.Compute(LaunchId) + ".json"));

        // The nested agent is a client of its own (classified direct) that inherited the launch identifier and variables.
        var inherited = NativeAdoption.Apply(rig.Captured(nested, LaunchId, "managed", Self, "launch-env"), rig.Session,
            provider == "claude" ? AgentModes.InteractiveClient : AgentModes.EmbeddedRuntime, AgentModeClassifier.MayShareBackend(provider));
        rig.Permission(inherited, Commands[1]);

        var own = NativeAdoption.OwnId(provider, nested);
        var session = rig.State();
        Assert.Equal(own, session.AttachmentId);
        Assert.Equal(2, session.Waits.Count);
        Assert.Equal(nested, rig.Attachment(own).Process);
        Assert.Equal(recordBefore, File.ReadAllBytes(Path.Combine(rig.Paths.Attachments, ContentHash.Compute(LaunchId) + ".json")));
        var identity = rig.Identity();
        Assert.Null(identity.ManualName);
        Assert.Null(identity.Change);
        Assert.NotEqual(presentation.Palette, identity.Palette);
        Assert.Equal(PaletteOrigins.Derived, identity.PaletteOrigin);
        Assert.NotNull(new LaunchPresentationStore(rig.Paths).Read(LaunchId, Self));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AnUnprovenProvisionalCodexCaptureLeavesTheConversationOnItsPlaceholder(bool viaIngestor)
    {
        using var rig = new Rig("codex", viaIngestor);
        var launchAgent = rig.Agent();
        var nested = rig.Agent();
        new LaunchPresentationStore(rig.Paths).Prepare(LaunchId, Self);
        new AttachmentStore(rig.Paths).Save(rig.Captured(launchAgent, LaunchId, "managed", Self) with { Evidence = AttachmentEvidence.ForManagedLaunch() });
        rig.Hook("SessionStart", rig.Missing(LaunchId, "managed"), ",\"source\":\"startup\"");
        rig.Permission(rig.Missing(LaunchId, "managed"), Commands[0]);

        // Unknown mode with the launch's identifier from another process: the launch proof fails, so nothing is claimed.
        var unproven = NativeAdoption.Apply(rig.Captured(nested, LaunchId, "managed", Self, "launch-env"), rig.Session,
            AgentModes.Unknown, true, Self, [Self]);
        rig.Permission(unproven, Commands[1]);

        var session = rig.State();
        Assert.Equal(rig.PlaceholderId, session.AttachmentId);
        Assert.Equal(2, session.Waits.Count);
        Assert.Null(rig.Identity().ManualName);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AProvenSharedCodexBackendIsNotUpgradedByADirectProcessOfTheSameConversation(bool viaIngestor)
    {
        // Claude Code has no shared backend, so this scenario is not applicable to it; the reducer rule itself is provider-neutral
        // and covered for both providers in PlaceholderBindingTests.
        using var rig = new Rig("codex", viaIngestor);
        var agent = rig.Agent();
        NativeAdoption.Outcome Backend() => NativeAdoption.Apply(rig.Captured(null, "inherited", "observed"), rig.Session, AgentModes.SharedBackend, true);
        rig.Hook("SessionStart", Backend(), ",\"source\":\"startup\"");
        rig.Permission(Backend(), Commands[0]);
        Assert.Equal(AgentModes.SharedBackend, rig.Attachment(rig.PlaceholderId).Evidence!.Mode);

        rig.Permission(rig.Found(agent), Commands[1]);
        var session = rig.State();
        Assert.Equal(rig.PlaceholderId, session.AttachmentId);
        Assert.Single(session.Waits);

        // Only a registration rebinds it, as before.
        rig.Hook("SessionStart", rig.Found(agent), ",\"source\":\"startup\"");
        Assert.Equal(NativeAdoption.OwnId("codex", agent), rig.State().AttachmentId);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MixedClaudeAndCodexLaunchesWithProcessLessFirstHooksAreUpgradedIndependently(bool viaIngestor)
    {
        using var workspace = new TestWorkspace();
        using var claudeLaunch = new Rig("claude", viaIngestor, "claude-launch", workspace);
        using var claudePlain = new Rig("claude", viaIngestor, "claude-plain", workspace);
        using var codexLaunch = new Rig("codex", viaIngestor, "codex-launch", workspace);
        using var codexPlain = new Rig("codex", viaIngestor, "codex-plain", workspace);
        var all = new[] { claudeLaunch, claudePlain, codexLaunch, codexPlain };
        var launches = new Dictionary<Rig, string> { [claudeLaunch] = "att-claude-launch", [codexLaunch] = "att-codex-launch" };
        var presentations = launches.ToDictionary(pair => pair.Key, pair => new LaunchPresentationStore(workspace.Paths).Prepare(pair.Value, Self).Palette);

        // Every conversation starts with a process-less hook and shows a wait, all interleaved.
        foreach (var rig in all)
        {
            var id = launches.GetValueOrDefault(rig);
            rig.Hook("SessionStart", id is null ? rig.Missing(Guid.NewGuid().ToString("N")) : rig.Missing(id, "managed"), ",\"source\":\"startup\"", id is null ? null : "Task " + rig.Session);
        }
        foreach (var rig in all)
        {
            var id = launches.GetValueOrDefault(rig);
            rig.Permission(id is null ? rig.Missing(Guid.NewGuid().ToString("N")) : rig.Missing(id, "managed"), Commands[0]);
        }
        foreach (var rig in all)
        {
            // A Claude Bell Tower launch is the incomplete managed attachment from its first hook; every other conversation is on its placeholder.
            Assert.Equal(rig == claudeLaunch ? launches[rig] : rig.PlaceholderId, rig.State().AttachmentId);
        }

        // Then each identifies its agent process (the launches prove their launch), again interleaved.
        foreach (var rig in all)
        {
            var agent = rig.Agent();
            if (launches.TryGetValue(rig, out var id))
            {
                rig.Permission(rig.Launched(agent, id, "Task " + rig.Session, null), Commands[1], "Task " + rig.Session);
            }
            else
            {
                rig.Permission(rig.Found(agent), Commands[1]);
            }
        }

        var accents = new HashSet<string>();
        foreach (var rig in all)
        {
            var session = rig.State();
            var identity = rig.Identity();
            Assert.Equal(2, session.Waits.Count);
            if (launches.TryGetValue(rig, out var id))
            {
                Assert.Equal(id, session.AttachmentId);
                Assert.Equal("Task " + rig.Session, identity.ManualName);
                Assert.Equal(presentations[rig], identity.Palette);
            }
            else
            {
                Assert.StartsWith(rig.Provider + "-", session.AttachmentId);
                Assert.NotEqual(rig.PlaceholderId, session.AttachmentId);
                Assert.DoesNotContain("att-", session.AttachmentId);
                Assert.Null(identity.ManualName);
            }
            Assert.True(accents.Add(identity.Palette.Accent));
        }
    }
}
