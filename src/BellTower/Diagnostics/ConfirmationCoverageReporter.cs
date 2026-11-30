using BellTower.Core;
using BellTower.IO;
using BellTower.Providers;
using BellTower.Sessions;

namespace BellTower.Diagnostics;

// Honest human-wait confirmation coverage for doctor: what is configured, what was observed, what is unavailable. A
// provisional or unverified approval request is never reported as a confirmed human wait, and elapsed hook time never
// substitutes for a signal.
public sealed class ConfirmationCoverageReporter(DataPaths paths)
{
    public const string Policy = "approval requests are provisional and never alert alone; a supported human-wait signal confirms them, and without one an unverified chip shows after 15 seconds with no sound";

    public object Report()
    {
        var sessions = Sessions();
        return new
        {
            Policy,
            Claude = ClaudeReport(sessions),
            Codex = CodexReport(sessions)
        };
    }

    private object ClaudeReport(IReadOnlyList<SessionState> sessions)
    {
        var observed = ConfirmationEvidence.Read(paths, "claude");
        var active = sessions.Where(session => session.Provider == "claude" && !session.Ended).ToList();
        var identities = new IdentityStore(paths);
        var declines = DeclineEvidenceRecord.Read(paths);
        return new
        {
            // The decline adapter counterpart of the Codex transcript counters: the rejected tool result is read from the transcript (no hook exists).
            Decline = new
            {
                Signal = "transcript tool_result user-rejected, read from the end of the hook-named transcript (Claude Code fires no hook for a decline)",
                SessionsWithKnownTranscript = active.Count(session => identities.Get(session.Key, session.Directory).TranscriptPath is not null),
                DeclinesPublished = declines.DeclinesPublished,
                LastReadFailure = declines.LastFailure ?? "none"
            },
            Signal = ConfirmationEvidence.ClaudeSignal + " hook (PermissionRequest is the provisional precursor)",
            Configured = "setup registers PermissionRequest and Notification(permission_prompt) hooks; doctor does not read the user's settings",
            Observed = observed is null ? "not observed in this data directory" : $"last seen {observed.At:O}; permission modes seen: {(observed.Modes.Count == 0 ? "none reported" : string.Join(", ", observed.Modes))}",
            KnownUnavailable = $"unavailable when the permission-prompt hooks are disabled (for example {ClaudeConfirmationSignal.DisablingSetting}); the request then shows only the unverified chip",
            ActiveSessions = active.Count,
            SessionsWithoutObservedPrompt = active.Count(session => !session.PromptObserved),
            Status = observed is null ? "configured, not yet observed: requests stay provisional until a prompt arrives" : "observed",
            Waits = Count(sessions, "claude")
        };
    }

    private object CodexReport(IReadOnlyList<SessionState> sessions)
    {
        var observed = ConfirmationEvidence.Read(paths, "codex");
        var active = sessions.Where(session => session.Provider == "codex" && !session.Ended).ToList();
        // The one selection rule the permission pump uses: an owned runtime or a verified shared backend counts as a status source.
        var opener = new CodexRuntimeOpener(paths);
        var verifiable = active.Count(session => opener.Select(session) is not null);
        // A session without a runtime has evidence only when the transcript its hooks named produced a turn record now: the same bounded
        // read the permission pump makes. A missing, unreadable, drifted or out-of-window transcript is not counted as covered.
        var identities = new IdentityStore(paths);
        var transcript = active.Count(session => opener.Select(session) is null &&
            CodexApprovalEvidence.HumanMustDecide(TranscriptTail.Read(identities.Get(session.Key, session.Directory).TranscriptPath), session.TurnId) is not null);
        return new
        {
            Signal = ConfirmationEvidence.CodexSignal,
            Configured = "managed local sessions and verified shared backends supply the status",
            Observed = observed is null ? "not observed in this data directory" : $"last verified {observed.At:O}",
            ActiveSessions = active.Count,
            WithVerifiableRuntime = verifiable,
            WithTranscriptEvidence = transcript,
            TranscriptSignal = ConfirmationEvidence.CodexTranscriptSignal + " (bounded read of the end of the hook-named transcript)",
            UnavailableWithoutRuntime = active.Count - verifiable - transcript,
            Status = active.Count - verifiable - transcript > 0
                ? "unavailable for sessions with no verified owning runtime or verified shared backend and no readable transcript: the request shows only the unverified \"possibly waiting for approval\" chip"
                : observed is null ? "configured, not yet observed" : "observed",
            Waits = Count(sessions, "codex")
        };
    }

    private static object Count(IReadOnlyList<SessionState> sessions, string provider)
    {
        var waits = sessions.Where(session => session.Provider == provider && !session.Ended)
            .SelectMany(session => session.Waits).Where(wait => wait.Reason == AttentionReason.Permission).ToList();
        return new
        {
            Confirmed = waits.Count(wait => wait.Confirmation == HumanConfirmation.Confirmed),
            Provisional = waits.Count(wait => wait.Confirmation == HumanConfirmation.Provisional),
            Ambiguous = waits.Count(wait => wait.Ambiguous)
        };
    }

    private IReadOnlyList<SessionState> Sessions()
    {
        try
        {
            return [.. new StateStore(paths).Read().Sessions.Values];
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            return [];
        }
    }
}
