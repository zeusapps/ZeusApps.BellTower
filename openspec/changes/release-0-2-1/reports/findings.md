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
| VALIDATE-001 | [run 46980320428](https://github.com/zeusapps/ZeusApps.BellTower/actions/runs/46980320428) | 3.1 / validation before the tag | warning | no | resolved | user | attempt 2 passed on 1efafbf |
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

### VALIDATE-001: Validate on the release commit failed in one Codex runtime test

- Run 46980320428 on `main` at 1efafbf: 2002 passed, 1 failed. `CodexSharedRuntimeServiceTests.ObserverReadsDiscardPreviewsTurnsAndTokens(owned: False)` expected `synchronized` and got `unavailable: native metadata connection f...` (the shared stand-in backend connection failed).
- The release diff over 0094f81 changes only versions and docs. The same product code passed both branch Validate runs (46975035656, 46976428045) and the local 2003-test run (qa-002).
- The previous `main` run 46976466140 at 0094f81 also failed, in a different timing test (`PresentationSchedulerTests.TimeoutAndCancellationReapOnlyOwnedHelperAndAllowTheNextLaunch(cancel: True)`). Both look like CI timing flakes, not release defects.
- Follow-up (user request): make the intermittent tests deterministic; recorded in `docs/follow-ups.md`.
- Release workflow run 46983080549 attempt 1 failed in `AudioQueueTests.RecentInputDuringMixedAggregateToneCancelsReminderAndAggregateSpeechButKeepsOrdinaryTone` (publish skipped, nothing published). The user chose a re-run; attempt 2 passed validate and published v0.2.1 with all four assets. Added to the same follow-up.
- Per task 3.1 the tag is not pushed; decision pending with the user.

| Date (UTC) | From | To | Actor | Evidence / decision |
| --- | --- | --- | --- | --- |
| 2026-12-02 | reported | open | orchestrator | run 46980320428; stopped before the tag |
| 2026-12-02 | open | resolved | user | user chose a re-run; attempt 2: 2003 passed, PACKAGED UPDATE PASSED 0.2.0 -> 0.2.1 -> 0.2.2; follow-up added to docs/follow-ups.md (intermittent CI test failures) |

## Completion assessment

- Current QA / analysis reports: qa-001, analysis-001, qa-002 (all at head=933d355 diff=7a94d3193230)
- Required acceptance: local release checks passed (2003 tests, JS, format, stable package, PACKAGED UPDATE PASSED 0.2.0 -> 0.2.1 -> 0.2.2); Validate passed on 1efafbf (run 46980320428 attempt 2)
- Findings: no critical or warning findings
- Nonblocking follow-ups: QA-021
- Evidence gaps / provider restrictions: Codex carry-over on `/clear` or `/new` unverified (from fix-clear-inherited-title)
- Publication: https://github.com/zeusapps/ZeusApps.BellTower/releases/tag/v0.2.1 (tag on 1efafbf); Validate run 46980320428 attempt 2; release run 46983080549 attempt 2; independent verification in [publication-001](../evidence/publication-001.md)
- Commit: release 36dc666 and 1efafbf; records 3e94378 and the post-publication commit
- OpenSpec task reconciliation: all 11 tasks checked
