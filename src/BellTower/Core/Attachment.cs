namespace BellTower.Core;

public sealed record Attachment(string Id, string Provider, ProcessIdentity? Process, HostTarget Host,
    string Directory, DateTimeOffset RegisteredAt, DateTimeOffset? EndedAt = null, bool ManagedTitle = false, bool ManagedBackground = false)
{
    public AttachmentEvidence? Evidence { get; init; }

    /// <summary>Who owns the conversation's lifecycle, as the label the diagnostics and the adoption rules use. Derived from the evidence.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public string Ownership => AttachmentEvidence.Of(this).LifecycleOwner switch
    {
        LifecycleOwners.BellTower => "managed",
        LifecycleOwners.SharedBackend => "shared-runtime",
        LifecycleOwners.AgentProcess => "observed",
        _ => "unverified"
    };
}
