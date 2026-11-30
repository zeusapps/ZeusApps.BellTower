namespace BellTower.Diagnostics;

/// <summary>
/// One capability fact for doctor: a surface (named like a row of docs/compatibility.md, where the evidence lives), a provider, a state
/// (supported, unverified, restricted or unfinished) and a one-sentence reason.
/// </summary>
public sealed record CapabilityRow(string Surface, string Provider, string State, string Reason);
