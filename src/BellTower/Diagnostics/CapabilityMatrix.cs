
namespace BellTower.Diagnostics;

// Per-surface Claude Code / Codex capability status for doctor. One row per surface and provider, with a short reason; the evidence
// (versions, fixtures, probes, limitations) lives only in docs/compatibility.md, whose matrix has a row of the same surface name.
// State is one of:
//   supported   implemented with automated coverage for this provider
//   unverified  not proven either way; never a claim of restriction
//   restricted  a proven, version-scoped provider restriction; the doc row holds its proof, fallback and regression coverage (AGENTS.md)
//   unfinished  not built yet by a named decision; never a claim of restriction
// A provider that has no such mode or surface has no row for it (the doc row says why).
public static class CapabilityMatrix
{
    public const string Supported = "supported";
    public const string Unverified = "unverified";
    public const string Restricted = "restricted";
    public const string Unfinished = "unfinished";

    public const string ClaudeVersion = "Claude Code 2.1.306 (Agent SDK 0.3.309)";
    public const string CodexVersion = "Codex 0.164.0";

    private static CapabilityRow[] Pair(string surface, string state, string claude, string codex) =>
        [new(surface, "claude", state, claude), new(surface, "codex", state, codex)];

    private static CapabilityRow[] Same(string surface, string state, string reason) => Pair(surface, state, reason, reason);

    private static CapabilityRow Claude(string surface, string state, string reason) => new(surface, "claude", state, reason);

    private static CapabilityRow Codex(string surface, string state, string reason) => new(surface, "codex", state, reason);

    public static IReadOnlyList<CapabilityRow> Rows { get; } =
    [
        .. Pair("Hook capture and lifecycle events", Supported,
            "shared capture protocol; setup proves the hook command through Git Bash before changing settings",
            "shared capture protocol; the generated Windows PowerShell or Cmd form is proven in tested environments"),
        .. Same("Work evidence from successful edits", Supported, "edit and patch hooks through the shared classifier"),
        .. Same("Work evidence from literal shell create commands", Supported, "shell hooks through the bounded shell grammar"),
        Claude("Work evidence from workflow-skill invocation", Supported, "Skill tool hook with a literal change argument"),
        Codex("Work evidence from workflow-skill invocation", Unverified, $"no dedicated skill hook in {CodexVersion} and no probe of explicit or implicit invocation"),
        .. Same("History recovery of work (bounded, incremental)", Supported, "tool call and result pairs from fixtures; no live transcript captured"),
        Claude("History recovery of the native title", Supported, "custom-title record, read from a disposable transcript probe"),
        Codex("History recovery of the native title", Unverified, $"the title is not persisted in the rollout in {CodexVersion}; read only through a runtime"),
        Claude("Native chat-name write (managed ownership)", Supported, "hook sessionTitle, sync hooks (~46 ms/prompt), at prompts; re-apply setup on old installs; none on first prompt after tray restart; 2.1.332 headless, min 2.1.152"),
        Codex("Native chat-name write (managed ownership)", Supported, "owned runtime and shared-backend observer; direct and remote sessions have no access"),
        Claude("Native-name read, ownership and pause", Supported, "a custom-title Bell Tower did not recently publish pauses writes until Use Bell Tower name"),
        Codex("Native-name read, ownership and pause", Supported, "a name set outside Bell Tower pauses writes until Use Bell Tower name"),
        Claude("Cleared conversation: carried-over native name", Supported, "custom-title records before the first user message are released, not a user title; replaced once, also by a fallback name; renaming to exactly that name is ignored"),
        Codex("Cleared conversation: carried-over native name", Unverified, $"same shared rule through the runtime read before the first prompt; whether {CodexVersion} carries a name over on clear or new is source-inspected only, no native trial"),
        Codex("Native name and runtime status: Codex owned runtime", Supported, "authenticated loopback runtime Bell Tower started"),
        Codex("Native name and runtime status: Codex shared backend", Supported, "non-owning observer of the existing backend of the resolved Codex home"),
        Claude("Native name and runtime status: direct clients", Unverified, "treated as direct; the native title is read from the transcript and written through the hook title"),
        Codex("Native name and runtime status: direct clients", Unverified, "a --no-daemon or remote client exposes no runtime Bell Tower reaches"),
        Codex("Native name and runtime status: shared conversations not yet reached", Unfinished, "another app-server shape is recognized only with a Codex client as direct parent"),
        Codex("Native name and runtime status: refused shared threads and backends", Unverified, "fork or delegated threads and an elevated backend are refused"),
        Codex("Observer read content handling", Supported, "an observer read keeps only the thread id, name and work status flags"),
        .. Same("Transcript read content handling", Supported, "the history reader keeps only the verified title, work association and call ids"),
        .. Same("Fork, clear and resume", Supported, "a fork is a new conversation; clear and resume use the shared derived-state reset"),
        Claude("Presentation: badge, tab title, chip, speech", Supported, "bundled status line badge; tab, chip and speech from the shared record"),
        Codex("Presentation: badge, tab title, chip, speech", Supported, "native footer thread-name and git-branch fields; tab, chip and speech from the shared record"),
        .. Same("Checkout resolution and controls", Supported, "user pin, verified hook cwd, work mapping, launch directory; attach, clear, color and reset"),
        .. Same("Color and reset", Supported, "shared allocation and rename --color or --reset"),
        .. Same("Terminal navigation: adopted direct sessions (plain claude, codex --no-daemon)", Supported, "window or tab in Windows Terminal, registered terminal in VS Code; live trial open"),
        .. Same("Title and color: adopted direct sessions (plain claude, codex --no-daemon)", Supported, "behind the tray setting, from the first accepted hook; exit restores the prior title"),
        Codex("Plain default codex (shared backend): tracking, alerts, name sync and permission status", Supported, "hook tracking, alerts, name sync and waitingOnApproval status as an observer"),
        Codex("Plain default codex (shared backend): navigation, title and color", Unfinished, "no verified agent process or shell; decided out of scope on 2026-11-13"),
        .. Same("Human-wait confirmation (permission versus automatic approval)", Supported, "a provisional request is confirmed by the provider's own signal with a five-second grace"),
        .. Same("Human-wait confirmation without an owning runtime", Supported, "confirmed from the transcript the hook names; live trial open"),
        .. Same("Question-tool approval flows", Supported, "question waits confirmed by the question tool's own events, never as a permission wait"),
        .. Same("Hook start of a stopped tray", Supported, "child of the desktop shell, once per interval, no second route; Exit suppresses it for the sign-in"),
        .. Same("Setup, configuration, diagnostics and tray controls", Supported, "identical commands and controls for both providers"),
        .. Same("Notification volume", Supported, "shared level for both providers; loudness matched to the measured Windows volume curve (approximate on other curves); maintainer-verified audibly and live, incl. mixed sessions"),
        Claude("Explicit native name as an identity title tier", Supported, "custom-title records are the explicit native title tier"),
        Codex("Explicit native name as an identity title tier", Unfinished, "a name set outside Bell Tower is read only for owned runtimes and a shared backend"),
        .. Same("Hook image after an update or a switch", Supported, "hook commands name one stable ingress file that every update and switch replaces"),
        .. Same("Conversation whose first hook cannot identify the agent process", Supported, "one stable placeholder attachment, upgraded by a later hook that proves the process"),
        .. Same("Release acceptance scope not run in the installed harness", Unverified, "descoped by user decision 2026-11-26; covered by the unit suite"),
        .. Same("Live checks (tasks 4.1, 4.2, 6.1 to 6.4)", Unverified, "closed by user decision 2026-11-27 as covered by the maintainer's own testing"),
        .. Same("Publisher-signed updates", Supported, "signed since 0.2.0; verified before the descriptor is read; update --from and use stay unsigned"),
    ];
}
