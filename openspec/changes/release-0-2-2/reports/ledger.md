Ledger format: 1

# Ledger: release-0-2-2

PM-owned ledger. Only the PM writes it. The rules for each section, including what the PM may rewrite, are in the ledger format, `docs/ledger.md` in the kit.

## Now

- Updated (UTC): 2026-12-20 21:01
- Stage: 6. Released as 0.2.2 and recorded; all tasks done
- Target: `main` at `93af759`
- Waiting for the user: approval to archive the change
- Next: on approval, archive

## Current orchestrator

- Client / version: Claude Code 2.1.353
- Session identity: 1e24691a-781d-413b-9e4e-281c54d8494a
- Since (UTC): 2026-12-20
- Previous owner: none

## User decisions

| Date (UTC) | Decision | Effect |
| --- | --- | --- |
| 2026-12-20 | Push `main` at 5b2f045, then the tag `v0.2.2` | Pushed; Validate and the release workflow passed; 0.2.2 published |
| 2026-12-20 | Release 0.2.2 now, instead of another dev build | `share-state-file-reads` (2.2) and `reassert-session-background` (3.2) run their installed checks on 0.2.2; both are in the release though not archived |

## Runs

| Run | Role | Client / model | Override reason | Scope | Base | Started (UTC) | Ended (UTC) | Outcome | Outputs | Reserved IDs |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-1 | developer | Claude Code / role default | none: role default | 1.1, 1.2, 1.3; worktree D:/Code/ZeusApps.BellTower-release, branch release-0-2-2, baseline e898601; handoff: head=e898601 files=8 diff=1acac4fa1312 untracked=1/7e05807373aa | not recorded | not recorded | not recorded | handed off | none | none |
| QA-1 | qa | Claude Code / role default | none: role default | 1.1–1.3 review and 2.2 local release checks; target head=e898601 files=8 diff=1acac4fa1312 untracked=1/7e05807373aa | not recorded | not recorded | not recorded | partial | reports/qa-001.md | QA-001 to QA-019 (001 used) |
| ANALYSIS-1 | code-analyzer | Claude Code / claude-sonnet-5-5 | docs and config target, override allowed by the workflow's model-selection rule | 1.1–1.3; same target as QA-1 | not recorded | not recorded | not recorded | handed off | reports/analysis-001.md | ANALYSIS-001 to ANALYSIS-019 (001–002 used) |
| DEV-2 | developer (continuation of DEV-1) | Claude Code / role default | none: role default | QA-001, ANALYSIS-001; target before diff=1acac4fa1312; handoff: head=e898601 files=8 diff=1acac4fa1312 untracked=1/c7bf7e4a4650 (orchestrator re-ran: matches) | not recorded | not recorded | not recorded | handed off | none | none |
| QA-2 | qa | Claude Code / role default | none: role default | recheck of QA-001; target untracked=1/c7bf7e4a4650 diff=1acac4fa1312 | not recorded | not recorded | not recorded | handed off | reports/qa-002.md | QA-020 to QA-029 (none used) |
| ANALYSIS-2 | code-analyzer | Claude Code / claude-sonnet-5-5 | docs-only recheck, override allowed by the workflow | recheck of ANALYSIS-001; same target | not recorded | not recorded | not recorded | handed off | reports/analysis-002.md | ANALYSIS-020 to ANALYSIS-029 (none used) |

## Findings

Open 0 · deferred 0 · verified 2 · dismissed 1 · duplicate 0

| ID | Source | Task / requirement | Severity | Blocking | Status | Owner | Verified by |
| --- | --- | --- | --- | --- | --- | --- | --- |
| QA-001 | reports/qa-001.md | 2.2 (format verify) | warning | yes (task 2.2 acceptance) | verified | orchestrator | reports/qa-002.md (untracked=1/c7bf7e4a4650) |
| ANALYSIS-001 | reports/analysis-001.md | 1.2, spec "Behavior awaiting its installed check" | warning | yes (spec acceptance: no unobserved behavior described as shipped) | verified | orchestrator | reports/analysis-002.md (untracked=1/c7bf7e4a4650) |
| ANALYSIS-002 | reports/analysis-001.md | 1.2 | suggestion | no | dismissed | orchestrator | none |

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
# Findings: release-0-2-2

Orchestrator-owned ledger.

## Current orchestrator

- Client / version: Claude Code 2.1.353
- Session identity: 1e24691a-781d-413b-9e4e-281c54d8494a
- Since (UTC): 2026-12-20
- Previous owner: none

## Assignments and reservations

| Assignment | Role / owner | Client / model | Model override rationale | Task IDs / target | Report / evidence paths | Reserved new finding IDs | State |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-1 | developer | Claude Code / role default | none: role default | 1.1, 1.2, 1.3; worktree D:/Code/ZeusApps.BellTower-release, branch release-0-2-2, baseline e898601; handoff: head=e898601 files=8 diff=1acac4fa1312 untracked=1/7e05807373aa | none | none | returned (done: version 0.2.2, notes, releases.md step 5, one compatibility row; locked restore and Release build passed; dev dry run not executed because `package.ps1` has no dry-run mode, assigned to QA-1 as a real dev package build without install) |
| QA-1 | qa | Claude Code / role default | none: role default | 1.1–1.3 review and 2.2 local release checks; target head=e898601 files=8 diff=1acac4fa1312 untracked=1/7e05807373aa | reports/qa-001.md | QA-001 to QA-019 (001 used) | returned (partial: review passed; 2.2 passed except format, QA-001; full suite 2005 of 2010, 5 failures outside the diff passed in isolation, the 2 Prelaunch cases needing the win-x64 ingress build, which a fresh worktree lacks; stable package 0.2.2; update acceptance passed 0.2.1 -> 0.2.2 -> 0.2.3 with the hash-verified published 0.2.1 ZIP; dev package 0.2.9001 base 0.2.2, not installed; identity unchanged) |
| ANALYSIS-1 | code-analyzer | Claude Code / claude-sonnet-5-5 | docs and config target, override allowed by the workflow's model-selection rule | 1.1–1.3; same target as QA-1 | reports/analysis-001.md | ANALYSIS-001 to ANALYSIS-019 (001–002 used) | returned (done; identity unchanged) |
| DEV-2 | developer (continuation of DEV-1) | Claude Code / role default | none: role default | QA-001, ANALYSIS-001; target before diff=1acac4fa1312; handoff: head=e898601 files=8 diff=1acac4fa1312 untracked=1/c7bf7e4a4650 (orchestrator re-ran: matches) | none | none | returned (done: format verify exit 0, all 8 files CRLF, limitation bullet reworded) |
| QA-2 | qa | Claude Code / role default | none: role default | recheck of QA-001; target untracked=1/c7bf7e4a4650 diff=1acac4fa1312 | reports/qa-002.md | QA-020 to QA-029 (none used) | returned (done: QA-001 fixed; format verify and Release build passed; notes bullet accurate; hygiene passed; identity unchanged) |
| ANALYSIS-2 | code-analyzer | Claude Code / claude-sonnet-5-5 | docs-only recheck, override allowed by the workflow | recheck of ANALYSIS-001; same target | reports/analysis-002.md | ANALYSIS-020 to ANALYSIS-029 (none used) | returned (done: ANALYSIS-001 fixed, no new findings; identity unchanged) |

## User decisions

- 2026-12-20: Release 0.2.2 now, instead of installing another dev build. The installed checks of `share-state-file-reads` (2.2) and `reassert-session-background` (3.2) run on the released build. Both changes are included although they are not archived, because their code is on `main` and only those checks are open.

## Summary

| ID | Source | Task / requirement | Severity | Blocking | Status | Owner | Latest verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| QA-001 | reports/qa-001.md | 2.2 (format verify) | warning | yes (task 2.2 acceptance) | verified | orchestrator | reports/qa-002.md (untracked=1/c7bf7e4a4650) |
| ANALYSIS-001 | reports/analysis-001.md | 1.2, spec "Behavior awaiting its installed check" | warning | yes (spec acceptance: no unobserved behavior described as shipped) | verified | orchestrator | reports/analysis-002.md (untracked=1/c7bf7e4a4650) |
| ANALYSIS-002 | reports/analysis-001.md | 1.2 | suggestion | no | dismissed | orchestrator | none |

### History

- 2026-12-20: Release prepared in its own worktree (branch `release-0-2-2` from main e898601), because other sessions switch branches in the main checkout.
- QA-001 (2026-12-20): `format.ps1 -Verify` fails on `UseCommand.cs` line endings, because the working tree has LF and `.editorconfig` wants CRLF. It breaks task 2.2's acceptance and the fix is clear, so it goes to fix round 1 (DEV-2).
- ANALYSIS-001 (2026-12-20): the first known-limitation bullet implies that `title-restored` on exit was observed for Claude Code in Windows Terminal. The installed-check record lists it as still to do on every client and host. This breaks the spec rule that nothing unobserved is described as shipped, so it goes to fix round 1 (DEV-2).
- ANALYSIS-002 (2026-12-20): the "manual color reset comes back" limitation repeats What is new. Dismissed: users may read the behavior as a bug, so it stays listed as a limitation.
- QA-1 note: a fresh worktree lacks the win-x64 ingress build that the `PrelaunchPresentationTests` need. This is a harness gap, not a product finding. Recorded only.
- 2026-12-20 (fix round 1 of 2): DEV-2 fixed QA-001 and ANALYSIS-001. QA-2 and ANALYSIS-2 confirmed them independently. Both are verified.

## Completion assessment

- Current QA / analysis reports: reports/qa-001.md and reports/analysis-001.md (diff=1acac4fa1312, untracked=1/7e05807373aa), and reports/qa-002.md and reports/analysis-002.md (the same diff, untracked=1/c7bf7e4a4650).
- Required acceptance:
  - Tasks 1.1 to 1.3 and 2.1 are satisfied.
  - Task 2.2 is satisfied by the QA-1 checks, with format rechecked by QA-2: locked restore, build, JavaScript tests and format verify passed; the stable package is 0.2.2; update acceptance passed against the published 0.2.1 ZIP; the dev package is 0.2.9001 with base 0.2.2.
  - Full suite: 5 failures outside the diff, which passed in isolation.
- Findings: 0 blocking open. QA-001 and ANALYSIS-001 are verified, and ANALYSIS-002 is dismissed.
- Commit: 5b2f045 on `release-0-2-2`, fast-forwarded into local `main` (the shared checkout was on `main` at e898601, unmoved). Pushed to `main` with the user's approval on 2026-12-20. Validate run 50610203408 passed on 5b2f045. Its packaged update acceptance used the published v0.2.1 baseline: 0.2.1 -> 0.2.2 -> 0.2.3 passed.
- Publication: tag `v0.2.2` pushed with the user's authorization. Release workflow run 50611035218 passed, and the release is https://github.com/zeusapps/ZeusApps.BellTower/releases/tag/v0.2.2. The body was replaced with the notes, and independent verification passed (evidence/publication-001.md).
- OpenSpec task reconciliation: tasks 1.1 to 3.4 are done. Task 4.1 is done: the record commit 9607b00 was pushed, and Validate run 50611800098 passed on it. After it, the installed checks of `share-state-file-reads` 2.2 and `reassert-session-background` 3.2 run on 0.2.2 in those changes.
````
