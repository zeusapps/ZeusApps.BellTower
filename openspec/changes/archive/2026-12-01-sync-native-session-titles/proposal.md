# Proposal

## Why

It is hard to find an earlier Claude Code session in `/resume` to ask follow-up questions after it was closed, because Bell Tower knows the change each session worked on but never writes that name into Claude Code's own session title. Codex already receives the Bell Tower name, but it also receives the project-directory fallback. That name is identical for every session in a repository and crowds the Codex `/resume` list. The Claude Code hook contract now offers `hookSpecificOutput.sessionTitle` on `SessionStart` and `UserPromptSubmit` ("same effect as `/rename`"). That removes the bundled Node runtime and Agent SDK that blocked the [predecessor research](README.md).

## What Changes

- **Claude Code native title write.** The hook ingress returns `hookSpecificOutput.sessionTitle` on `SessionStart` (sources `startup`, `resume`) and `UserPromptSubmit`. The value is a title the tray publishes for that session, and Claude Code applies it in-process, as `/rename` would. No Node runtime, SDK, transcript edit or terminal input is used.
- **Shared push rule for both clients.** Bell Tower pushes a native name only when the session's name comes from a Bell Tower manual name or a change association, never from the directory, branch or ticket fallback and never back over a native user title. **BREAKING (behavior):** Codex no longer receives the project-directory fallback. A Codex session without a change keeps whatever native name it has, so its footer no longer shows the project name.
- **Shared ownership and pause.** The ownership and pause policy that ships for Codex is extended to Claude Code. A Claude `custom-title` record that Bell Tower published is recognized as its own. A different one (a `/rename`) pauses writes for that session and stays the native user title. **Use name in native chat** / **Use Bell Tower name** resumes and **Pause native names** stops writes for both clients. `bell-tower native-sync` accepts Claude sessions.
- **On by default** for both clients, for new and existing sessions. A session that already has a native title set outside Bell Tower starts paused.
- **Honest timing.** A Claude title lands at session start or resume, or at the user's next prompt. If a change is first selected in a session's last reply, the title never lands, so that session appears in `/resume` under Claude's generated title (accepted limitation). Codex continues to update immediately through its runtime.
- **Probes** of Claude Code 2.1.332 establish live refresh (prompt bar, terminal title, `/resume`), whether the hook title is stored as a `custom-title` record, and the minimum supported version. A probe of Codex 0.172.0 establishes whether the thread name is listed in its `/resume` picker.
- Documentation, the capability matrix and diagnostics move Claude native-title write from "unfinished" to the verified state and record the timing limitation.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `session-identity`: adds the shared native chat-name synchronization requirement for both clients (push rule, Claude hook transport and timing, ownership recognition, pause and controls, default and fallback).

## Impact

- `src/BellTower.Ingress/Program.cs` stops always printing `{}`. For Claude `SessionStart`/`UserPromptSubmit`, it prints only a `sessionTitle` read from a fresh tray snapshot. Any failure or stale snapshot still yields `{}` and never blocks the prompt.
- `IdentityPresentation` / `IdentityPresentationStore` (tray-published snapshot gains the desired native name), `NativeNamePolicy`, `NativeNameControl`, `NativeNamePump` / `CodexNameService` (shared desired-name rule), `IdentityHistoryReader` / `HistoryState` (recognize Bell Tower's own `custom-title` records), `SessionCatalog`, CLI `native-sync`, tray menu enablement.
- `CapabilityMatrix.cs`, `docs/compatibility.md`, `docs/session-titles.md`, `docs/session-identity.md`.
- No new runtime dependency. No change to Claude or Codex hook registration; `SessionStart` and `UserPromptSubmit` are already installed.
