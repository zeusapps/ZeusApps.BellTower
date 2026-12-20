Ledger format: 1

# Ledger: share-state-file-reads

PM-owned ledger. Only the PM writes it. The rules for each section, including what the PM may rewrite, are in the ledger format, `docs/ledger.md` in the kit.

## Now

- Updated (UTC): 2026-12-20 21:01
- Stage: 5. Accept; merged and released in 0.2.2; only the installed check (task 2.2) is open
- Target: `main`, released as 0.2.2
- Waiting for the user: the installed check of task 2.2 on 0.2.2, with live Claude Code and Codex status lines (a specialist cannot run it: Safety)
- Next: record the user's result for 2.2, then close and ask for the archive

## Current orchestrator

- Client / version: Claude Code 2.1.353
- Session identity: 1e24691a-781d-413b-9e4e-281c54d8494a
- Since (UTC): 2026-12-20
- Previous owner: none

## User decisions

| Date (UTC) | Decision | Effect |
| --- | --- | --- |
| 2026-12-20 | Push `share-state-file-reads` (b14dc14) | Pushed; Validate passed |
| 2026-12-20 | One follow-up round for ANALYSIS-001 (with its duplicate QA-002), ANALYSIS-002 and the snapshot-read catch; defer QA-001 as a known limitation | Task 1.3 and design decision 3 added; the limitation is in the design's risks |
| 2026-12-20 | Release 0.2.2 now (recorded in `release-0-2-2`) | Task 2.2 runs on the released 0.2.2 build |

## Runs

| Run | Role | Client / model | Override reason | Scope | Base | Started (UTC) | Ended (UTC) | Outcome | Outputs | Reserved IDs |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-1 | developer | Claude Code / role default | none: role default | 1.1, 1.2, 2.1; worktree D:/Code/ZeusApps.BellTower-state-reads, branch share-state-file-reads, baseline a80b157; before: files=0 diff=e3b0c44298fc; handoff: head=a80b157 files=3 diff=232a3689f802 untracked=0 | not recorded | not recorded | not recorded | partial | none | none |
| DEV-2 | developer (continuation of DEV-1) | Claude Code / role default | none: role default | 1.1 writer (design decision 1a), 2.1; target before diff=232a3689f802; handoff: head=a80b157 files=3 diff=b53f4eb613c7 untracked=0 (orchestrator re-ran: matches) | not recorded | not recorded | not recorded | handed off | none | none |
| QA-1 | qa | Claude Code / role default | none: role default | 1.1, 1.2, 2.1; target head=a80b157 baseline=a80b157 files=3 diff=b53f4eb613c7 untracked=0 | not recorded | not recorded | not recorded | handed off | reports/qa-001.md | QA-001 to QA-019 (001–002 used) |
| DEV-3 | developer (continuation of DEV-2) | Claude Code / role default | none: role default | 1.3 (ANALYSIS-001, ANALYSIS-002, snapshot-read catch), 2.1; target before diff=b53f4eb613c7; handoff (8 paths): head=a80b157 files=8 diff=d705655ee12f untracked=0 (orchestrator re-ran: matches) | not recorded | not recorded | not recorded | handed off | none | none |
| QA-2 | qa | Claude Code / role default | none: role default | recheck of ANALYSIS-001, ANALYSIS-002 and task 1.3, plus regression; target diff=d705655ee12f (8 paths) | not recorded | not recorded | not recorded | handed off | reports/qa-002.md | QA-020 to QA-029 (none used) |
| ANALYSIS-2 | code-analyzer | Claude Code / role default | none: role default | recheck of ANALYSIS-001, ANALYSIS-002; same target as QA-2 | not recorded | not recorded | not recorded | handed off | reports/analysis-002.md | ANALYSIS-020 to ANALYSIS-029 (none used) |
| ANALYSIS-1 | code-analyzer | Claude Code / role default (claude-opus-5-5) | none: role default | 1.1, 1.2; same target as QA-1 | not recorded | not recorded | not recorded | handed off | reports/analysis-001.md | ANALYSIS-001 to ANALYSIS-019 (001–002 used) |

## Findings

Open 0 · deferred 1 · verified 2 · dismissed 0 · duplicate 1

| ID | Source | Task / requirement | Severity | Blocking | Status | Owner | Verified by |
| --- | --- | --- | --- | --- | --- | --- | --- |
| QA-001 | reports/qa-001.md | 1.1, design decision 1a | suggestion | no | deferred | orchestrator | none |
| QA-002 | reports/qa-001.md | 1.1 | suggestion | no | duplicate | orchestrator | none |
| ANALYSIS-001 | reports/analysis-001.md | 1.1, 1.3 | suggestion | no | verified | orchestrator | reports/analysis-002.md, reports/qa-002.md (diff=d705655ee12f) |
| ANALYSIS-002 | reports/analysis-001.md | 1.3 | suggestion | no | verified | orchestrator | reports/analysis-002.md, reports/qa-002.md (diff=d705655ee12f) |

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
# Findings: share-state-file-reads

Orchestrator-owned ledger.

## Current orchestrator

- Client / version: Claude Code 2.1.353
- Session identity: 1e24691a-781d-413b-9e4e-281c54d8494a
- Since (UTC): 2026-12-20
- Previous owner: none

## Assignments and reservations

| Assignment | Role / owner | Client / model | Model override rationale | Task IDs / target | Report / evidence paths | Reserved new finding IDs | State |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-1 | developer | Claude Code / role default | none: role default | 1.1, 1.2, 2.1; worktree D:/Code/ZeusApps.BellTower-state-reads, branch share-state-file-reads, baseline a80b157; before: files=0 diff=e3b0c44298fc; handoff: head=a80b157 files=3 diff=232a3689f802 untracked=0 | none | none | returned (blocked: the 1.1 test fails, because `File.Move` overwrite fails while any handle to the target is open; 1.2 done; build passed; full suite 2002 of 2010, the new test plus 7 load timeouts outside the diff that passed in isolation; format clean) |
| DEV-2 | developer (continuation of DEV-1) | Claude Code / role default | none: role default | 1.1 writer (design decision 1a), 2.1; target before diff=232a3689f802; handoff: head=a80b157 files=3 diff=b53f4eb613c7 untracked=0 (orchestrator re-ran: matches) | none | none | returned (done: new test passes, and fails with the old `File.Move` writer; build passed; full suite 2010 of 2010; format clean) |
| QA-1 | qa | Claude Code / role default | none: role default | 1.1, 1.2, 2.1; target head=a80b157 baseline=a80b157 files=3 diff=b53f4eb613c7 untracked=0 | reports/qa-001.md | QA-001 to QA-019 (001–002 used) | returned (done: build passed, full suite 2010 of 2010, format and hygiene passed, new test fails with the old writer; identity unchanged before and after) |
| DEV-3 | developer (continuation of DEV-2) | Claude Code / role default | none: role default | 1.3 (ANALYSIS-001, ANALYSIS-002, snapshot-read catch), 2.1; target before diff=b53f4eb613c7; handoff (8 paths): head=a80b157 files=8 diff=d705655ee12f untracked=0 (orchestrator re-ran: matches) | none | none | returned (done: coexistence test fails with the old `File.ReadAllText` reader; build passed; full suite 2006 of 2010, 4 process-timing failures that passed in isolation; format clean) |
| QA-2 | qa | Claude Code / role default | none: role default | recheck of ANALYSIS-001, ANALYSIS-002 and task 1.3, plus regression; target diff=d705655ee12f (8 paths) | reports/qa-002.md | QA-020 to QA-029 (none used) | returned (done: ANALYSIS-001 and ANALYSIS-002 confirmed; build passed; full suite 2008 of 2010, 2 `PrelaunchPresentationTests` timing failures outside the diff that passed in isolation; independent mutation check: the coexistence test fails with the old reader; format and hygiene passed; identity unchanged) |
| ANALYSIS-2 | code-analyzer | Claude Code / role default | none: role default | recheck of ANALYSIS-001, ANALYSIS-002; same target as QA-2 | reports/analysis-002.md | ANALYSIS-020 to ANALYSIS-029 (none used) | returned (done: ANALYSIS-001 and ANALYSIS-002 fixed, no new findings; targeted tests 86 of 86; identity unchanged) |
| ANALYSIS-1 | code-analyzer | Claude Code / role default (claude-opus-5-5) | none: role default | 1.1, 1.2; same target as QA-1 | reports/analysis-001.md | ANALYSIS-001 to ANALYSIS-019 (001–002 used) | returned (done: build, targeted tests 20 of 20 and format passed; identity unchanged) |

## User decisions

- 2026-12-20: Run one follow-up round for ANALYSIS-001 (with its duplicate QA-002), ANALYSIS-002 and the snapshot-read catch. Defer QA-001 as a known limitation. Added as task 1.3 and design decision 3, and the limitation was recorded in the design's risks.

## Summary

| ID | Source | Task / requirement | Severity | Blocking | Status | Owner | Latest verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| QA-001 | reports/qa-001.md | 1.1, design decision 1a | suggestion | no | deferred (known limitation in design.md) | orchestrator | none |
| QA-002 | reports/qa-001.md | 1.1 | suggestion | no | duplicate of ANALYSIS-001 | orchestrator | none |
| ANALYSIS-001 | reports/analysis-001.md | 1.1, 1.3 | suggestion | no | verified | orchestrator | reports/analysis-002.md, reports/qa-002.md (diff=d705655ee12f) |
| ANALYSIS-002 | reports/analysis-001.md | 1.3 | suggestion | no | verified | orchestrator | reports/analysis-002.md, reports/qa-002.md (diff=d705655ee12f) |

### History

- 2026-12-20: The change runs in its own worktree (branch `share-state-file-reads` from main a80b157), because other sessions switch branches in the main checkout.
- 2026-12-20 (design correction, DEV-1 probe): `File.Move(..., overwrite: true)` fails with `UnauthorizedAccessException` while any handle to the target is open, whatever the handle's share mode. `File.Replace` succeeds while the reader shares `ReadWrite | Delete`. The orchestrator added design decision 1a (replace when the target exists) and updated the proposal and task 1.1. The spec's behavior is unchanged, so this needs no user decision. The developer's probe also showed that the hook ingress reader, which already shared delete, could trigger the same tray failure.
- QA-001 (2026-12-20): `File.Replace` throws on a symlinked target, where `File.Move` replaced the link with a regular file. That affects setup writes to symlinked provider settings or profiles. The user's provider settings and PowerShell profiles were checked and are regular files, so under the severity gate this is deferred, with no fix round. Failing loudly is arguably better than silently replacing a dotfile link. Follow-up: add a known-limitation line to the design. Reconsider if symlinked settings are ever used.
- QA-002 (2026-12-20): the stale `VsCodeNavigator.ReadRegistration` comment. Duplicate of ANALYSIS-001.
- ANALYSIS-001 (2026-12-20): `VsCodeNavigator.ReadRegistration` existed only because `AtomicFile.Read` did not share delete. Its comment is now false. Replacing it with `AtomicFile.Read` and pointing the existing coexistence test at `AtomicFile.Read` would give the reader-sharing change a regression test, which it lacks today. Recommended to the user for a fix round.
- ANALYSIS-002 (2026-12-20): the doctor readers `ConfirmationEvidence.Read` and `CaptureHealthReporter.Lag` still use `File.ReadAllText` on files the tray rewrites, so while doctor runs they can fail a replace. Not a regression. Two one-line switches. Recommended to the user for the same fix round.
- Analyzer open question (2026-12-20, hypothesis, not probed): a reader opening the snapshot during `File.Replace` might get access denied. `IdentityPresentationStore.Read` catches `IOException` but not `UnauthorizedAccessException`, and `statusline` has no outer catch. The orchestrator proposes adding `UnauthorizedAccessException` to that catch in the same round, which matches `HookOutput`. Then the status line falls back to Git instead of failing one render.
- 2026-12-20 (fix round 1 of 2): DEV-3 fixed ANALYSIS-001 and ANALYSIS-002 and added the snapshot-read catch. ANALYSIS-2 and QA-2 independently confirmed them on diff=d705655ee12f. QA-2 also confirmed by a mutation check that the coexistence test fails with the old `File.ReadAllText` reader. Both marked verified. The process-timing failures in the full-suite runs (`PrelaunchPresentationTests`, `ConsoleTitleProcessTests`, one VS Code activation case) were outside the diff or unrelated to the changed reader, and they passed in isolation. They are judged existing timing flakiness. The commit's Validate run is the gating check.

## Completion assessment

- Current QA / analysis reports: reports/qa-001.md and reports/analysis-001.md (diff=b53f4eb613c7, tasks 1.1, 1.2), and reports/qa-002.md and reports/analysis-002.md (diff=d705655ee12f, task 1.3 and regression).
- Required acceptance: tasks 1.1, 1.2, 1.3 and 2.1 are satisfied with fixture and test evidence. Task 2.2 (installed check with live Claude Code and Codex status lines) has not been performed.
- Findings: 0 blocking. ANALYSIS-001 and ANALYSIS-002 are verified, QA-002 is a duplicate, and QA-001 is deferred as a known limitation.
- Nonblocking follow-ups: QA-001 (symlinked target), recorded in design.md risks.
- Evidence gaps / provider restrictions: none claimed. The live race is unverified until task 2.2.
- Commit: b14dc14 on branch share-state-file-reads, pushed with the user's approval on 2026-12-20. Validate run 50606802891 passed on b14dc14.
- OpenSpec task reconciliation: 1.1, 1.2, 1.3 and 2.1 are done. 2.2 remains.
````
