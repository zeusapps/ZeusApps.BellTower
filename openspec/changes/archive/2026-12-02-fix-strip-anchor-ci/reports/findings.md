# Findings: fix-strip-anchor-ci

Orchestrator-owned ledger. Reviewers write their assigned reports; developers write implementation. Preserve entries and dated history across rechecks, resumption, and archive.

## Current orchestrator

- Client / version: Claude Code
- Session identity: claude-release-0-2-0-apply
- Since (UTC): 2026-12-02T11:35:00Z
- Previous owner: none

Implementation checkout: worktree `../ZeusApps.BellTower-stripfix` on branch `fix-strip-anchor-ci`, from `main` at `fd9689a`.

## Assignments and reservations

| Assignment | Role / owner | Client / model | Model override rationale | Task IDs / target | Report / evidence paths | Reserved new finding IDs | State |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-001 | developer | Claude Code / role default | none: role default | 1.1, 2.1, 2.2 | `evidence/diagnosis-001.md` | none | returned done: test-only cause (window capped at max tracking size; test forced a strip wider than the runner screen) |
| QA-R1 | qa | Claude Code / role default | none: role default | 3.1; target `diff=3d76d24b8333 untracked=1/82b69c0aafd9` | `reports/qa-001.md` | QA-001 to QA-019 | returned done: QA-001 suggestion |
| ANALYSIS-R1 | code-analyzer | Claude Code / role default | none: role default | 3.1; same target | `reports/analysis-001.md` (saved by orchestrator: write refused) | ANALYSIS-001 to ANALYSIS-019 | returned done: 4 suggestions |
| DEV-002 | developer | Claude Code / role default | none: role default | ANALYSIS-001 to ANALYSIS-004 | the two test files, `evidence/diagnosis-001.md` | none | returned done |
| QA-R2 | qa | Claude Code / claude-sonnet-5-5 | none: role default | regression after DEV-002; target `diff=03828b452c06` | `reports/qa-002.md` | QA-020 to QA-029 (unused) | returned: no findings |
| ANALYSIS-R2 | code-analyzer | Claude Code / claude-opus-5-5 | none: role default | recheck ANALYSIS-001 to ANALYSIS-004 | `reports/analysis-002.md` (saved by orchestrator: write refused) | ANALYSIS-020 | returned: all verified; ANALYSIS-020 raised |
| DEV-003 | developer | Claude Code / role default | none: role default | ANALYSIS-020 (one phrase) | `evidence/diagnosis-001.md` | none | returned done |
| ANALYSIS-R3 | code-analyzer | Claude Code / claude-opus-5-5 | none: role default | recheck ANALYSIS-020; target `untracked=1/35c9818c5ef7` | `reports/analysis-003.md` (saved by orchestrator) | ANALYSIS-030 to ANALYSIS-039 (unused) | returned: verified |

## Summary

| ID | Source report(s) | Task / requirement | Severity | Blocking decision | Status | Owner | Latest verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| QA-001 | [qa-001](qa-001.md) | 3.1 | suggestion | no: an unrelated Codex test failed once and passed on rerun | deferred | unassigned | n/a |
| ANALYSIS-001 | [analysis-001](analysis-001.md) | 2.1 | suggestion | no | verified | DEV-002 | [analysis-002](analysis-002.md#re-verification) |
| ANALYSIS-002 | [analysis-001](analysis-001.md) | 2.1 | suggestion | no | verified | DEV-002 | [analysis-002](analysis-002.md#re-verification) |
| ANALYSIS-003 | [analysis-001](analysis-001.md) | 2.2 | suggestion | no | verified | DEV-002 | [analysis-002](analysis-002.md#re-verification) |
| ANALYSIS-020 | [analysis-002](analysis-002.md) | 1.1 | suggestion | no: a stale phrase, fixed because it is evidence | verified | DEV-003 | [analysis-003](analysis-003.md#re-verification) |
| ANALYSIS-004 | [analysis-001](analysis-001.md) | 1.1 | suggestion | no | verified | DEV-002 | [analysis-002](analysis-002.md#re-verification) |

## Finding details and history

- 2026-12-02: QA-R1 and ANALYSIS-R1 both confirm the test-only classification. The window is capped at the Windows maximum tracking size, and the product's `Relayout` fits the strip to the working area in both orientations and at any scaling. Nothing is critical or acceptance-breaking.
- 2026-12-02, orchestrator: ANALYSIS-001 to ANALYSIS-003 remove test code in files this change already edits (a call that does nothing, a polling helper, and a duplicate 3 s audio test). They match the user's standing preferences for one test per behavior and no overengineering, so they are taken now as one developer pass (DEV-002), followed by a light recheck. ANALYSIS-004 corrects the evidence wording. The design's premise "the failing test never shows the window" turned out to be wrong: the product shows the strip as soon as a chip exists (ANALYSIS-001). The classification does not change.
- QA-001: deferred. It is the same class as `release-0-2-0` QA-020, and gets a fix only if it fails twice in CI.
- 2026-12-02: QA-R2 found no regression. ANALYSIS-R2 verified ANALYSIS-001 to ANALYSIS-004 and raised ANALYSIS-020 (a stale phrase in the evidence). It is assigned to DEV-003 because evidence must be accurate. The orchestrator annotated the design's wrong premise (the test window was already shown by the product).
- Follow-up: `CodexSharedRuntimeServiceTests` had a different test fail once under load in three local full runs (QA-001 here; `release-0-2-0` QA-020). They are load-sensitive and outside this change. Fix them if one fails in CI.

## Completion assessment (tasks 1.1-3.1)

- Diagnosis: test-only. Windows caps a window at the maximum tracking size, and the test forced a strip wider than the runner's screen. The product fits the strip to the working area. Evidence is in `evidence/diagnosis-001.md`. QA-R1/R2 and ANALYSIS-R1/R2/R3 agree.
- Fixes: the strip test grows 1 to 2 chips, with a size assertion and exact corner assertions. The audio theory is gated on `valid`. The duplicate sibling test is removed. No product code changed. Both clients share this code.
- All gated findings are verified. Deferred: QA-001 (load-sensitive `CodexSharedRuntimeServiceTests`, follow-up).
- Open: task 3.2 (branch push and Validate) needs the user's authorization.
- 2026-12-02: task 3.2. The user authorized the branch push. Validate run 46897746889 on `5af4b7e` passed: .NET tests 1983/1983 (the strip test passes on the runner) and update acceptance `old 0.1.11 -> new 0.2.0 -> 0.2.1`. Merged into `main`.
