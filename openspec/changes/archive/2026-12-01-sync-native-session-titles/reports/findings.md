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
| QA-R1 | qa | Claude Code / claude-sonnet-5-5 | none: role default | 1.1-5.2; identity head=0b207ae files=35 diff=c29a03b5e941 untracked=6/1a894a6a28d5 | reports/qa-001.md | QA-001..QA-020 | returned |
| AN-R1 | code-analyzer | Claude Code / claude-opus-5-5 | none: role default | same identity | reports/analysis-001.md (orchestrator-saved fallback) | ANALYSIS-001..ANALYSIS-020 | returned |
| FIX-1 | developer | Claude Code / claude-sonnet-5-5 | none: role default | ANALYSIS-001, QA-001, QA-003, QA-004 | n/a | n/a | returned |
| QA-R2 | qa | Claude Code / claude-sonnet-5-5 | none: role default | recheck after FIX-1 | reports/qa-002.md | QA-021..QA-030 | returned |
| AN-R2 | code-analyzer | Claude Code / claude-opus-5-5 | none: role default | recheck ANALYSIS-001 | reports/analysis-002.md | ANALYSIS-021..ANALYSIS-030 (unused) | returned |
| FIX-2 | developer | Claude Code / claude-sonnet-5-5 | none: role default | ACCEPT-001; tasks 4.4, 5.3; worktree D:/Code/ZeusApps.BellTower.wt-sync | n/a | n/a | returned |
| QA-R3 | qa | Claude Code / claude-sonnet-5-5 | none: role default | after FIX-2 | reports/qa-003.md | QA-031..QA-040 | returned |
| AN-R3 | code-analyzer | Claude Code / claude-opus-5-5 | none: role default | after FIX-2 | reports/analysis-003.md (orchestrator-saved fallback) | ANALYSIS-031..ANALYSIS-040 | returned |
| FIX-3 | developer | Claude Code / claude-sonnet-5-5 | none: role default | ANALYSIS-034, QA-032 (docs only; user-approved third round) | n/a | n/a | returned |
| QA-R4 | qa | Claude Code / claude-sonnet-5-5 | none: role default | light recheck after FIX-3 | reports/qa-004.md | QA-041..QA-045 (unused) | returned |
| AN-R4 | code-analyzer | Claude Code / claude-sonnet-5-5 | override: cost-efficient default for a docs-only target | light recheck after FIX-3 | reports/analysis-004.md (orchestrator-saved fallback) | ANALYSIS-041..ANALYSIS-045 (unused) | returned |

Allocation, reservation, and ownership rules are in the [orchestrator workflow](../../../../.agents/workflows/openspec-delegation.md); this table records them.

Note: AN-R1's native report write was refused by the client; the orchestrator saved its returned text verbatim with a fallback header (known restriction, docs/agent-workflow.md).

## Summary

| ID | Source report(s) | Task / requirement | Severity | Blocking decision | Status | Owner | Latest verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ANALYSIS-001 | [analysis-001](analysis-001.md#analysis-001-claude-read-back-confirms-a-paused-session-so-a-paused-or-disabled-session-reports-synchronized) | 2.3, 4.3 | warning | yes: breaks the pause scenario's reported status | verified | developer (FIX-1) | [analysis-002](analysis-002.md), [qa-002](qa-002.md) |
| QA-001 | [qa-001](qa-001.md) | 4.2, 5.2 | suggestion | yes (docs only): one-line known limitation needed for honest docs | verified | developer (FIX-1) | [qa-002](qa-002.md) |
| QA-002 | [qa-001](qa-001.md) | 2.3 | suggestion | no | deferred | unassigned | n/a |
| QA-003 | [qa-001](qa-001.md) | 5.2 | suggestion | yes (docs only): docs overstate resume timing; task 5.2 requires accurate timing | verified | developer (FIX-1) | [qa-002](qa-002.md) |
| QA-004 | [qa-001](qa-001.md) | 5.2 | suggestion | yes (docs only): capability matrix must be honest about the verified version | verified | developer (FIX-1) | [qa-002](qa-002.md) |
| ACCEPT-001 | live check 6.2 (orchestrator, 2026-11-30) | 4.2, 6.2 | critical | yes: no Claude title is ever applied in live sessions | awaiting-verification (fixture verified by [qa-003](qa-003.md) and [analysis-003](analysis-003.md); live recheck pending) | developer (FIX-2) | [qa-003](qa-003.md) |
| ANALYSIS-034 | [analysis-003](analysis-003.md) | 5.3 | warning | yes: docs contradicted the fix; user approved a docs-only third round on 2026-11-30 ("yes, do the docs round") | verified | developer (FIX-3) | [analysis-004](analysis-004.md), [qa-004](qa-004.md) |
| QA-031 | [qa-003](qa-003.md) | 5.3 | suggestion | duplicate of ANALYSIS-034 | duplicate | n/a | n/a |
| QA-032 | [qa-003](qa-003.md) | 5.3 | suggestion | folded into the user-approved FIX-3 | verified | developer (FIX-3) | [qa-004](qa-004.md) |
| ANALYSIS-031..033, ANALYSIS-035 | [analysis-003](analysis-003.md) | 4.4, 5.3 | suggestion | no | deferred | unassigned | n/a |
| QA-021 | [qa-002](qa-002.md) | 6.1 | suggestion | no: pre-existing load-sensitive process/timing tests; the baseline 0b207ae failed `ManagementOwnershipProcessTests.StoppingTheOwnedRuntimeEndsOnlyItsManager` in 2 of 2 full runs (1840 passed), and the change branch passed 1867/1867 in an orchestrator full run after FIX-1 | deferred | unassigned | orchestrator baseline comparison, 2026-11-30 |
| ANALYSIS-002 | [analysis-001](analysis-001.md) | 4.1, 4.3 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-003 | [analysis-001](analysis-001.md) | 4.1, 4.2 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-004 | [analysis-001](analysis-001.md) | 2.3 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-005 | [analysis-001](analysis-001.md) | 2.3 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-006 | [analysis-001](analysis-001.md) | 4.1 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-007 | [analysis-001](analysis-001.md) | tests | suggestion | no | deferred | unassigned | n/a |

Deferred suggestions: follow-up cleanup candidates, reconsider if the user asks or when this area is next changed. The analyzer's `/rename`-within-2 s timing edge duplicates QA-001 (canonical).

### ACCEPT-001: Claude ignores the title because Bell Tower registers its hooks async

- Sources and evidence: live check on installed 0.1.9058 dev 71cb926. Two Claude sessions with a fresh snapshot carrying `nativeName` gained no Bell Tower `custom-title` after a prompt. The installed ingress, run by hand against a copied snapshot in a disposable data directory, printed the correct `sessionTitle`. The user's Claude settings register `SessionStart` and `UserPromptSubmit` with `"async": true`, and the Claude Code hooks docs ("How async hooks execute") deliver only `additionalContext` and `systemMessage` from async hooks. The headless probe used synchronous hooks, so it did not catch this.
- Required behavior: spec "Change name reaches the native title" for Claude; tasks 4.2, 6.2.
- Triage: blocking; second and final fix cycle for this change.
- Action / assignment: FIX-2. Synchronous registration of the two events plus a doctor status; artifacts updated (design decision 1, spec timeout wording, tasks 4.4 and 5.3); user decision 2026-11-30: "yes".
- Verification: QA-004 and analysis-004 verified the fix; the repeated live check on 0.1.9061 dev 79f2817 after `setup --clients claude --apply` passed (user-observed 2026-12-01).

| Date (UTC) | From | To | Actor | Evidence / decision |
| --- | --- | --- | --- | --- |
| 2026-11-30T22:05Z | reported | assigned | orchestrator | live check evidence above; user approved the fix |
| 2026-12-01T11:45Z | assigned | verified | user | live check on 0.1.9061 dev 79f2817: Claude applied the title after setup re-apply |

## Completion assessment

- Current QA / analysis reports: [qa-002](qa-002.md) and [analysis-002](analysis-002.md) on identity `diff=eb37613c2bd8 untracked=6/1a894a6a28d5` (rechecks); [qa-001](qa-001.md) and [analysis-001](analysis-001.md) for the full first round
- Required acceptance: fixtures, stand-ins, ingress process test and a headless Claude probe satisfied; full suite 1867/1867 and release build clean (orchestrator run after FIX-1). after merging main: full suite 1885/1885 and release build clean. Task 6.2 live check passed on installed 0.1.9061 dev 79f2817 (user-observed 2026-12-01)
- Findings: 1 warning and 3 docs suggestions verified; QA-002, QA-021 and ANALYSIS-002..007 deferred; no open blocking finding
- Nonblocking follow-ups: QA-002, ANALYSIS-002..007 (cleanup candidates when this area is next changed); QA-021 (pre-existing suite load flakiness)
- Evidence gaps / provider restrictions: no restriction claimed. Unverified: older Claude clients ignoring `sessionTitle`; SessionStart title persistence in isolation; Codex `/resume` name listing and live interactive refresh in both clients are now user-observed (task 6.2)
- Commit: see git log on branch `sync-native-session-titles`; not pushed
- OpenSpec task reconciliation: 1.1-6.1 verified by the reports above; 6.2 verified by the user-observed live check
