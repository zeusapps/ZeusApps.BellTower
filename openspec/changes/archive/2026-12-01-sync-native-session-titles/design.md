# Design

## Context

See [proposal.md](proposal.md) for motivation and [the delta spec](specs/session-identity/spec.md) for required behavior.

Current state:

- **Codex** native names are written by the tray: `NativeNamePump` → `CodexNameService.Sync` computes `SessionPresentation.CodexName(identity.Name, working, process)`. It checks `NativeNamePolicy.Conflict` against the live name and writes with `thread/name/set`, recording intent first (`RecordIntent`) and confirming after (`Confirm`). Every resolved name is pushed, including the directory fallback.
- **Claude** native titles are only read. `IdentityHistoryReader` reads `custom-title` records from the transcript tail on every tray refresh (`TrayApplication.RefreshOverview`). It already ignores names for which `NativeNamePolicy.Ours` is true, which is reserved for this change. `NativeNameControl.SetEnabled` refuses Claude, and `NativeNamePolicy.StatusFor` always reports the "unfinished" status for Claude.
- **Hook ingress** (`src/BellTower.Ingress/Program.cs`) is a separate small executable. It writes a capture envelope to the spool for the tray and always prints `{}` ("this boundary never emits provider decisions"). It has no channel to the tray other than files.
- **The tray publishes** a per-session presentation snapshot (`IdentityPresentationStore`, `presentations/<hash(key)>.json`). It is rewritten on change or on a 15 s heartbeat, and readers reject it after 30 s. It already carries a `Provenance` (`manual`, `native-user`, `pinned-change`, work source, `fallback`).
- **Claude Code 2.1.332** documents `hookSpecificOutput.sessionTitle` for `SessionStart` (`startup`, `resume`, `fork`; "same effect as `/rename`") and for `UserPromptSubmit`. Bell Tower already registers both hooks.

## Goals / Non-Goals

**Goals:**

- One desired-name rule and one ownership/pause policy for both providers; only the write adapter differs.
- The Claude write adds no IPC, runtime dependency, or measurable prompt latency beyond one small file read.

**Non-Goals:**

- Closing the Claude last-turn gap (accepted limitation; no SDK, no transcript append after `SessionEnd`).
- Codex name provenance for unmanaged sessions (existing separate follow-up). A Codex-generated name still blocks the first write until the user takes ownership.
- Renaming forks at `SessionStart` with `source = fork`: a fork has a new session id with no snapshot yet, so it receives its title at its first prompt.
- Reverting names Bell Tower already pushed (for example a Codex chat still named after the project directory).

## Decisions

### 1. Claude transport: hook `sessionTitle`, not the Agent SDK

Ingress prints `{"hookSpecificOutput":{"hookEventName":"<event>","sessionTitle":"<name>"}}` for Claude `SessionStart` with source `startup` or `resume`, and for `UserPromptSubmit`. It prints only when a name is available. All other events, Codex, and every failure keep printing `{}`.

- Why: Claude Code applies the title in-process, exactly like `/rename`, so the running client refreshes it. That needs no Node runtime (~90 MB), no SDK, and no outside write to a transcript a live client is appending to.
- Alternatives: SDK `renameSession` (rejected: runtime size, unproven live refresh, concurrent file writer). Typing `/rename` into the terminal (rejected earlier as unsafe). Appending `custom-title` ourselves (rejected: no direct transcript writes).
- The "never emits provider decisions" rule is narrowed, not dropped. A session title is presentation, not a permission or blocking decision, and ingress still never emits `decision`, `reason`, context or payloads.
- **Synchronous registration for these two events (added 2026-11-30 after the live check).** Claude Code ignores everything but `additionalContext` and `systemMessage` from an `async: true` hook (hooks docs, "How async hooks execute"). Setup therefore registers the Claude `SessionStart` and `UserPromptSubmit` hooks without `async`. All other Claude events and all Codex hooks stay as they are. `doctor` reports an async registration of either event as out of date, so an existing installation is noticed and corrected by the normal explicit setup step.
  - Cost: the installed ingress measured about 46 ms per synchronous run (7 runs: 94, 47, 46, 78, 46, 46, 46 ms), added to each prompt submission. The existing 3 s hook timeout bounds the worst case. On timeout or error the prompt proceeds without a title.
  - Alternative: keep the hooks async and deliver the title some other way (rejected: no async output field sets the title).
  - Known limitation: the first prompt after a tray restart (for example, a version switch) gets no title, because the restarted tray only re-learns a running session from that prompt's own hook. The next prompt carries the title.

### 2. Ingress reads a tray-published name; the tray stays the only policy owner

The presentation snapshot gains one field, `NativeName` (string or null). The tray sets it to the desired native name when synchronization applies, otherwise null. Ingress derives the session key from `provider` and `session_id`, reads the snapshot with the existing staleness check, and emits `NativeName` when non-null.

- Why: ingress must not wait for the tray. One atomic file read is enough. All policy (desired name, pause, ownership) stays in the tray and is shared with Codex. The existing 30 s staleness rule means a stopped tray yields no title instead of an outdated one.
- The snapshot version stays 1. The field is optional and readers that do not know it ignore it.
- Alternative: compute the name inside ingress (rejected: it duplicates policy in a second executable and needs identity, Git and history state there).

### 3. One desired-name rule for both providers

`SessionPresentation.NativeName(identity, working, process)` (the existing `CodexName` formatting with worktree and branch suffix) returns null when either holds:

- the resolved name's provenance is fallback (directory, branch or ticket) or `native-user`;
- synchronization is disabled for the session.

Codex `Sync` skips the write when it is null. The tray snapshot publishes it for Claude.

- Why: a project-directory name is identical for every session in a repository and makes `/resume` worse. A native user title must not be echoed back.
- Consequence (accepted in the proposal): a Codex session without a change keeps its current native name, so its footer no longer shows the project name.

### 4. Ownership: recognize recently published names

`NativeNamePolicy` keeps a bounded list of the last few names published for a session (`NativeRecentNames`, at most 4) in addition to `NativeLastName` and `NativePendingName`. `Ours` checks all of them.

- For Claude, the tray records intent when it publishes a non-null `NativeName` in the snapshot, before any hook can read it. The history reader then treats a matching `custom-title` as ours and calls `Confirm`. A non-matching one becomes `NativeTitle` (the existing user-title tier) and `Pause`s the session.
- Why a short list: a Claude title lands only when a hook runs. If the change switches from A to B after a hook emitted A but before the tray read A's record back, a single pending slot would misread A as a user rename and pause wrongly.
- Known limitation: a `/rename` to exactly a name Bell Tower published recently counts as ours. That is harmless, because the title is already what the user wants. It is documented, not coded around.
- First evaluation keeps the shipped rule (`Conflict` with no prior name and a non-empty current name → paused). For Claude, "current" is the latest `custom-title` that is not ours. Generated `ai-title` records never count, so Claude sessions are not blocked by generated titles.

### 5. Controls and status are provider-neutral

`NativeNameControl.SetEnabled` accepts Claude. **Use Bell Tower name** for Claude also takes ownership (as for Codex). `StatusFor` returns the stored status for both. Claude statuses:

- `pending: applies at the next prompt` after intent is recorded;
- `synchronized` once the record is read back as ours;
- `paused: …`, `disabled`, as for Codex.

The tray menu items and `bell-tower native-sync` stop refusing Claude.

### 6. Confirmation when no `custom-title` record appears

If the probe (task 1) shows that a hook-set title is not persisted as a `custom-title` record, Bell Tower cannot read its own write back. In that case, the tray confirms at publication time and detects a `/rename` only from records that do exist. The probe result decides which branch is implemented. Both fit the spec unchanged.

## Risks / Trade-offs

- [Hook latency on every prompt] → One small file read in an executable that already reads the process table; no network, lock or tray wait. Errors print `{}`.
- [Older Claude Code without `sessionTitle`] → The probe establishes the minimum version. An older client ignores the unknown field (to verify), so the risk is "no title", not a failure. The capability matrix states the version.
- [Title lands one prompt late, or never after a last-turn selection] → Accepted and documented. Resume applies it at `SessionStart`, which helps the next time, but not the `/resume` picker before then.
- [Claude terminal title disabled by Bell Tower's opt-in setup] → `sessionTitle` still names the session for `/resume` and the prompt bar. Bell Tower's own terminal title behavior is unchanged.
- [Codex footer loses the project name] → Accepted product decision. Chips, overview and Bell Tower's terminal title still show it.
- [Snapshot written by an older tray] → Field absent means null, so no title is emitted.

## Migration Plan

No data migration. Existing identities default to `NativeSyncEnabled = true`. Claude sessions with an existing native user title start paused through the first-evaluation rule. Sessions are restarted after an update, so no rollback path is added.

## Open Questions

- Does Codex 0.172.0 list the thread name in its `/resume` picker? This affects only documentation and the capability matrix wording (probe task).
