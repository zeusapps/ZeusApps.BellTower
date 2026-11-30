# Findings: sync-native-session-titles

Orchestrator-owned ledger. Reviewers write their assigned reports; developers write implementation. Preserve entries and dated history across rechecks, resumption, and archive.

## Current orchestrator

Advisory marker; resume and hand-off rules are in the [workflow](../../../../.agents/workflows/openspec-delegation.md#mixed-client-operation).

- Client / version: Claude Code 2.1.332
- Session identity: claude main session (apply of sync-native-session-titles)
- Since (UTC): 2026-11-30T20:15Z
- Previous owner: none

## Assignments and reservations

| Assignment | Role / owner | Client / model | Model override rationale | Task IDs / target | Report / evidence paths | Reserved new finding IDs | State |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-1 | developer | Claude Code / claude-sonnet-5-5 | none: role default | 1.1-5.2, baseline 0b207ae | evidence/probe-claude-session-title.md, evidence/probe-codex-resume-name.md | n/a | returned (README.md edit outside permitted paths accepted by orchestrator: needed for doc consistency) |
| QA-R1 | qa | Claude Code / role default | none: role default | 1.1-5.2; identity head=0b207ae files=35 diff=c29a03b5e941 untracked=6/1a894a6a28d5 | reports/qa-001.md | QA-001..QA-020 | running |
| AN-R1 | code-analyzer | Claude Code / role default | none: role default | same identity | reports/analysis-001.md | ANALYSIS-001..ANALYSIS-020 | running |

Allocation, reservation, and ownership rules are in the [orchestrator workflow](../../../../.agents/workflows/openspec-delegation.md); this table records them.

| FIX-1 | developer | Claude Code / role default | none: role default | ANALYSIS-001, QA-001, QA-003, QA-004 | n/a | n/a | running |
| QA-R2 | qa | Claude Code / role default | none: role default | recheck after FIX-1 | reports/qa-002.md | QA-021..QA-030 | reserved |
| AN-R2 | code-analyzer | Claude Code / role default | none: role default | recheck ANALYSIS-001 | reports/analysis-002.md | ANALYSIS-021..ANALYSIS-030 | reserved |

Note: AN-R1's native report write was refused by the client; the orchestrator saved its returned text verbatim with a fallback header (known restriction, docs/agent-workflow.md).

## Summary

| ID | Source report(s) | Task / requirement | Severity | Blocking decision | Status | Owner | Latest verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ANALYSIS-001 | [analysis-001](analysis-001.md#analysis-001-claude-read-back-confirms-a-paused-session-so-a-paused-or-disabled-session-reports-synchronized) | 2.3, 4.3 | warning | yes: breaks the pause scenario's reported status | verified | developer (FIX-1) | [analysis-002](analysis-002.md), [qa-002](qa-002.md) |
| QA-001 | [qa-001](qa-001.md) | 4.2, 5.2 | suggestion | yes (docs only): one-line known limitation needed for honest docs | verified | developer (FIX-1) | [qa-002](qa-002.md) |
| QA-002 | [qa-001](qa-001.md) | 2.3 | suggestion | no | deferred | unassigned | n/a |
| QA-003 | [qa-001](qa-001.md) | 5.2 | suggestion | yes (docs only): docs overstate resume timing; task 5.2 requires accurate timing | verified | developer (FIX-1) | [qa-002](qa-002.md) |
| QA-004 | [qa-001](qa-001.md) | 5.2 | suggestion | yes (docs only): capability matrix must be honest about the verified version | verified | developer (FIX-1) | [qa-002](qa-002.md) |
| QA-021 | [qa-002](qa-002.md) | 6.1 | suggestion | no: pre-existing load-sensitive process/timing tests; the baseline 0b207ae failed `ManagementOwnershipProcessTests.StoppingTheOwnedRuntimeEndsOnlyItsManager` in 2 of 2 full runs (1840 passed), and the change branch passed 1867/1867 in an orchestrator full run after FIX-1 | deferred | unassigned | orchestrator baseline comparison, 2026-11-30 |
| ANALYSIS-002 | [analysis-001](analysis-001.md) | 4.1, 4.3 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-003 | [analysis-001](analysis-001.md) | 4.1, 4.2 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-004 | [analysis-001](analysis-001.md) | 2.3 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-005 | [analysis-001](analysis-001.md) | 2.3 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-006 | [analysis-001](analysis-001.md) | 4.1 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-007 | [analysis-001](analysis-001.md) | tests | suggestion | no | deferred | unassigned | n/a |

Deferred suggestions: follow-up cleanup candidates, reconsider if the user asks or when this area is next changed. The analyzer's `/rename`-within-2 s timing edge duplicates QA-001 (canonical).

## Completion assessment

- Current QA / analysis reports: [qa-002](qa-002.md) and [analysis-002](analysis-002.md) on identity `diff=eb37613c2bd8 untracked=6/1a894a6a28d5` (rechecks); [qa-001](qa-001.md) and [analysis-001](analysis-001.md) for the full first round
- Required acceptance: fixtures, stand-ins, ingress process test and a headless Claude probe satisfied; full suite 1867/1867 and release build clean (orchestrator run after FIX-1). Task 6.2 live check on the installed dev build remains open (user-observed)
- Findings: 1 warning and 3 docs suggestions verified; QA-002, QA-021 and ANALYSIS-002..007 deferred; no open blocking finding
- Nonblocking follow-ups: QA-002, ANALYSIS-002..007 (cleanup candidates when this area is next changed); QA-021 (pre-existing suite load flakiness)
- Evidence gaps / provider restrictions: no restriction claimed. Unverified: older Claude clients ignoring `sessionTitle`; SessionStart title persistence in isolation; Codex `/resume` name listing (source reading only); live interactive refresh in both clients (task 6.2)
- Commit: see git log on branch `sync-native-session-titles`; not pushed
- OpenSpec task reconciliation: 1.1-6.1 verified by the reports above; 6.2 open
