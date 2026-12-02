namespace BellTower.Core;

public sealed record SessionIdentity : System.Text.Json.Serialization.IJsonOnDeserialized
{
    // Fields of earlier builds that no longer exist. JsonExtensionData would carry them through every save, so they are dropped on read.
    private static readonly string[] RemovedFields =
        ["ForkParent", "ForkInheritedFrom", "ForkBoundaryOffset", "WorkFloorAt", "WorkBranch", "ChangeSourceValue", "SelectionEvent", "Role", "CheckoutWork"];

    public void OnDeserialized()
    {
        if (AdditionalData is not null)
        {
            foreach (var key in AdditionalData.Keys.Where(key => RemovedFields.Contains(key, StringComparer.OrdinalIgnoreCase)).ToArray())
            { AdditionalData.Remove(key); }
        }
        // A stored change without a user or launch origin is not a pin; the next work evidence sets the association.
        if (Change is not null && ChangeOrigin.Of(this) is null)
        { Change = ChangeSource = null; }
        if (CheckoutSource == "retained")
        { CheckoutSource = "launch"; }
    }


    [System.Text.Json.Serialization.JsonExtensionData]
    public Dictionary<string, System.Text.Json.JsonElement>? AdditionalData { get; set; }
    public required string Key { get; init; }
    public string DefaultName { get; init; } = "Session";
    public string? ManualName { get; set; }
    public string? Change { get; set; }
    // Where Change came from (ChangeOrigin): user or launch.
    public string? ChangeSource { get; set; }
    public string? NativeTitle { get; set; }
    public string? NativeTitleSource { get; set; }
    public string? ActiveWork { get; set; }
    public string? AutomaticSubject { get; set; }
    public string? LaunchDirectory { get; set; }
    public string? WorkingCheckout { get; set; }
    public string? CheckoutPin { get; set; }
    // Latest working directory reported by a main-thread provider hook; verified by the resolver before use.
    public string? ProviderCwd { get; set; }
    public string CheckoutSource { get; set; } = "launch";
    public string? ObservedBranch { get; set; }
    public string? TranscriptPath { get; set; }
    public long HistoryOffset { get; set; }
    public long HistoryLength { get; set; }
    public string? HistoryFingerprint { get; set; }
    public long NativeTitleOffset { get; set; } = -1;
    // Native title the user released with "use Bell Tower name"; the same title is not applied again.
    public string? NativeTitleReleased { get; set; }
    // Set when the conversation was started with the "clear" session-start source: open until the carried-over native name is
    // inherited or the first user prompt (Codex) or user message (Claude) closes it; the mark itself stays. Additive and optional.
    public string? ClearedStart { get; set; }
    public string? ColorPin { get; set; }
    public string? WorkSource { get; set; }
    public bool WorkWeak { get; set; }
    public long HistoryWorkOffset { get; set; } = -1;
    public List<HistoryResult> HistoryResults { get; set; } = [];
    public List<HistoryWork> HistoryCalls { get; set; } = [];
    public string? SelectionOperation { get; set; }
    public DateTimeOffset? SelectionAt { get; set; }
    public List<string> SelectionReceipts { get; init; } = [];
    public List<SelectionEvidence> SelectionEvidence { get; set; } = [];
    public DateTimeOffset? SelectionFloorAt { get; set; }
    public string? SelectionRoot { get; set; }
    public string? SelectionStore { get; set; }
    public bool NativeSyncEnabled { get; set; } = true;
    public bool NativeSyncTakeOwnership { get; set; }
    public string? NativeLastName { get; set; }
    // Name Bell Tower is about to write (or just wrote) to the provider; recorded before the write so that a
    // concurrent history pass never mistakes Bell Tower's own title for a user rename.
    public string? NativePendingName { get; set; }
    // The last few names published for the session (NativeNamePolicy.RecentLimit), so a name that lands after the change
    // has already moved on is still recognized as Bell Tower's own.
    public List<string> NativeRecentNames { get; set; } = [];
    public string NativeSyncStatus { get; set; } = "unavailable";
    public required Palette Palette { get; set; }
    // Where Palette came from: derived (allocated when the identity was created), launch (a Bell Tower launch's prepared palette) or user
    // (an explicit color or reset). Additive and optional; an identity without it counts as user-set, so its palette is never replaced.
    public string? PaletteOrigin { get; set; }
    // Set when a process-less placeholder capture created the identity, so no launch name, change or palette was applied. The next
    // direct capture of the conversation clears it, applying the launch values once when it is a Bell Tower launch.
    public bool? LaunchPresentationPending { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public string? PinnedChange => ChangeOrigin.IsPin(this) ? Change : null;
    [System.Text.Json.Serialization.JsonIgnore]
    public string? WorkSubject => PinnedChange ?? ActiveWork;
    public string Subject => WorkSubject ?? AutomaticSubject ?? DefaultName;
    public string Name => ManualName ?? NativeTitle ?? Subject;
    // Where Name comes from: manual, native-user, pinned-change, a work source, or fallback (directory, branch or ticket).
    [System.Text.Json.Serialization.JsonIgnore]
    public string Provenance => ManualName is not null ? "manual" : NativeTitle is not null ? "native-user" :
        PinnedChange is not null ? "pinned-change" : ActiveWork is not null ? WorkSource ?? "work" : "fallback";
    public string Checkout(string fallback) => CheckoutPin ?? WorkingCheckout ?? LaunchDirectory ?? fallback;
}
