# Findings: quiet-viewed-waits

Orchestrator-owned ledger. Reviewers write their assigned reports; developers write implementation. Preserve entries and dated history across rechecks, resumption, and archive.

## Current orchestrator

Advisory marker; resume and hand-off rules are in the [workflow](../../../../.agents/workflows/openspec-delegation.md#mixed-client-operation).

- Client / version: Claude Code (claude-opus-5-5)
- Session identity: quiet-viewed-waits apply session
- Since (UTC): 2026-12-01T15:43:22Z
- Previous owner: none

## Assignments and reservations

| Assignment | Role / owner | Client / model | Model override rationale | Task IDs / target | Report / evidence paths | Reserved new finding IDs | State |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-1 | developer | Claude Code / claude-sonnet-5-5 | none: role default | 1.1, 1.2, 2.1, 2.2; baseline 55f601f | none | none | returned (diff b7a4c567fd88, 12 files) |
| QA-R1 | qa | Claude Code / claude-sonnet-5-5 | none: role default | 1.1-2.2; diff b7a4c567fd88 | reports/qa-001.md | QA-001..QA-019 (unused) | returned, no findings |
| AN-R1 | code-analyzer | Claude Code 2.1.333 / claude-opus-5-5 | none: role default | 1.1-2.2; diff b7a4c567fd88 | reports/analysis-001.md (saved by orchestrator after refused write) | ANALYSIS-001..ANALYSIS-019 (001-005 used) | returned |
| DEV-2 | developer | Claude Code / role default | none: role default | ANALYSIS-001 fix | none | none | returned (diff 6b7367fa7f82) |
| QA-R2 | qa | Claude Code / claude-sonnet-5-5 | none: role default | regression; diff 6b7367fa7f82 | reports/qa-002.md | QA-020..QA-029 (unused) | returned, no findings |
| AN-R2 | code-analyzer | Claude Code / claude-opus-5-5 | none: role default | recheck ANALYSIS-001; diff 6b7367fa7f82 | reports/analysis-002.md (saved by orchestrator after refused write) | ANALYSIS-020..ANALYSIS-029 (unused) | returned, verified |

## Summary

| ID | Source report(s) | Task / requirement | Severity | Blocking decision | Status | Owner | Latest verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ANALYSIS-001 | [analysis-001](analysis-001.md) | 1.1; escalation eligibility | warning | yes: production contradicts design and the new test | verified | developer (DEV-2) | [analysis-002](analysis-002.md), [qa-002](qa-002.md) |
| ANALYSIS-002 | [analysis-001](analysis-001.md) | 1.1 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-003 | [analysis-001](analysis-001.md) | 1.2 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-004 | [analysis-001](analysis-001.md) | 1.2 | suggestion | no | deferred | unassigned | n/a |
| ANALYSIS-005 | [analysis-001](analysis-001.md) | 2.1 | suggestion | no | deferred | unassigned | n/a |

QA-R1 ([qa-001](qa-001.md)) reported no findings.

## Finding details and history

### ANALYSIS-001: Viewed episode keeps its receipt and escalation record in production

- Sources and evidence: [analysis-001](analysis-001.md)
- Required behavior: task 1.1; design says excluding a viewed episode drops its receipt and escalation record through the existing cleanup.
- Triage: blocking; the production retained set keeps viewed receipts, so the design and the Core test do not match production. One-line in-scope fix.
- Action / assignment: DEV-2 adds `!IsViewed` to the StateStore retained predicate and fixes the stale `GroupOf` comment.
- Duplicate of: none
- Deferral: none
- User decision: not needed
- Verification: AN-R2 source trace on diff 6b7367fa7f82, [analysis-002](analysis-002.md): verified; QA-R2 regression passed, [qa-002](qa-002.md).

| Date (UTC) | From | To | Actor | Evidence / decision |
| --- | --- | --- | --- | --- |
| 2026-12-01 | reported | assigned | orchestrator | gated warning with a clear fix |
| 2026-12-01 | assigned | awaiting-verification | developer | retained predicate excludes viewed episodes |
| 2026-12-01 | awaiting-verification | verified | orchestrator | analysis-002 and qa-002 |

### ANALYSIS-002..005: refactoring suggestions

- Deferral: suggestions under the severity gate; follow-up candidates for a later cleanup, reconsider only if the user asks. ANALYSIS-005 (keep `NavigationSource.Cli`) kept as designed.

| Date (UTC) | From | To | Actor | Evidence / decision |
| --- | --- | --- | --- | --- |
| 2026-12-01 | reported | deferred | orchestrator | severity gate: suggestion |

## Completion assessment

- Current QA / analysis reports: [qa-002](qa-002.md), [analysis-002](analysis-002.md) on diff 6b7367fa7f82 (round 1: [qa-001](qa-001.md), [analysis-001](analysis-001.md)).
- Required acceptance: 3.1 satisfied (build clean; full suite 1934/1935 in a clean worktree of the final diff, the one failure `PresentationSchedulerTests` intermittent and passing on rerun; `openspec validate --strict` passed). In the main checkout `Updates.SwitchProcessTests` (3) fail for environmental reasons and pass in a clean worktree; unrelated to this change. 3.2 satisfied: live check on dev build 0.1.9064 by the user on 2026-12-01 with Claude Code and Codex sessions (unviewed reminder plays after idle; chip and window navigation mark the wait viewed, silence reminders and list it under Idle; a new wait restores timer, sound and Needs you). State inspection confirmed the viewed Codex episode's reminder receipt was dropped.
- Findings: 1 blocking (ANALYSIS-001) verified; 4 suggestions deferred; QA none.
- Nonblocking follow-ups: ANALYSIS-002..005 (refactoring suggestions), reconsider on a later cleanup.
- Evidence gaps / provider restrictions: TrayApplication.Navigate wiring verified by inspection only; live behavior confirmed by the user's 3.2 check. No provider restriction.
- Commit: 32a0a9b on quiet-viewed-waits (this ledger line amended in a follow-up commit); not pushed
- OpenSpec task reconciliation: all tasks 1.1-3.2 complete.
