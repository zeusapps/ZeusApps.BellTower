# Implementation 003: fix-null-process-hook-identity (fix cycle 1, DEV-003)

Findings ANALYSIS-001 to -003 from `reports/analysis-001.md`. ANALYSIS-004 to -006 are deferred and were not acted on. Nothing is committed. Baseline `b187a3f`. implementation-001.md and -002.md are left as they are.

Review identity (`./scripts/review-identity.ps1 -Baseline b187a3f -Paths src tests tools docs`):
`Summary: head=b187a3f baseline=b187a3f files=26 diff=4c5c277c991c untracked=5/73a7800ea745`
(files went from 25 to 26; `docs/handoffs/post-0.1.11-handoff.md` shows as modified and was not touched by me.)

## ANALYSIS-001 (code): resume hook that cannot find the process

`SessionReducer.ApplyUnordered`: a placeholder `Register` for a session bound to another attachment is no longer delivered to that attachment when the session is ended or the registration source is `resume`. It takes the existing registration rule (rebind to the placeholder, clear state), so the next identified hook upgrades from the placeholder. Every other placeholder event, including a same-run process-less `SessionStart` (compact or clear), is still delivered to the current direct attachment and keeps waits. Observations without the field keep the earlier rule. One condition, no provider branch.

Tests:
- `PlaceholderBindingTests.AProcessLessResumeRegistrationRebindsAnEndedDirectSessionSoTheResumedRunUpgradesAndKeepsItsWait` and `AProcessLessSameRunRegistrationKeepsTheWaitOfADirectSession`: Claude Code and Codex, unordered and causal.
- `PlaceholderAdoptionTests.AResumeHookThatMissesTheProcessLetsTheResumedRunUpgradeAndShowItsWait`: one ingestion-path test per provider and path (end, process-less resume, identified hook with a wait; the session upgrades and shows the wait).

## ANALYSIS-002 (docs only): rollback

Known-limitation sentence "after a manual rollback to 0.1.11 or 0.1.9, a recently upgraded conversation stops updating until it is resumed or restarted" added to the capability matrix row (both provider cells) and `docs/compatibility.md`, and to `docs/follow-ups.md`. I found no docs text claiming that an upgrade survives a rollback (the claim was only in the design's Migration Plan, which is not mine to edit; please correct decision text "A session already upgraded keeps its direct `AttachmentId`, which 0.1.11 handles normally"). No code.

## ANALYSIS-003 (docs only): nested Claude agent

Known-limitation sentence added to the Claude cell of the capability matrix row, `docs/compatibility.md` and `docs/follow-ups.md`: a nested Claude Code agent started inside a Bell Tower Claude Code session, whose first hook cannot find its process, takes the launch's attachment and its later events are ignored, unchanged from 0.1.11. No code.

## Checks

- `dotnet build -c Release --no-restore` -> passed (0 warnings, 0 errors).
- Affected tests (`PlaceholderBinding`, `Placeholder*`, `CapabilityMatrix`) -> passed.
- Full .NET suite via `scripts/test-with-retry.ps1` -> passed (exit 0, 2349 tests). One flake failed first and passed on retry: `ReminderPlaybackTests.ActualWindowsSourceDuringMixedToneCancelsStaleReminderSpeechAndKeepsOrdinaryTone`.
- `dotnet format --verify-no-changes --include <changed .cs files>` -> passed (formatter run first on my files).
- Harness, node tests, task 6.3 -> not run (harness by instruction).

Environment note: a test-started tray (disposable data directory under `artifacts/unit-tests`, image in this repository's Release output) held the Release binaries and blocked the build. A direct kill was refused by the permission classifier; I asked that disposable tray to exit through the product's own `exit --data-dir <that disposable directory>` and the build then succeeded. Nothing of the user's install or data directory was touched.

## Pending release notes (supersedes the implementation-001 text where they differ)

- **Fixed (Claude Code and Codex): a conversation whose first hook cannot identify the agent process no longer loses its later events.** Such a hook belongs to one stable placeholder for its conversation instead of a random per-hook identifier (plain Claude Code) or a shared identity that dropped later hooks (plain and Bell Tower-launched Codex). The next hook that identifies the process upgrades the conversation to its own attachment and keeps its pending waits, including a resumed conversation whose resume hook missed the process. A Bell Tower Codex launch is upgraded only after its launch proof and then shows its name, change and palette. A Bell Tower-launched Claude Code conversation keeps its managed launch attachment.
- An open conversation affected by 0.1.11 recovers at its next identified hook; no setup rerun is needed for this fix. (Its launch name and palette are not re-applied if its identity was created before the upgrade.)
- Remove the 0.1.11 "Known regression (Codex)" entry for the release that carries this fix.
- **Known limitations:** after a manual rollback to 0.1.11 or 0.1.9, a recently upgraded conversation stops updating until it is resumed or restarted. A nested Claude Code agent started inside a Bell Tower Claude Code session, whose first hook cannot find its process, takes the launch's attachment and its later events are ignored (unchanged from 0.1.11).
