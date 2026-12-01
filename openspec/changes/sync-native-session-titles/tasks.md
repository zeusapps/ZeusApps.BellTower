# Tasks

## 1. Provider probes

- [x] 1.1 Probe Claude Code 2.1.332 with a disposable project-local `SessionStart` and `UserPromptSubmit` hook that prints `sessionTitle`, using one short headless run in an isolated scratch directory. Record whether the transcript gains a `custom-title` record with the emitted value, and record it as evidence in `evidence/probe-claude-session-title.md`. The result selects design decision 6's branch.
- [x] 1.2 Determine the minimum Claude Code version that documents or honors `sessionTitle` for both hooks (changelog or docs), and whether an unknown field is ignored by older clients. Record it in the same evidence file.
- [x] 1.3 Check whether Codex 0.172.0 lists the thread name in its `/resume` picker (sources or an isolated trial). Record it in `evidence/probe-codex-resume-name.md`.

## 2. Shared policy

- [x] 2.1 Add the shared desired-name rule (design decision 3): null for fallback or `native-user` provenance or disabled sync, otherwise the existing worktree/branch formatted name. Verify with one provider theory covering change, manual, fallback and native-user cases.
- [x] 2.2 Extend `NativeNamePolicy` with the bounded recent-names list used by `Ours` (decision 4). Verify that a test switching A→B before A is read back does not pause, and a different name does pause.
- [x] 2.3 Make `NativeNameControl.SetEnabled`, Use Bell Tower name and `StatusFor` provider-neutral (decision 5). Verify with a provider theory that resume and pause act on both clients and that Claude status shows pending/synchronized/paused.

## 3. Codex adapter

- [x] 3.1 Make `CodexNameService.Sync` use the shared rule and skip the write when it is null. Verify with a test that a fallback-named Codex session issues no `thread/name/set`, while a change-named one still does.

## 4. Claude adapter

- [x] 4.1 Add the optional `NativeName` field to the presentation snapshot. The tray publishes it for Claude sessions and records intent before publication. Verify with a test that the snapshot carries the name for a change-associated Claude session and null for a fallback one, and that an older snapshot without the field reads as null.
- [x] 4.2 Ingress: for Claude `SessionStart` (`startup`/`resume`) and `UserPromptSubmit`, print `hookSpecificOutput.sessionTitle` from a fresh snapshot, and print `{}` otherwise, for Codex, and on any error or stale snapshot. Verify with ingress process tests for emit, stale, missing and Codex cases.
- [x] 4.3 History reader: treat a `custom-title` that is ours as confirmation (`Confirm`), and a foreign one as a native user title that pauses sync, following the probe's branch from 1.1. Verify with a test for each case.
- [x] 4.4 Setup: register the Claude `SessionStart` and `UserPromptSubmit` hooks synchronously (no `async`), leave the other Claude events and Codex unchanged, and make `doctor` report an async registration of either event as out of date (design decision 1). Verify with one setup test for the written registration and one for the doctor status, and confirm that a setup preview of an existing async installation shows the change.

## 5. Surfaces and documentation

- [x] 5.1 Enable the tray menu items and `bell-tower native-sync` for Claude sessions. Verify with a CLI test that Claude no longer gets the "unfinished" refusal.
- [x] 5.2 Update `CapabilityMatrix.cs`, `docs/compatibility.md`, `docs/session-titles.md` and `docs/session-identity.md`: Claude native write is supported through hooks with the minimum version, the next-prompt timing and the last-turn limitation are documented, no fallback push happens for either client, the recent-name `/rename` limitation is noted, and the Codex footer consequence is stated. Verify the capability matrix test and doc consistency.
- [x] 5.3 Document the synchronous registration and its measured per-prompt cost, the setup re-apply needed by existing installations, and the first-prompt-after-tray-restart limitation in `docs/compatibility.md`, `docs/session-titles.md` and the capability matrix row. Verify doc consistency.

## 6. Acceptance

- [x] 6.1 Run the full test suite and the release build. Verify they pass.
- [x] 6.2 Live check on the installed dev build (user-observed): a Claude Code session and a Codex session on different changes each show their change name in the native title and in `/resume`, and a Claude `/rename` pauses sync and **Use Bell Tower name** resumes it. Record the outcome. A missing observation stays unverified.
  - Outcome (2026-12-01, user-observed on 0.1.9061 dev 79f2817 after `setup --clients claude --apply`): Claude and Codex sessions on different changes showed their change names in the native title and `/resume`; Claude `/rename` paused sync and **Use Bell Tower name** resumed it. Passed.
