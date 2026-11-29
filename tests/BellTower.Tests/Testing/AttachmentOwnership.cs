using BellTower.Core;

namespace BellTower.Tests.Testing;

internal static class AttachmentOwnership
{
    /// <summary>The attachment as a capture of the given ownership label would describe it: the lifecycle owner lives in the evidence.</summary>
    public static Attachment Owned(this Attachment attachment, string ownership) => attachment with
    {
        Evidence = new AttachmentEvidence { Generation = attachment.Process, LifecycleOwner = AttachmentEvidence.LifecycleFor(ownership, attachment.Process is not null) }
    };
}
