# Findings: fix-intermittent-ci-tests

Orchestrator-owned ledger.

## Current orchestrator

- Client / version: Claude Code 2.1.339
- Session identity: 5a73de78-c23d-4b9d-a837-3507964b4b40
- Since (UTC): 2026-12-08T19:34Z
- Previous owner: none

## Assignments and reservations

| Assignment | Role / owner | Client / model | Model override rationale | Task IDs / target | Report / evidence paths | Reserved new finding IDs | State |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-1 | developer | Claude Code / claude-sonnet-5-5 | none: role default | 1.1, 1.2, 1.3, 2.1, 3.1 (docs and local checks); baseline 78206bf | evidence/investigation-001.md | none | returned (partial): 1.1, 1.2, 2.1 implemented; 1.3 awaits a user decision |
| DEV-2 | developer | Claude Code / claude-sonnet-5-5 | none: role default | 1.3 (user decision: injectable budget, default 3 s), 3.1 docs; on top of DEV-1 | evidence/investigation-001.md | none | returned (done) |
| QA-1 | qa | Claude Code / claude-sonnet-5-5 | none: role default | DEV-2 handoff | reports/qa-001.md | QA-001 to QA-019 | returned |
| ANALYSIS-1 | code-analyzer | Claude Code / claude-opus-5-5 | none: role default | DEV-2 handoff | reports/analysis-001.md | ANALYSIS-001 to ANALYSIS-019 | returned; report saved by the orchestrator (write refused) |
| DEV-3 | developer | Claude Code / claude-sonnet-5-5 | none: role default | fix cycle 1: ANALYSIS-001, ANALYSIS-002; tests only | evidence/investigation-001.md | none | returned (done) |
| QA-2 | qa | Claude Code / claude-sonnet-5-5 | none: role default | regression on the DEV-3 handoff | reports/qa-002.md | QA-020 to QA-029 | returned |
| ANALYSIS-2 | code-analyzer | Claude Code / claude-opus-5-5 | none: role default | recheck ANALYSIS-001, ANALYSIS-002 | reports/analysis-002.md | ANALYSIS-020 to ANALYSIS-029 | returned; text saved by the orchestrator |

## Summary

| ID | Source report(s) | Task / requirement | Severity | Blocking decision | Status | Owner | Latest verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ANALYSIS-001 | [analysis-001](analysis-001.md) | 1.2 | warning | yes: the test can still fail under load, against the design goal | verified | DEV-3 | [analysis-002](analysis-002.md) |
| ANALYSIS-002 | [analysis-001](analysis-001.md) | 1.3 | warning | yes: same reason | verified | DEV-3 | [analysis-002](analysis-002.md) |
| ANALYSIS-003 | [analysis-001](analysis-001.md) | 1.3 | suggestion | no: simplification only; the user approved the constructor parameter. Reconsider when a third service needs the limit | deferred | unassigned | not applicable |
| ANALYSIS-004 | [analysis-001](analysis-001.md) | 1.3 | suggestion | no: needs a read slower than the old 3 s limit, which already failed before. Reconsider if it fails in CI | deferred | unassigned | not applicable |
| ANALYSIS-005 | [analysis-001](analysis-001.md) | 2.1 | suggestion | no: no known CI failure. DEV-3 records the limits in the investigation as checked and accepted, which task 2.1 requires | deferred | DEV-3 (record only) | recorded, [qa-002](qa-002.md) |
| QA-001 | [qa-001](qa-001.md) | 1.3 | suggestion | no: wording; the orchestrator corrected design.md, DEV-3 corrects the investigation | verified | orchestrator, DEV-3 | [qa-002](qa-002.md) |
| QA-002 | [qa-001](qa-001.md) | 1.3 | suggestion | no: stale comment next to the ANALYSIS-002 edit, corrected with it | verified | DEV-3 | [qa-002](qa-002.md) |
| QA-020 | [qa-002](qa-002.md) | 1.3 | suggestion | no: one leftover sentence in the investigation; the orchestrator corrected it | verified | orchestrator | checked by text search after the edit |

## Finding history

| Date (UTC) | IDs | From | To | Actor | Evidence / decision |
| --- | --- | --- | --- | --- | --- |
| 2026-12-08 | ANALYSIS-001, ANALYSIS-002 | reported | assigned | orchestrator | Reproduced by the analyzer with injected stalls; clear test-only fixes within scope; fix cycle 1 |
| 2026-12-08 | ANALYSIS-003, ANALYSIS-004, ANALYSIS-005 | reported | deferred | orchestrator | Severity gate; rationale in the summary |
| 2026-12-08 | QA-001, QA-002 | reported | assigned | orchestrator | Factual text corrections made along with fix cycle 1 |
| 2026-12-08 | ANALYSIS-001, ANALYSIS-002, QA-001, QA-002 | assigned | awaiting-verification | DEV-3 | Handoff identity diff=8415d6a65573. The developer called its thread-pool stall proof for ANALYSIS-002 weak, so the analyzer repeats its own probe |
| 2026-12-08 | ANALYSIS-001, ANALYSIS-002 | awaiting-verification | verified | orchestrator | analysis-002: corrected tests pass under the injected stalls, the controls fail |
| 2026-12-08 | QA-001, QA-002 | awaiting-verification | verified | orchestrator | qa-002 |
| 2026-12-08 | QA-020 | reported | verified | orchestrator | Wording-only correction in change evidence, outside the implementation identity |

## Orchestrator notes

- DEV-1 identity: head=78206bf baseline=78206bf files=5 diff=f88162453dbb untracked=0/e3b0c44298fc.
- Task 1.3, awaiting-user-decision: the only observed shared-path route to `ConnectionFailed` is the fixed 3 s caller token in `CodexNameService.Sync`. Supported by the code and by one sibling-test failure in 20 runs under saturating load; the exact CI test was not reproduced. The developer report omits one option: an optional constructor budget that defaults to 3 s, so production behavior is unchanged and the tests pass a generous budget. This is the orchestrator's recommendation; it touches product code, so the proposal's decision gate applies. QA-1 and ANALYSIS-1 wait for a stable target.
- Full suite in the main checkout: 2000 passed, 3 `SwitchProcessTests` failed. Not caused by this change: they pass in a clean worktree of 78206bf with and without the test edits, and fail there once the main checkout's leftover `src/BellTower/bin/Release/net10.0-windows/win-x64` publish output is copied in. The fixture copies the whole build output. Local build state only.
- `scripts/format.ps1 -Verify` fails in the main checkout only on LF endings in the unmodified working copy of `NativeNameCapability.cs`; it passes in the clean worktree with the test edits applied.
- User decision, 2026-12-08: task 1.3 uses the optional constructor budget with the 3 s default. Assigned as DEV-2. Production behavior does not change, so `skip_specs` stays.
- DEV-2 identity, the review target: head=78206bf baseline=78206bf files=7 diff=2d7202488ec4 untracked=0/e3b0c44298fc (tests/BellTower.Tests, docs/follow-ups.md, src/BellTower).
- DEV-3 identity, the recheck target: head=78206bf baseline=78206bf files=7 diff=8415d6a65573 untracked=0/e3b0c44298fc (same paths). The orchestrator added the ANALYSIS-005 test names to the investigation's sweep list, because analysis-001.md was not saved yet when DEV-3 looked for it.

## Completion assessment

- Current QA / analysis reports: [qa-002](qa-002.md) and [analysis-002](analysis-002.md), both on diff=8415d6a65573; unaffected coverage carries over from [qa-001](qa-001.md) and [analysis-001](analysis-001.md), because fix cycle 1 changed two test files only.
- Required acceptance: tasks 1.1, 1.2, 1.3 and 2.1 satisfied. Task 3.1 satisfied: full Release suite and format check in a clean worktree (qa-002), and the green Validate run below.
- Findings: none blocking open. ANALYSIS-001, ANALYSIS-002, QA-001, QA-002 and QA-020 verified.
- Nonblocking follow-ups: ANALYSIS-003, ANALYSIS-004 and ANALYSIS-005 deferred, with rationale in the summary.
- Evidence gaps: the exact Codex CI failure was not reproduced without an injected delay; a sibling test failed through the same path under saturating load.
- Commit: 754a1e1 on branch `fix-intermittent-ci-tests`. Validate run 48163362908 passed on attempt 1. The user authorized the push and the merge into `main` on 2026-12-08.
