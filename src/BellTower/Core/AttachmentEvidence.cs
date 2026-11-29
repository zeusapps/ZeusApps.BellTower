using System.Text.Json.Serialization;

namespace BellTower.Core;

/// <summary>Verified classification of the agent process that hosts a hook. Persisted as text so unknown future values survive.</summary>
public static class AgentModes
{
    public const string Unknown = "unknown";
    public const string InteractiveClient = "interactive-client";
    public const string EmbeddedRuntime = "embedded-runtime";
    public const string SharedBackend = "shared-backend";
    public const string Headless = "headless";
}

/// <summary>Who ends the conversation's work. Independent of whether a terminal is known.</summary>
public static class LifecycleOwners
{
    public const string Unknown = "unknown";
    public const string BellTower = "bell-tower";
    public const string AgentProcess = "agent-process";
    public const string SharedBackend = "shared-backend";
}

public static class EvidenceStatus
{
    public const string Unverified = "unverified";
    public const string HookObserved = "hook-observed";
    public const string None = "none";
    // Terminal facet values written by the lifecycle reducer. Disconnected and demoted never mean the conversation ended.
    public const string Connected = "connected";
    public const string Disconnected = "disconnected";
    public const string Demoted = "demoted";
}

/// <summary>How Bell Tower can reach the provider runtime for status. Access never implies lifecycle ownership.</summary>
public sealed record RuntimeEvidence
{
    public string Access { get; init; } = EvidenceStatus.None;
    public string? Source { get; init; }
}

/// <summary>
/// Whether a terminal destination has been verified for this conversation. Unverified by default. Client, shell, ordering
/// key and observation time are reserved for the shared-Codex endpoint binder (task 4.2); nothing writes them yet.
/// </summary>
public sealed record TerminalEvidence
{
    public string Binding { get; init; } = EvidenceStatus.Unverified;
    public string? Source { get; init; }
    public ProcessIdentity? Client { get; init; }
    public ProcessIdentity? Shell { get; init; }
    public string? OrderingKey { get; init; }
    public DateTimeOffset? ObservedAt { get; init; }
}

/// <summary>
/// The direct attachment a provisional capture would become. It travels inside evidence so the wire shape of the capture
/// stays fail closed (shared runtime) for every consumer; only a consumer that verifies the launch record may promote it.
/// </summary>
public sealed record DirectCandidate
{
    public required string Id { get; init; }
    public required ProcessIdentity Process { get; init; }
    public HostTarget Host { get; init; } = new();
    public bool ManagedTitle { get; init; }
    public bool ManagedBackground { get; init; }
    public string? Name { get; init; }
    public string? Change { get; init; }
}

/// <summary>
/// Independent facets of an attachment: conversation health, runtime access, terminal binding and lifecycle ownership.
/// The stored source of conversation health and lifecycle ownership. It is stamped with the process generation it
/// describes; evidence of another generation is treated as absent.
/// </summary>
public sealed record AttachmentEvidence
{
    public ProcessIdentity? Generation { get; init; }
    public string Mode { get; init; } = AgentModes.Unknown;
    // Set by a capture that needs the launch record to be verified before it may stay direct; cleared by NativeAdoption.Reconcile.
    public bool Provisional { get; init; }
    // Wire form only: the direct candidate of a provisional capture. Never persisted after adoption.
    public DirectCandidate? Candidate { get; init; }
    // Proof inputs of a provisional capture, read by NativeAdoption.Reconcile and cleared when a proof succeeds, so an adopted
    // attachment never carries them. A capture that stays provisional or falls back to the shared shape may still hold them.
    // The hooked agent's direct parent (creation time included), used to prove a profile launch from its recorded shell.
    public ProcessIdentity? AgentParent { get; init; }
    // The hooked agent's ancestors above the direct parent included, nearest first and bounded by NativeAdoption.MaxOwnedDepth,
    // so an owned runtime's manager behind a script or npm launcher can be proven. The list ends before the first ancestor that is
    // an image of the agent's provider, so a nested agent's list never reaches a manager above another agent.
    public IReadOnlyList<ProcessIdentity>? AgentAncestors { get; init; }
    public string ConversationHealth { get; init; } = EvidenceStatus.Unverified;
    public DateTimeOffset? ConversationObservedAt { get; init; }
    public RuntimeEvidence? Runtime { get; init; } = new();
    public TerminalEvidence? Terminal { get; init; } = new();
    public string LifecycleOwner { get; init; } = LifecycleOwners.Unknown;

    [JsonIgnore]
    public RuntimeEvidence RuntimeAccess => Runtime ?? new();
    [JsonIgnore]
    public TerminalEvidence TerminalBinding => Terminal ?? new();

    public static AttachmentEvidence ForManagedLaunch(ProcessIdentity? generation = null) =>
        new() { LifecycleOwner = LifecycleOwners.BellTower, Generation = generation };

    /// <summary>The lifecycle owner of a capture from its ownership label and process evidence.</summary>
    public static string LifecycleFor(string ownership, bool hasProcess) => ownership switch
    {
        "managed" => LifecycleOwners.BellTower,
        "shared-runtime" => LifecycleOwners.SharedBackend,
        "observed" when hasProcess => LifecycleOwners.AgentProcess,
        _ => LifecycleOwners.Unknown
    };

    /// <summary>The evidence an attachment carries; evidence stamped with another process generation is discarded.</summary>
    public static AttachmentEvidence Of(Attachment attachment) =>
        attachment.Evidence is { } stored && stored.Generation == attachment.Process ? stored : new AttachmentEvidence { Generation = attachment.Process };

    public AttachmentEvidence Stamped(ProcessIdentity? generation) => this with { Generation = generation };

    /// <summary>Records a hook as conversation evidence; a later event may recover a missed registration without changing other facets.</summary>
    public static AttachmentEvidence Observe(AttachmentEvidence evidence, DateTimeOffset at) => evidence with
    {
        ConversationHealth = EvidenceStatus.HookObserved,
        ConversationObservedAt = evidence.ConversationObservedAt is { } known && known > at ? known : at
    };

    /// <summary>
    /// Merges a new capture into the stored evidence. An established mode, lifecycle owner, terminal binding and runtime
    /// access are never replaced by a later hook (mode and owner may be learned from unknown); only an explicit replacement
    /// generation adopts the new capture's facets.
    /// </summary>
    public static AttachmentEvidence Merge(Attachment previous, Attachment captured, bool replacement, DateTimeOffset at)
    {
        var stored = Of(previous);
        var incoming = Of(captured);
        if (replacement)
        {
            return Observe(incoming with
            {
                ConversationObservedAt = stored.ConversationObservedAt
            }, at);
        }
        return Observe(stored with
        {
            Mode = stored.Mode == AgentModes.Unknown ? incoming.Mode : stored.Mode,
            LifecycleOwner = stored.LifecycleOwner == LifecycleOwners.Unknown ? incoming.LifecycleOwner : stored.LifecycleOwner,
            Provisional = false
        }, at);
    }
}
