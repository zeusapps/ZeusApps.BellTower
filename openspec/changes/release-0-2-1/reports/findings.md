# Findings: release-0-2-1

Orchestrator-owned ledger. Reviewers write their assigned reports; developers write implementation. Preserve entries and dated history across rechecks, resumption, and archive.

## Current orchestrator

Advisory marker; resume and hand-off rules are in the [workflow](../../../../.agents/workflows/openspec-delegation.md#mixed-client-operation).

- Client / version: Claude Code 2.1.334
- Session identity: claude:dcbd6414-c2cc-4b20-852a-6ba86e89aa64
- Since (UTC): 2026-12-02T21:46:01Z
- Previous owner: none

## Assignments and reservations

| Assignment | Role / owner | Client / model | Model override rationale | Task IDs / target | Report / evidence paths | Reserved new finding IDs | State |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-1 | developer | Claude Code 2.1.334 / claude-sonnet-5-5 | none: role default | 1.1-1.3; baseline 933d355 | n/a | n/a | returned |
| QA-1 | qa | Claude Code 2.1.334 / claude-sonnet-5-5 | none: role default | 1.1-1.3; head=933d355 diff=7a94d3193230 untracked=1/df47b61de8b9 | reports/qa-001.md | QA-001..QA-020 | returned |
| AN-1 | code-analyzer | Claude Code 2.1.334 / claude-sonnet-5-5 | override: docs and configuration target (workflow model selection) | same target as QA-1 | reports/analysis-001.md (saved by orchestrator: native write refused) | ANALYSIS-001..ANALYSIS-020 | returned |
| QA-2 | qa | Claude Code 2.1.334 / role default | none: role default | 2.2 local release checks; same target | reports/qa-002.md | QA-021..QA-040 | returned |

## Summary

| ID | Source report(s) | Task / requirement | Severity | Blocking decision | Status | Owner | Latest verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| QA-001 | [qa-001](qa-001.md) | 1.2 / release scope mapping | suggestion | no | dismissed | orchestrator | recorded below |
| ANALYSIS-001 | [analysis-001](analysis-001.md) | 1.1 / design decision 4 | suggestion | no | dismissed | orchestrator | n/a |
| QA-021 | [qa-002](qa-002.md) | 2.2 / package.ps1 relative output | suggestion | no | deferred | orchestrator | n/a |

## Finding details and history

### QA-001: Two archive folders dated after the tag lack a recorded reason

- Triage: suggestion. Recorded here instead: `fix-strip-anchor-ci` and `release-0-2-0` were merged before `v0.2.0` (4741020) and only moved into the archive afterwards (0c5abba). They are part of 0.2.0 and need no 0.2.1 entry. `ci-hygiene` needs no entry (CI and review process only, design decision 1). `fix-clear-inherited-title` maps to the notes' entries.

| Date (UTC) | From | To | Actor | Evidence / decision |
| --- | --- | --- | --- | --- |
| 2026-12-02 | reported | dismissed | orchestrator | mapping recorded in this entry |

### ANALYSIS-001: Skill example names 0.2.1 before it is published

- Triage: suggestion; accepted as is. The text is correct once the release is published, per design decision 4, and the skill already says to use the version `update --status` reports.

| Date (UTC) | From | To | Actor | Evidence / decision |
| --- | --- | --- | --- | --- |
| 2026-12-02 | reported | dismissed | orchestrator | timing only |

### QA-021: package.ps1 resolves relative output against the process directory

- Triage: suggestion, deferred. A stable package run from a worktree in a pwsh started elsewhere wrote into the main checkout's ignored `artifacts/releases/`. The orchestrator deleted the stray 0.2.1 output there (ignored files only). Tooling only; no release impact. Workaround: start pwsh inside the checkout being packaged.

| Date (UTC) | From | To | Actor | Evidence / decision |
| --- | --- | --- | --- | --- |
| 2026-12-02 | reported | deferred | orchestrator | stray output removed; script fix out of release scope |

## Completion assessment

- Current QA / analysis reports: qa-001, analysis-001, qa-002 (all at head=933d355 diff=7a94d3193230)
- Required acceptance: local release checks passed (2003 tests, JS, format, stable package, PACKAGED UPDATE PASSED 0.2.0 -> 0.2.1 -> 0.2.2); Validate pending
- Findings: no critical or warning findings
- Nonblocking follow-ups: QA-021
- Evidence gaps / provider restrictions: Codex carry-over on `/clear` or `/new` unverified (from fix-clear-inherited-title)
- Commit: not yet committed
- OpenSpec task reconciliation: pending
