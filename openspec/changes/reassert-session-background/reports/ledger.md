Ledger format: 1

# Ledger: reassert-session-background

PM-owned ledger. Only the PM writes it. The rules for each section, including what the PM may rewrite, are in the ledger format, `docs/ledger.md` in the kit.

## Now

- Updated (UTC): 2026-12-20 21:09
- Stage: 5. Accept; the code is merged (8ae4f08, Validate passed) and released in 0.2.2; only the installed check, task 3.2, is open
- Target: `main`, released as 0.2.2
- Waiting for the user: the rest of task 3.2 on 0.2.2, in the user's own sessions (a specialist cannot run it: Safety). Passed on 2026-12-19: Windows Terminal with Claude Code. Still to do: Windows Terminal with Codex; VS Code with each provider where available; the exit reset and `title-restored`; saving Terminal's settings unchanged while a tab is colored. Then make the settings-reload wording in `docs/compatibility.md` match the result
- Next: record the user's results for 3.2 and the `docs/compatibility.md` edit, then close and ask for the archive. The `reports/findings.md` that tasks.md and design.md name is now the "Before format 1" section of this ledger (its 2026-12-19 investigation is there)

## Current orchestrator

- Client / version: Claude Code 2.1.353
- Session identity: 8981f462-4453-48f5-81cf-3146a5d67771
- Since (UTC): 2026-12-19
- Previous owner: Claude Code 2.1.339, session 5a73de78-c23d-4b9d-a837-3507964b4b40 (paused 2026-12-08 at the usage limit, inactive since 2026-12-09; the user continued the change in this session)

## User decisions

| Date (UTC) | Decision | Effect |
| --- | --- | --- |
| 2026-12-19 | Narrow the restore diagnostic to give-backs made by the tray; a managed launch's own exit reset is not logged | Spec, design, proposal and tasks 1.3 and 2.1 revised; the code is logged whenever at least one shell was given back |
| 2026-12-19 | Pin the .NET SDK 10.0.116 in a standalone maintenance commit, and push it | 933b8cf pushed; Validate passed |
| 2026-12-19 | Fix ANALYSIS-021 (the docs wording of task 2.1) | DEV-4; verified by ANALYSIS-4 |
| 2026-12-19 | Task 3.2 stays open with one case verified | The installed check continues on a later build |
| 2026-12-20 | Release 0.2.2 now (recorded in `release-0-2-2`) | Task 3.2 runs on the released 0.2.2 build |

## Runs

| Run | Role | Client / model | Override reason | Scope | Base | Started (UTC) | Ended (UTC) | Outcome | Outputs | Reserved IDs |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-1 | developer | Claude Code / role default | none: role default | 1.1, 1.2, 1.3, 2.1, 3.1; baseline bb0fd68 | not recorded | not recorded | not recorded | partial | none | none |
| QA-1 | qa | Claude Code / role default | none: role default | DEV-1 handoff | not recorded | not recorded | not recorded | stopped: PM | reports/qa-001.md | QA-001 to QA-019 |
| ANALYSIS-1 | code-analyzer | Claude Code / role default | none: role default | DEV-1 handoff | not recorded | not recorded | not recorded | stopped: PM | reports/analysis-001.md | ANALYSIS-001 to ANALYSIS-019 |
| DEV-2 | developer | Claude Code / role default | none: role default | 1.3 (partial-restore logging), 2.1 (narrowed restore wording); target before: head=bb0fd68 baseline=bb0fd68 files=4 diff=fd3bf2bebcb7; handoff: head=bb0fd68 baseline=bb0fd68 files=4 diff=63763086b40e untracked=0 | not recorded | not recorded | not recorded | partial | none | none |
| DEV-3 | developer | Claude Code / role default | none: role default | SDK pin 10.0.115 to 10.0.116 and lock files (standalone maintenance commit, approved by the user 2026-12-19); worktree D:/Code/ZeusApps.BellTower-sdk, branch bump-dotnet-sdk-10.0.116 from main bb0fd68; handoff (paths global.json docs/compatibility.md src tests tools): head=bb0fd68 baseline=bb0fd68 files=9 diff=75382a841c5e untracked=0 | not recorded | not recorded | not recorded | partial | none | none |
| DEV-4 | developer | Claude Code / role default | none: role default | ANALYSIS-021 (task 2.1 docs wording, approved by the user 2026-12-19); target before: diff=63763086b40e; handoff: head=bb0fd68 baseline=bb0fd68 files=4 diff=15816806a4b5 untracked=0 | not recorded | not recorded | not recorded | handed off | none | none |
| QA-3 | qa | Claude Code / role default | none: role default | DEV-3 handoff (SDK pin, light config review); identity diff=75382a841c5e before and after | not recorded | not recorded | not recorded | handed off | reports/qa-003.md | QA-040 to QA-049 (040 used) |
| ANALYSIS-3 | code-analyzer | Claude Code / developer-QA cost-efficient default (sonnet) | config-only target, override allowed by the workflow's model-selection rule | DEV-3 handoff (SDK pin, light config review); identity diff=75382a841c5e before and after | not recorded | not recorded | not recorded | handed off | reports/analysis-003.md | ANALYSIS-040 to ANALYSIS-049 (040 used) |
| QA-2 | qa | Claude Code / role default | none: role default | tasks 1.1–1.3, 2.1, 3.1 and recheck of ANALYSIS-021; target head=18e3d1f baseline=18e3d1f files=4 diff=3136089a1421 untracked=0 (identical before and after) | not recorded | not recorded | not recorded | partial | reports/qa-002.md | QA-020 to QA-039 (020 used) |
| DEV-5 | developer | Claude Code / role default | none: role default | QA-020 (task 1.2 test gap); target before diff=3136089a1421; handoff: head=18e3d1f baseline=18e3d1f files=4 diff=4d0b5729c2ba untracked=0 | not recorded | not recorded | not recorded | handed off | none | none |
| QA-4 | qa | Claude Code / role default | none: role default | recheck of QA-020 plus class regression; target diff=4d0b5729c2ba (identical before and after) | not recorded | not recorded | not recorded | handed off | reports/qa-004.md | QA-050 to QA-059 (none used) |
| ANALYSIS-4 | code-analyzer | Claude Code / developer-QA cost-efficient default (sonnet) | docs-only recheck, override allowed by the workflow's model-selection rule | recheck of ANALYSIS-021; same target as QA-2, identity unchanged before and after | not recorded | not recorded | not recorded | handed off | reports/analysis-004.md | ANALYSIS-050 to ANALYSIS-059 (none used) |
| ANALYSIS-2 | code-analyzer | Claude Code 2.1.353 / role default (claude-opus-5-5) | none: role default | DEV-2 handoff (tasks 1.1–1.3, 2.1); identity diff=63763086b40e before and after | not recorded | not recorded | not recorded | handed off | reports/analysis-002.md | ANALYSIS-020 to ANALYSIS-039 (020–023 used) |

## Findings

Open 0 · deferred 3 · verified 2 · dismissed 1 · duplicate 1

| ID | Source | Task / requirement | Severity | Blocking | Status | Owner | Verified by |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ANALYSIS-020 | reports/analysis-002.md | 1.1 | suggestion | no | deferred | orchestrator | none |
| ANALYSIS-022 | reports/analysis-002.md | design decision 4 | suggestion | no | deferred | orchestrator | none |
| ANALYSIS-023 | reports/analysis-002.md | none (code outside this change) | suggestion | no | deferred | orchestrator | none |
| QA-020 | reports/qa-002.md | 1.2 | warning | yes (task 1.2 acceptance) | verified | orchestrator | reports/qa-004.md (diff=4d0b5729c2ba) |
| ANALYSIS-021 | reports/analysis-002.md | 2.1 | suggestion | no | verified | orchestrator | reports/analysis-004.md (diff=3136089a1421) |
| QA-040 | reports/qa-003.md | SDK pin (DEV-3) | suggestion | no | duplicate | orchestrator | none |
| ANALYSIS-040 | reports/analysis-003.md | SDK pin (DEV-3) | suggestion | no | dismissed | orchestrator | none |

## History

### 2026-12-20 21:01 · Moved to Crew's ledger format

- `crew migrate` (change `adopt-crew`, Build 3) wrote this ledger from the older `findings.md`; the old text is kept word for word under "Before format 1". The PM filled the Now block and the User decisions from it. The change's next session runs under Crew.

## Follow-ups

| ID | What | Moved to |
| --- | --- | --- |
| <deferred finding ID> | <what is left> | <where it went> |

## Completion

- Current reports: <relative links and the target they cover>
- Acceptance: <satisfied or remaining criteria, with evidence>
- Findings: <counts by state; all findings accounted for>
- Gaps not verified: <exact system or client, operation, and the proof or fallback; unverified otherwise>
- Commit: <SHA and branch, or not yet committed> and its CI run: <result or not run>
- OpenSpec tasks: <verified tasks and remaining work>

## Before format 1

The older ledger and handoff, word for word. The PM reads them to fill the Now block and the User decisions.

### findings.md

````markdown
# Findings: reassert-session-background

Orchestrator-owned ledger.

## Current orchestrator

- Client / version: Claude Code 2.1.353
- Session identity: 8981f462-4453-48f5-81cf-3146a5d67771
- Since (UTC): 2026-12-19
- Previous owner: Claude Code 2.1.339, session 5a73de78-c23d-4b9d-a837-3507964b4b40 (paused 2026-12-08 at the usage limit, inactive since 2026-12-09; the user continued the change in this session)

## Assignments and reservations

| Assignment | Role / owner | Client / model | Model override rationale | Task IDs / target | Report / evidence paths | Reserved new finding IDs | State |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-1 | developer | Claude Code / role default | none: role default | 1.1, 1.2, 1.3, 2.1, 3.1; baseline bb0fd68 | none | none | returned (partial) |
| QA-1 | qa | Claude Code / role default | none: role default | DEV-1 handoff | reports/qa-001.md | QA-001 to QA-019 | cancelled: never started, target superseded by DEV-2; allocation retired |
| ANALYSIS-1 | code-analyzer | Claude Code / role default | none: role default | DEV-1 handoff | reports/analysis-001.md | ANALYSIS-001 to ANALYSIS-019 | cancelled: never started, target superseded by DEV-2; allocation retired |
| DEV-2 | developer | Claude Code / role default | none: role default | 1.3 (partial-restore logging), 2.1 (narrowed restore wording); target before: head=bb0fd68 baseline=bb0fd68 files=4 diff=fd3bf2bebcb7; handoff: head=bb0fd68 baseline=bb0fd68 files=4 diff=63763086b40e untracked=0 | none | none | returned (partial: build and tests ran only in a scratch copy without `.git`, because `global.json` pins SDK 10.0.115 with roll-forward disabled and only 10.0.116 is installed; targeted class 18 of 18 passed; full suite 2004 of 2009, 5 failures git-dependent script tests caused by the copy) |
| DEV-3 | developer | Claude Code / role default | none: role default | SDK pin 10.0.115 to 10.0.116 and lock files (standalone maintenance commit, approved by the user 2026-12-19); worktree D:/Code/ZeusApps.BellTower-sdk, branch bump-dotnet-sdk-10.0.116 from main bb0fd68; handoff (paths global.json docs/compatibility.md src tests tools): head=bb0fd68 baseline=bb0fd68 files=9 diff=75382a841c5e untracked=0 | none | none | returned (partial: global.json, 7 lock files, SDK row; locked restore, Release build and format passed; full suite twice: 5 then 4 failures, a different set each run, in process, console, git and switch tests; not investigated) |
| DEV-4 | developer | Claude Code / role default | none: role default | ANALYSIS-021 (task 2.1 docs wording, approved by the user 2026-12-19); target before: diff=63763086b40e; handoff: head=bb0fd68 baseline=bb0fd68 files=4 diff=15816806a4b5 untracked=0 | none | none | returned (done: docs/session-identity.md only; compatibility.md checked, already accurate) |
| QA-3 | qa | Claude Code / role default | none: role default | DEV-3 handoff (SDK pin, light config review); identity diff=75382a841c5e before and after | reports/qa-003.md | QA-040 to QA-049 (040 used) | returned (done: locked restore and build passed; the named tests passed in isolation, 14 of 14; full suite 2002 of 2003, one real-console title test failed that passed in isolation; no toolchain errors) |
| ANALYSIS-3 | code-analyzer | Claude Code / developer-QA cost-efficient default (sonnet) | config-only target, override allowed by the workflow's model-selection rule | DEV-3 handoff (SDK pin, light config review); identity diff=75382a841c5e before and after | reports/analysis-003.md | ANALYSIS-040 to ANALYSIS-049 (040 used) | returned (done, no defects) |
| QA-2 | qa | Claude Code / role default | none: role default | tasks 1.1–1.3, 2.1, 3.1 and recheck of ANALYSIS-021; target head=18e3d1f baseline=18e3d1f files=4 diff=3136089a1421 untracked=0 (identical before and after) | reports/qa-002.md | QA-020 to QA-039 (020 used) | returned (partial: build passed, class 18 of 18, full suite 2002 of 2003 with one known real-console flake outside the diff that passed in isolation, format and hygiene passed; ANALYSIS-021 confirmed; QA-020 raised) |
| DEV-5 | developer | Claude Code / role default | none: role default | QA-020 (task 1.2 test gap); target before diff=3136089a1421; handoff: head=18e3d1f baseline=18e3d1f files=4 diff=4d0b5729c2ba untracked=0 | none | none | returned (done: test file only; build passed, class 18 of 18, format clean) |
| QA-4 | qa | Claude Code / role default | none: role default | recheck of QA-020 plus class regression; target diff=4d0b5729c2ba (identical before and after) | reports/qa-004.md | QA-050 to QA-059 (none used) | returned (done: QA-020 resolved; build passed, class 18 of 18; no leftover child process) |
| ANALYSIS-4 | code-analyzer | Claude Code / developer-QA cost-efficient default (sonnet) | docs-only recheck, override allowed by the workflow's model-selection rule | recheck of ANALYSIS-021; same target as QA-2, identity unchanged before and after | reports/analysis-004.md | ANALYSIS-050 to ANALYSIS-059 (none used) | returned (done: ANALYSIS-021 resolved, no new findings) |
| ANALYSIS-2 | code-analyzer | Claude Code 2.1.353 / role default (claude-opus-5-5) | none: role default | DEV-2 handoff (tasks 1.1–1.3, 2.1); identity diff=63763086b40e before and after | reports/analysis-002.md | ANALYSIS-020 to ANALYSIS-039 (020–023 used) | returned (done; static only, no build because of the SDK pin) |

## User decisions

- 2026-12-19: Narrow the restore diagnostic to give-backs made by the tray. A managed launch's own exit reset in `BellTower.psm1` is not logged. Spec, design, proposal and tasks 1.3 and 2.1 were revised to match. The revision also folds in the partial-restore gap noted on 2026-12-08: the code is logged whenever at least one shell was given back.

## Summary

| ID | Source | Task / requirement | Severity | Blocking | Status | Owner | Latest verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| QA-020 | reports/qa-002.md | 1.2 | warning | yes (task 1.2 acceptance) | verified | orchestrator | reports/qa-004.md (diff=4d0b5729c2ba) |
| ANALYSIS-020 | reports/analysis-002.md | 1.1 | suggestion | no | deferred | orchestrator | none |
| ANALYSIS-021 | reports/analysis-002.md | 2.1 | suggestion | no | verified | orchestrator | reports/analysis-004.md (diff=3136089a1421) |
| ANALYSIS-022 | reports/analysis-002.md | design decision 4 | suggestion | no | deferred | orchestrator | none |
| QA-040 | reports/qa-003.md | SDK pin (DEV-3) | suggestion | no | duplicate of ANALYSIS-040 | orchestrator | none |
| ANALYSIS-040 | reports/analysis-003.md | SDK pin (DEV-3) | suggestion | no | dismissed | orchestrator | none |
| ANALYSIS-023 | reports/analysis-002.md | none (code outside this change) | suggestion | no | deferred | orchestrator | none |


### History

- ANALYSIS-020 (2026-12-19): the reassertion clears `Successful` twice, so one `due` condition would do the same job. Under the severity gate this is a suggestion with no behavior impact, so it is deferred with no fix round. Reconsider it if the pump is touched again.
- ANALYSIS-021 (2026-12-19): the new bullet in `docs/session-identity.md` says the rewrite runs "while native title and color presentation is on", but managed launches are rewritten whatever that setting is. The analyzer rated it a suggestion. It is a factual error in user docs and costs one line, so the orchestrator recommended fixing it in this change. The user approved the fix on 2026-12-19, and it was assigned to DEV-4 (target diff=15816806a4b5, which is diff=3136089a1421 after the SDK pin merge). ANALYSIS-4 independently confirmed the fix against `NativePresentation`, `ManagedTitle` and `BellTower.psm1`, and found the compatibility lines consistent. Verified.
- ANALYSIS-022 (2026-12-19, hypothesis, not measured): after a tray start, every rewrite falls in the same refresh, so design decision 4 ("spread out naturally") is inaccurate. The average rate is unchanged and no code is needed. Deferred: correct the design wording if the user agrees, and observe it optionally during task 3.2.
- ANALYSIS-023 (2026-12-19, existed before this change): Windows Terminal's `RepairTitle` path does an uncached `sync-title --session` that the reassertion now duplicates. Deferred to a separate change.
- ANALYSIS-040 (2026-12-19): three lock files (Tests, FieldAcceptance, Smoke) change only their project-reference floors from 0.1.9 to 0.2.1. These locks were stale against `Directory.Build.props` 0.2.1, so the refresh is accurate but not caused by the SDK. Dismissed: keep the accurate locks, and the pin commit message names them.
- QA-040 (2026-12-19): the same stale project-reference lock refresh as ANALYSIS-040. Duplicate of ANALYSIS-040.
- SDK pin commit (2026-12-19): 933b8cf `Pin .NET SDK 10.0.116` on branch `bump-dotnet-sdk-10.0.116`, pushed with the user's approval. Validate run 50546102302 passed on 933b8cf. Merged into local main as 18e3d1f (not pushed), and fast-forwarded into `reassert-session-background` with the uncommitted change work stashed and restored unchanged. The pin worktree and local branch were removed. Local full-suite failures varied from run to run: 5, 4 and then 1 (real-console process, git and update-switch tests), all passing in isolation with no toolchain error. They are judged pre-existing timing flakiness, not the SDK; this is an inference, with no A/B against 10.0.115.
- QA-020 (2026-12-19): `SimultaneousProvidersAreRewrittenEachWithTheirOwnPresentation` gives both sessions one shell and never asserts each rewrite's shell or palette against its own session, so task 1.2's acceptance is only partly met. The product code is correct by inspection. The gap is in a fast unit test, which states the acceptance explicitly, and the fix is clear, so it goes directly to fix round 1 (DEV-5) under the severity gate. DEV-5 gave the Codex session a distinct live shell and asserted each rewrite's shell and palette against its own session. QA-4 independently confirmed it (verified, fix round 1 of 2).
- Task 3.1 (2026-12-19, QA-2): the full suite failed 1 of 2003, `ConsoleTitleProcessTests.HelperChangesOnlyADisposablePrivateConsoleAndRejectsDetachedAttachments(claude, background: True)`. It is outside the diff and passed in isolation. It is the same failure QA-3 saw on main with the SDK pin. The orchestrator accepts it as a known flake that existed before this change. The change commit's Validate run is the gating check.
- QA-2 checked the setting-off and unqualified scenarios by source inspection only (the resolver returns null before the reassertion block). That is accepted, with no added test.
- Analyzer note for QA (not a finding): the test `Register` gives every session the same shell, so the mixed-provider test cannot detect a write that lands in another session's shell (task 1.2). QA-2 will judge it.

## Orchestrator notes (paused 2026-12-08, usage limit)

- DEV-1 identity: head=bb0fd68 baseline=bb0fd68 files=4 diff=fd3bf2bebcb7 (src/BellTower, tests/BellTower.Tests, docs/session-identity.md, docs/compatibility.md). Uncommitted. Tasks 1.1, 1.2, 1.3 and 2.1 implemented, not reviewed.
- Open, next developer step: on a partly failed restore the pump logs no `title-restored` for the shells it did give back, although the spec requires a code each time. Smallest fix: log when the pump's existing `restored` array is non-empty instead of when `done` is true. It also counts records dropped for dead shells, as the current code does.
- Open, user decision: a managed launch resets its own colors on exit in `BellTower.psm1`, and managed writes store no restore record, so that reset is never logged. The spec wording covers it. Options: narrow the spec to resets made by the tray (orchestrator's recommendation: the reset happens only when the user exits), or log it from the wrapper's `detach` call. The new text in docs/session-identity.md ("Whenever Bell Tower itself gives a session's presentation back") must match the choice.
- Open, task 3.1: the full run had 2007 passed, 1 failed: `ReminderPlaybackTests.ActualWindowsSourceDuringMixedToneCancelsStaleReminderSpeechAndKeepsOrdinaryTone`, `TimeoutException` at line 255. This change does not touch that code. The line waits 3 s of real time for expected success, a pattern the archived `fix-intermittent-ci-tests` sweep did not list for this file. Cause not investigated, not rerun.
- Remaining after that: QA-1, ANALYSIS-1, commit, push and Validate (needs user authorization), and the installed check in task 3.2.

## Live investigation (2026-12-19, orchestrator, read-only)

The user reported that one, then all, of three live Claude Code sessions in a single Windows Terminal window (1.24.12741.0) lost their background while they kept running. No code was changed. The DEV-1 working tree above was left as it was.

Evidence from the installed build and the default data directory (read only):
- Bell Tower did not cause it. All three live attachments resolved to a palette, and each had a `shell-title-restore` record with `colored: true`. A successful give-back deletes that record, and the pump would color a session again if it was ever unpresented. `bell-tower.log` showed no `title-unavailable` or `title-restore-unavailable` from 21:00 UTC onward. The pump's last write for the newest session was at 21:13:09 UTC. It held `Successful == desired`, so the installed build never wrote it again: the gap this change closes.
- The likely external trigger for the loss in every tab was a background Microsoft Store servicing burst. According to `Microsoft-Windows-AppXDeploymentServer/Operational`, it ran from 21:20 to 21:23 UTC and updated about ten packages. At 21:22:13 UTC it staged Windows Terminal 1.25.3521 and changed the family's preferred version. Registration failed at 21:22:19 and again at 21:23:03 (`0x80073D02`, Terminal running), and the Terminal process was not restarted. Terminal's `settings.json` had not changed since October, and the Windows light/dark theme did not change. The loss falls between 21:13:09 and about 21:27 UTC, so the evidence is timing only. The suspected mechanism is unverified: Terminal reloads its settings when packages change (for example app-extension fragments), and a reload reapplies profile colors over OSC 11.
- The first tab lost its color before about 21:14 UTC, and there were no Store or Terminal events between 19:21 and 21:20 UTC, so that loss is still unexplained. The reassertion fixes both losses without needing the cause.
- Out of scope: the failed write at 17:22:57 UTC (`title-unavailable`, then `title-recovered` at 17:23:12) left an orphan `*.json.<guid>.tmp` in `%LOCALAPPDATA%\ZeusApps.BellTower\shell-title-restore`. This is harmless, but worth a separate look.
- To recover now, without the fix, change the session's name or branch. A restart of the tray does not help, because the pump writes once.

Suggested additions for the next orchestrator (folded into task 3.2 below): in the installed check, save Terminal's settings unchanged while a tab is colored. If the color disappears, record the settings reload as a verified cause in `docs/compatibility.md`. Otherwise keep it as unverified.

## Completion assessment (2026-12-19)

- Implementation target: head=18e3d1f baseline=18e3d1f files=4 diff=4d0b5729c2ba untracked=0. Current reviews: QA-2 plus the QA-4 recheck, and ANALYSIS-2 plus the ANALYSIS-4 recheck. QA-4 and ANALYSIS-4 cover the only later edits (DEV-4 docs, DEV-5 test). ANALYSIS-2's coverage of the pump code carries forward, because DEV-4 and DEV-5 did not touch it.
- No blocking finding is open. ANALYSIS-020, ANALYSIS-022 and ANALYSIS-023 are deferred suggestions.
- Tasks 1.1, 1.2, 1.3 and 2.1 are complete. Task 3.1 is complete: the change commit 8ae4f08 passed Validate run 50547861742 (full suite on CI). Locally there was one known real-console flake that existed before this change. Task 3.2 (installed check) remains open and unverified.
- The hygiene search over the change root and the four implementation paths was run again after the last reports. There were no hits, apart from pattern lists in the QA reports.

## Installed check, task 3.2 (in progress, 2026-12-19)

- Build: dev 0.2.9003 from main 8530dbc, installed through `install-dev.ps1 -Action Switch` (`monitoring-restored`). Before it, dev 0.2.9002 was selected. Stable 0.2.0 is still installed for `Use`.
- Windows Terminal, Claude Code (adopted direct session): 22:44:56 UTC, an outside process attached to the tab shell's console and wrote OSC 111. The user saw the background turn to the terminal default, then saw the palette come back within the interval. Passed.
- Test note: writes from Claude Code's own tool processes, including `!` commands, did not reach the tab. Those processes have their own hidden console, so the reset has to attach to the tab shell's console, which is how an external program behaves.
- Still to do: a Codex session, exit giving `title-restored`, saving the Windows Terminal settings unchanged, VS Code if used, and the optional same-moment rewrite observation.
- `bell-tower.log` showed no `title-unavailable` or `title-restore-unavailable` after the switch, up to 22:47 UTC.
- User decision (2026-12-19): keep dev 0.2.9003 in daily use and report any problems. Task 3.2 stays open, with only the case above verified. The rest is unverified until it is observed. The release (0.2.2) and the archive come later.
````
