using BellTower.Core;
using BellTower.IO;

namespace BellTower.Providers;

/// <summary>
/// The adoption step both ingestion paths share (the tray's capture consumer and <c>bell-tower event</c>): promotion of a provisional
/// capture, the placeholder rule for a capture with no agent process, adoption under the attachment lock, and the identity step. Neither
/// path carries its own binding or classification logic; the session reducer applies the result.
/// </summary>
internal static class CaptureAdoption
{
    /// <param name="Attachment">The adopted attachment record (a placeholder, a proven shared backend or a direct attachment).</param>
    /// <param name="Launch">The capture is a direct Bell Tower launch that kept its identity, so its name, change and palette may be applied.</param>
    /// <param name="Placeholder">The attachment is a placeholder: no agent process and not a proven shared backend.</param>
    /// <param name="Supersedes">For a direct attachment, the conversation's placeholder record it may replace in a session bound to it.</param>
    internal sealed record Adopted(Attachment Attachment, bool Launch, bool Placeholder, string? Supersedes, string? Name, string? Change);

    /// <param name="dedicated">The producer's direct flag. A promoted provisional capture is direct as well.</param>
    /// <param name="name">The launch name the producer carried, which a promoted candidate's own text replaces.</param>
    internal static Adopted Adopt(AttachmentStore attachments, Attachment wire, bool dedicated, string? name, string? change, string sessionId,
        DateTimeOffset observedAt, bool resume)
    {
        var promoted = NativeAdoption.Promote(wire);
        var captured = promoted?.Attachment ?? wire;
        var direct = dedicated || promoted is not null;
        // A capture that cannot identify its agent process stands for its conversation under one stable identifier, whichever producer
        // wrote it (a random per-hook identifier, an inherited launch identifier or the shared form all become the same placeholder).
        if (NativeAdoption.IsPlaceholder(captured))
        {
            captured = NativeAdoption.AsPlaceholder(captured, sessionId);
            direct = false;
        }
        var attachment = attachments.Adopt(captured with { Ownership = direct ? captured.Ownership : "shared-runtime" }, observedAt, resume, sessionId);
        // A client re-identified from inherited launch metadata (or failed closed to the shared runtime) keeps none of the launch's identity.
        var launch = direct && attachment.Id == captured.Id && !NativeAdoption.IsPlaceholder(attachment);
        var placeholder = NativeAdoption.IsPlaceholder(attachment);
        string? supersedes = null;
        if (attachment.Process is not null)
        {
            var candidate = NativeAdoption.SharedId(attachment.Provider, sessionId);
            if (attachments.Get(candidate) is { } record && NativeAdoption.IsPlaceholder(record))
            {
                supersedes = candidate;
            }
        }
        return new(attachment, launch, placeholder, supersedes, launch ? promoted?.Name ?? name : null, launch ? promoted?.Change ?? change : null);
    }

    /// <summary>The observation as the reducer needs it: bound to the adopted attachment and marked with its classification.</summary>
    internal static Observation Mark(Observation observation, Adopted adopted) => observation with
    {
        AttachmentId = adopted.Attachment.Id,
        Placeholder = adopted.Placeholder,
        SupersedesAttachmentId = adopted.Supersedes
    };

    /// <summary>
    /// Creates the conversation's identity if needed (a placeholder creates it without launch values and marks it pending) and, for a
    /// direct capture that may supersede a placeholder, completes the one-time upgrade: a Bell Tower launch applies its name, change and
    /// palette under the identity lock, a plain direct attachment only clears the pending mark.
    /// </summary>
    internal static void Identify(IdentityStore identities, Observation observation, Adopted adopted, Func<Palette?> consumeLaunchPalette)
    {
        var name = IdentityText.Optional(adopted.Name);
        var change = IdentityText.Optional(adopted.Change);
        Func<Palette?>? palette = adopted.Launch ? consumeLaunchPalette : null;
        identities.Get(observation.Key, observation.Directory, name, change, launchPalette: palette, placeholder: adopted.Placeholder);
        if (adopted.Supersedes is not null)
        {
            identities.ApplyLaunchAtUpgrade(observation.Key, observation.Directory, name, change, palette);
        }
    }
}
