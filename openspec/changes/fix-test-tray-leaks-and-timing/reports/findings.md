# Findings: fix-test-tray-leaks-and-timing

Orchestrator-owned ledger. Reviewers write their assigned reports; developers write implementation. Preserve entries and dated history across rechecks, resumption, and archive.

## Current orchestrator

Advisory marker; resume and hand-off rules are in the [workflow](../../../../.agents/workflows/openspec-delegation.md#mixed-client-operation).

- Client / version: Claude Code 2.1.332
- Session identity: Claude Code session in worktree `ZeusApps.BellTower-worktrees/test-hygiene`
- Since (UTC): 2026-11-29T19:40:39Z
- Previous owner: none

## Assignments and reservations

| Assignment | Role / owner | Client / model | Model override rationale | Task IDs / target | Report / evidence paths | Reserved new finding IDs | State |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-1 | developer | Claude Code 2.1.332 / claude-sonnet-5-5 | none: role default | 1.1, 2.1, 3.1-3.4, 4.1, 4.2; baseline `c66c388` | `evidence/native-adoption.md`, `evidence/full-run.md` | n/a | returned: done; 2.1 path check not run; StripRenderingTests flake reported |
| QA-1 | qa | Claude Code 2.1.332 / claude-sonnet-5-5 | none: role default | all tasks; `diff=f136316865b7` files=24 | `reports/qa-001.md` | QA-001..QA-020 | returned: passed, QA-001 suggestion |
| AN-1 | code-analyzer | Claude Code 2.1.332 / claude-opus-5-5 | none: role default | all tasks; `diff=f136316865b7` files=24 | `reports/analysis-001.md` (saved by orchestrator; client refused the write) | ANALYSIS-001..ANALYSIS-020 (010-020 unused) | returned: 1 warning, 8 suggestions |

## Summary

| ID | Source report(s) | Task / requirement | Severity | Blocking decision | Status | Owner | Latest verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| QA-001 | [qa-001](qa-001.md) | 3.2 | suggestion | no: suggestion gate | deferred | unassigned | n/a |
| ANALYSIS-001 | [analysis-001](analysis-001.md) | 2.1, design decision 2 | warning | no: artifact claim only, no acceptance broken | verified | orchestrator | design.md decision 2 limitation line; `HookTrayStartTests` asserts the default environment |
| ANALYSIS-002 | [analysis-001](analysis-001.md) | 2.1 | suggestion | no: suggestion gate | deferred | unassigned | n/a |
| ANALYSIS-003 | [analysis-001](analysis-001.md) | 2.1 | suggestion | no: suggestion gate | deferred | unassigned | n/a |
| ANALYSIS-004 | [analysis-001](analysis-001.md) | 3.1 | suggestion | no: suggestion gate | deferred | unassigned | n/a |
| ANALYSIS-005 | [analysis-001](analysis-001.md) | 3.3 | suggestion | no: suggestion gate; conflicts with task 3.3 wording | awaiting-user-decision | user | n/a |
| ANALYSIS-006 | [analysis-001](analysis-001.md) | 1.1 | suggestion | no: suggestion gate | deferred | unassigned | n/a |
| ANALYSIS-007 | [analysis-001](analysis-001.md) | 1.1 | suggestion | no: suggestion gate | deferred | unassigned | n/a |
| ANALYSIS-008 | [analysis-001](analysis-001.md) | 1.1 | suggestion | no: no change recommended | deferred | unassigned | n/a |
| ANALYSIS-009 | [analysis-001](analysis-001.md) | 4.2 | suggestion | no: suggestion gate | deferred | unassigned | n/a |

## Finding details and history

### QA-001: muted AudioQueue row waits on an event set before the mute decision

- Sources and evidence: [qa-001](qa-001.md)
- Required behavior: task 3.2; the muted row proves no less than the old 100 ms sleep, so behavior coverage is unchanged.
- Triage: suggestion; no fix round under the severity gate.
- Action / assignment: none.
- Duplicate of: none
- Deferral: optional sentinel approach; reconsider if the muted row is touched again.
- User decision: not needed
- Verification: n/a

| Date (UTC) | From | To | Actor | Evidence / decision |
| --- | --- | --- | --- | --- |
| 2026-11-29 | reported | deferred | orchestrator | suggestion gate |

### ANALYSIS-001: provider-home isolation does not reach hook-started trays

- Sources and evidence: [analysis-001](analysis-001.md)
- Required behavior: design decision 2 must state what is true; no acceptance criterion requires hook-started trays to inherit the test environment (product design gives them the user's default block).
- Triage: warning on artifact honesty; corrected by the orchestrator, who owns design.md; no code change.
- Action / assignment: limitation line added to design.md decision 2.
- Duplicate of: none
- Deferral: none
- User decision: not needed
- Verification: design.md decision 2 now names the exception; `HookTrayStartTests` (`Leaks` includes `CODEX_HOME`) asserts the product behavior it describes.

| Date (UTC) | From | To | Actor | Evidence / decision |
| --- | --- | --- | --- | --- |
| 2026-11-29 | reported | verified | orchestrator | artifact corrected |

### ANALYSIS-002 to ANALYSIS-009: optional simplifications

- Sources and evidence: [analysis-001](analysis-001.md)
- Triage: suggestions; no fix round under the severity gate. ANALYSIS-008 recommends no change.
- Deferral: candidates for a small follow-up round if the user asks. ANALYSIS-007 (sweep test leaks its tray when it fails early) and ANALYSIS-009 (track the remaining load-sensitive budgets and the StripRenderingTests flake in docs/follow-ups.md) are the most useful.
- User decision: ANALYSIS-005 removes a step task 3.3 asks for, so it needs the user's choice; the others need none unless the user asks for them.

| Date (UTC) | From | To | Actor | Evidence / decision |
| --- | --- | --- | --- | --- |
| 2026-11-29 | reported | deferred (005: awaiting-user-decision) | orchestrator | suggestion gate |

## Completion assessment

- Current QA / analysis reports: [qa-001](qa-001.md), [analysis-001](analysis-001.md), both on `diff=f136316865b7` files=24
- Required acceptance: satisfied. QA's independent full Release run passed 1974/0 with 0 leftover unit-test trays; QA ran the 2.1 provider-path check (both homes inside the workspace; unscrubbed control read the real homes).
- Findings: 0 blocking; ANALYSIS-001 verified (artifact); QA-001 and ANALYSIS-002..004, 006..009 deferred; ANALYSIS-005 awaiting user decision (nonblocking).
- Nonblocking follow-ups: StripRenderingTests.IncreasingTheInheritedFontRefitsTheChipAndItsStrip failed once (developer run 3), did not recur in QA's run; user decision pending on tracking (see ANALYSIS-009).
- Evidence gaps / provider restrictions: analyzer report write refused by Claude Code 2.1.332 (known restriction); no installed or live checks (out of scope). Hook-started trays use the user's default environment by product design (ANALYSIS-001 limitation).
- Commit: `4714f79` on `explore-test-hygiene` (not pushed)
- OpenSpec task reconciliation: all 8 tasks verified by QA-1.
