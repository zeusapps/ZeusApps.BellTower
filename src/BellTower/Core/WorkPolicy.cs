namespace BellTower.Core;

// Normalized provider-neutral evidence that a conversation worked on an OpenSpec change.
// Offset is the history record position (-1 for live hook observations).
public sealed record WorkEvidence(string Change, string Root, string Source, bool Weak, DateTimeOffset At, long Offset = -1);

// One policy for both providers. Adapters only translate native tool calls into WorkEvidence.
public static class WorkPolicy
{
    // Applies evidence to an identity. Weak evidence only fills an empty association; strong evidence
    // replaces weak or older strong work. History never overrides newer live work and older history
    // never overrides newer history, so replay order and chunk order do not change the outcome.
    public static bool Apply(SessionIdentity identity, WorkEvidence evidence)
    {
        var history = evidence.Offset >= 0;
        if (evidence.Weak)
        {
            if (identity.PinnedChange is not null || identity.ActiveWork is not null)
            {
                return false;
            }
        }
        else if (identity.ActiveWork is not null && !identity.WorkWeak)
        {
            if (identity.ActiveWork == evidence.Change && identity.SelectionRoot == evidence.Root && !history)
            {
                // Repeated work on the same change only refreshes the receipt time.
                if (identity.SelectionAt is { } known && known >= evidence.At)
                {
                    return false;
                }
            }
            else if (history)
            {
                var newer = identity.HistoryWorkOffset >= 0 ? evidence.Offset > identity.HistoryWorkOffset &&
                    (identity.SelectionAt is null || evidence.At >= identity.SelectionAt) : identity.SelectionAt is null || evidence.At > identity.SelectionAt;
                if (!newer || identity.ActiveWork == evidence.Change && identity.SelectionRoot == evidence.Root && identity.HistoryWorkOffset >= 0)
                {
                    return false;
                }
            }
            // Live evidence has already been ordered causally by the observer, so a later arrival
            // that wins that ordering replaces earlier work regardless of receipt time.
        }

        identity.ActiveWork = evidence.Change;
        identity.WorkWeak = evidence.Weak;
        identity.WorkSource = evidence.Source;
        identity.SelectionRoot = evidence.Root;
        identity.SelectionAt = evidence.At;
        identity.HistoryWorkOffset = history ? evidence.Offset : -1;
        return true;
    }

    // The single place that clears work evidence: a transcript restart discards the work derived from the old one.
    public static void Clear(SessionIdentity identity)
    {
        identity.ActiveWork = null;
        identity.WorkSource = null;
        identity.WorkWeak = false;
        identity.HistoryWorkOffset = -1;
        identity.SelectionAt = null;
        identity.SelectionRoot = null;
    }
}
