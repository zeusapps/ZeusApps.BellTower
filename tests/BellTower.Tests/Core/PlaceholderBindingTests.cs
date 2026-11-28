using BellTower.Core;
using BellTower.IO;
using Xunit;

namespace BellTower.Tests.Core;

// fix-null-process-hook-identity, design decision 2: the session reducer owns the binding of a session to its attachment. A placeholder
// (a capture with no agent process) is upgraded by a later verified direct attachment without losing state; a proven shared backend and a
// different direct attachment keep the earlier rule. Every row runs for both providers, through the unordered and the causal reducer.
public sealed class PlaceholderBindingTests
{
    private const string Session = "conversation";
    private static readonly DateTimeOffset Start = DateTimeOffset.UtcNow.AddMinutes(-10);

    public static TheoryData<string, bool> Cases => new()
    {
        { "claude", false }, { "claude", true }, { "codex", false }, { "codex", true }
    };

    private static string Placeholder(string provider) => NativeAdoption.SharedId(provider, Session);
    private static string Direct(string provider) => provider + "-100-200";

    private static Observation Event(string provider, EventKind kind, string attachment, int seconds, bool? placeholder, string? supersedes = null,
        string? operation = null, string? turn = "turn-1") => new()
        {
            Provider = provider,
            SessionId = Session,
            AttachmentId = attachment,
            Kind = kind,
            At = Start.AddSeconds(seconds),
            OperationId = operation,
            TurnId = turn,
            AdapterRevision = Observation.HumanWaitRevision,
            Placeholder = placeholder,
            SupersedesAttachmentId = supersedes
        };

    private static Observation OnPlaceholder(string provider, EventKind kind, int seconds, string? operation = null, string? turn = "turn-1") =>
        Event(provider, kind, Placeholder(provider), seconds, true, operation: operation, turn: turn);

    private static Observation OnDirect(string provider, EventKind kind, int seconds, bool upgrade, string? operation = null, string? turn = "turn-1") =>
        Event(provider, kind, Direct(provider), seconds, false, upgrade ? Placeholder(provider) : null, operation, turn);

    private static void Apply(AppState state, Observation observation, bool causal) =>
        SessionReducer.Apply(state, causal ? observation with { IngressAt = observation.At } : observation);

    private static SessionState Of(AppState state, string provider) => state.Sessions[provider + ":" + Session];

    // A placeholder session with a turn, an in-flight operation and an unresolved permission wait.
    private static AppState Waiting(string provider, bool causal)
    {
        var state = new AppState();
        Apply(state, OnPlaceholder(provider, EventKind.Register, 0), causal);
        Apply(state, OnPlaceholder(provider, EventKind.Prompt, 1), causal);
        Apply(state, OnPlaceholder(provider, EventKind.ToolStart, 2, operation: "tool-1"), causal);
        Apply(state, OnPlaceholder(provider, EventKind.Permission, 3, operation: "tool-1"), causal);
        return state;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void PlaceholderEventsOfOneConversationShareOneBinding(string provider, bool causal)
    {
        var state = Waiting(provider, causal);
        var session = Of(state, provider);
        Assert.Equal(Placeholder(provider), session.AttachmentId);
        Assert.Single(session.Waits);
        Apply(state, OnPlaceholder(provider, EventKind.ToolEnd, 4, operation: "tool-1"), causal);
        Assert.Empty(Of(state, provider).Waits);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void ADirectAttachmentUpgradesAPlaceholderSessionAndKeepsItsState(string provider, bool causal)
    {
        var state = Waiting(provider, causal);
        var before = Of(state, provider);
        var (wait, episode, turn, revision, operations) = (Assert.Single(before.Waits), before.Episode, before.TurnId, before.ApprovalRevision, before.Operations.Keys.ToArray());

        Apply(state, OnDirect(provider, EventKind.ToolStart, 5, upgrade: true, operation: "tool-2"), causal);

        var session = Of(state, provider);
        Assert.Equal(Direct(provider), session.AttachmentId);
        Assert.Equal(wait.OperationId, Assert.Single(session.Waits).OperationId);
        Assert.Equal(episode, session.Episode);
        Assert.Equal(turn, session.TurnId);
        Assert.Equal(revision, session.ApprovalRevision);
        Assert.All(operations, operation => Assert.True(session.Operations.ContainsKey(operation)));
        Assert.False(session.Ended);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void AnOpenPermissionWaitFromBeforeTheUpgradeIsShownAndResolvedAfterIt(string provider, bool causal)
    {
        var state = Waiting(provider, causal);
        Apply(state, OnDirect(provider, EventKind.ToolStart, 4, upgrade: true, operation: "tool-2"), causal);
        Assert.Single(Of(state, provider).Waits);
        Apply(state, OnDirect(provider, EventKind.ToolEnd, 5, upgrade: false, operation: "tool-1"), causal);
        Assert.Empty(Of(state, provider).Waits);
        Assert.Equal(Direct(provider), Of(state, provider).AttachmentId);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void ADirectUpgradeIsNotARegistrationSoItNeverResetsTheSession(string provider, bool causal)
    {
        var state = Waiting(provider, causal);
        Apply(state, OnDirect(provider, EventKind.Register, 5, upgrade: true), causal);
        var session = Of(state, provider);
        Assert.Equal(Direct(provider), session.AttachmentId);
        Assert.Single(session.Waits);
        Assert.NotNull(session.TurnId);
        Assert.NotEmpty(session.Operations);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void AProcessLessEventOfADirectlyBoundSessionIsAppliedToItsCurrentAttachment(string provider, bool causal)
    {
        var state = new AppState();
        Apply(state, OnDirect(provider, EventKind.Register, 0, upgrade: false), causal);
        Apply(state, OnPlaceholder(provider, EventKind.Prompt, 1, turn: "turn-9"), causal);
        Apply(state, OnPlaceholder(provider, EventKind.Permission, 2, operation: "tool-9", turn: "turn-9"), causal);
        var session = Of(state, provider);
        Assert.Equal(Direct(provider), session.AttachmentId);
        Assert.Equal("turn-9", session.TurnId);
        Assert.Single(session.Waits);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void AProvenSharedBackendIsNotUpgradedAndOnlyARegistrationRebindsIt(string provider, bool causal)
    {
        var state = new AppState();
        var shared = Placeholder(provider);
        Apply(state, Event(provider, EventKind.Register, shared, 0, placeholder: false), causal);
        Apply(state, Event(provider, EventKind.Prompt, shared, 1, false), causal);
        Apply(state, Event(provider, EventKind.Permission, shared, 2, false, operation: "tool-1"), causal);
        // The adopting side finds no placeholder record for a proven backend, so the direct observation carries no supersede marker.
        Apply(state, OnDirect(provider, EventKind.Prompt, 3, upgrade: false, turn: "turn-2"), causal);
        var session = Of(state, provider);
        Assert.Equal(shared, session.AttachmentId);
        Assert.Equal("turn-1", session.TurnId);
        Assert.Single(session.Waits);

        Apply(state, OnDirect(provider, EventKind.Register, 4, upgrade: false), causal);
        session = Of(state, provider);
        Assert.Equal(Direct(provider), session.AttachmentId);
        Assert.Empty(session.Waits);
    }

    // ANALYSIS-001: a resume hook that cannot find the process begins a new run, so it rebinds to the placeholder and the next identified hook upgrades.
    [Theory]
    [MemberData(nameof(Cases))]
    public void AProcessLessResumeRegistrationRebindsAnEndedDirectSessionSoTheResumedRunUpgradesAndKeepsItsWait(string provider, bool causal)
    {
        var state = new AppState();
        Apply(state, OnDirect(provider, EventKind.Register, 0, upgrade: false), causal);
        Apply(state, OnDirect(provider, EventKind.Prompt, 1, upgrade: false), causal);
        Apply(state, OnDirect(provider, EventKind.End, 2, upgrade: false), causal);
        Assert.True(Of(state, provider).Ended);

        Apply(state, OnPlaceholder(provider, EventKind.Register, 10) with { RegistrationSource = "resume" }, causal);
        var rebound = Of(state, provider);
        Assert.Equal(Placeholder(provider), rebound.AttachmentId);
        Assert.False(rebound.Ended);

        var resumed = provider + "-300-400";
        Apply(state, Event(provider, EventKind.Permission, resumed, 11, false, Placeholder(provider), operation: "tool-r", turn: "turn-2"), causal);
        var session = Of(state, provider);
        Assert.Equal(resumed, session.AttachmentId);
        Assert.Single(session.Waits);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void AProcessLessSameRunRegistrationKeepsTheWaitOfADirectSession(string provider, bool causal)
    {
        var state = new AppState();
        Apply(state, OnDirect(provider, EventKind.Register, 0, upgrade: false), causal);
        Apply(state, OnDirect(provider, EventKind.Permission, 1, upgrade: false, operation: "tool-1"), causal);
        // A compact or clear restarts the session inside the same run.
        Apply(state, OnPlaceholder(provider, EventKind.Register, 2) with { RegistrationSource = "compact" }, causal);
        var session = Of(state, provider);
        Assert.Equal(Direct(provider), session.AttachmentId);
        Assert.Single(session.Waits);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void ADifferentDirectAttachmentKeepsTheEarlierRule(string provider, bool causal)
    {
        var state = new AppState();
        Apply(state, OnDirect(provider, EventKind.Register, 0, upgrade: false), causal);
        Apply(state, OnDirect(provider, EventKind.Permission, 1, upgrade: false, operation: "tool-1"), causal);
        var other = Event(provider, EventKind.Prompt, provider + "-300-400", 2, false, Placeholder(provider));
        Apply(state, other, causal);
        Assert.Equal(Direct(provider), Of(state, provider).AttachmentId);
        Assert.Single(Of(state, provider).Waits);
        Apply(state, other with { Id = Guid.NewGuid().ToString("N"), Kind = EventKind.Register, At = Start.AddSeconds(3) }, causal);
        Assert.Equal(provider + "-300-400", Of(state, provider).AttachmentId);
        Assert.Empty(Of(state, provider).Waits);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void ObservationsWithoutThePlaceholderFieldReplayWithTheEarlierRule(string provider, bool causal)
    {
        var legacy = new AppState();
        Apply(legacy, Event(provider, EventKind.Register, Placeholder(provider), 0, placeholder: null), causal);
        Apply(legacy, Event(provider, EventKind.Permission, Placeholder(provider), 1, null, operation: "tool-1"), causal);
        Apply(legacy, Event(provider, EventKind.Prompt, Direct(provider), 2, null), causal);
        Assert.Equal(Placeholder(provider), Of(legacy, provider).AttachmentId);
        Assert.Single(Of(legacy, provider).Waits);
        Apply(legacy, Event(provider, EventKind.Register, Direct(provider), 3, null), causal);
        Assert.Equal(Direct(provider), Of(legacy, provider).AttachmentId);
        Assert.Empty(Of(legacy, provider).Waits);

        // A stored observation written before the fields existed decodes with both unset.
        var old = Json.Decode<Observation>("""{"provider":"claude","sessionId":"s","attachmentId":"a","kind":"Prompt"}""");
        Assert.Null(old.Placeholder);
        Assert.Null(old.SupersedesAttachmentId);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void ALateUpgradeStillRebindsTheSessionWhileTheEventFollowsTheOrderingRules(string provider, bool causal)
    {
        var state = Waiting(provider, causal);
        Apply(state, OnPlaceholder(provider, EventKind.Prompt, 20, turn: "turn-2"), causal);
        // Arrives after the new turn began but carries an earlier time.
        Apply(state, OnDirect(provider, EventKind.ToolStart, 10, upgrade: true, operation: "tool-late", turn: "turn-2"), causal);
        Assert.Equal(Direct(provider), Of(state, provider).AttachmentId);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void AnEndedPlaceholderSessionIsReboundWithoutBeingRevived(string provider, bool causal)
    {
        var state = Waiting(provider, causal);
        Apply(state, OnPlaceholder(provider, EventKind.End, 4), causal);
        Assert.True(Of(state, provider).Ended);
        Apply(state, OnDirect(provider, EventKind.ToolStart, 5, upgrade: true, operation: "tool-2"), causal);
        var session = Of(state, provider);
        Assert.True(session.Ended);
        Assert.Equal(Direct(provider), session.AttachmentId);
    }

    [Theory]
    [InlineData("claude")]
    [InlineData("codex")]
    public void ReplayOfTheJournalGivesTheSameStateAsTheLiveRunInAnyArrivalOrder(string provider)
    {
        var sequence = new[]
        {
            Event(provider, EventKind.Register, Placeholder(provider), 0, true),
            Event(provider, EventKind.Prompt, Placeholder(provider), 1, true),
            Event(provider, EventKind.Permission, Placeholder(provider), 2, true, operation: "tool-1"),
            Event(provider, EventKind.ToolStart, Direct(provider), 3, false, Placeholder(provider), operation: "tool-2"),
            Event(provider, EventKind.Permission, Placeholder(provider), 4, true, operation: "tool-3"),
            Event(provider, EventKind.ToolEnd, Direct(provider), 5, false, Placeholder(provider), operation: "tool-1")
        }.Select(item => item with { IngressAt = item.At }).ToArray();

        var live = new AppState();
        foreach (var item in sequence)
        {
            SessionReducer.Apply(live, item);
        }
        var shuffled = new AppState();
        foreach (var item in sequence.Reverse())
        {
            SessionReducer.Apply(shuffled, item);
        }
        // Rebuilding from the stored (serialized) journal reproduces the same state.
        var stored = Json.Decode<SessionState>(Json.Encode(Of(live, provider)));
        var replay = new AppState();
        foreach (var item in stored.CausalEvents)
        {
            SessionReducer.Apply(replay, item);
        }

        foreach (var result in new[] { live, shuffled, replay })
        {
            var session = Of(result, provider);
            Assert.Equal(Direct(provider), session.AttachmentId);
            Assert.Equal("tool-3", Assert.Single(session.Waits).OperationId);
        }
    }
}
