Ledger format: 1

# Ledger: adopt-crew

PM-owned ledger. Only the PM writes it. The rules for each section, including what the PM may rewrite, are in the ledger format, `docs/ledger.md` in the kit.

## Now

- Updated (UTC): 2026-12-20 19:19
- Stage: 1. Plan done; waiting at gate A
- Target: none yet; the base is set when the plan is committed
- Waiting for the user: approval of the plan (gate A), including the tag `pre-crew` and, before group 5, the installation of Crew on this machine
- Next: on approval, commit the plan, tag `93af759` as `pre-crew`, and start Build 1 (group 1)

## Current orchestrator

- Client / version: Claude Code 2.1.353, working from the Crew repository's session
- Session identity: `5755e614-b68c-430a-ad17-be9137e4c9c9`
- Since (UTC): 2026-12-20 19:19
- Previous owner: none

## User decisions

| Date (UTC) | Decision | Effect |
| --- | --- | --- |
| 2026-12-20 15:24 | Adoption must not degrade the user's flow: compare the local agent files with Crew's and turn the differences into rules; keep the replaced files for rollback or reference | Groups 1 and 2 |
| 2026-12-20 15:47 | "let's use BellTower as for the first test" | Bell Tower is Crew's pilot |
| 2026-12-20 19:16 | "yes" to archive `models-setting` and plan the pilot | This change |

## Runs

Specialists are general-purpose agents of the client that follow the role files in Crew's `plugin/agents/`, because Crew is not installed on this machine yet.

| Run | Role | Client / model | Override reason | Scope | Base | Started (UTC) | Ended (UTC) | Outcome | Outputs | Reserved IDs |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |

## Findings

Open 0 · deferred 0 · verified 0 · dismissed 0 · duplicate 0

| ID | Source | Task / requirement | Severity | Blocking | Status | Owner | Verified by |
| --- | --- | --- | --- | --- | --- | --- | --- |

## History

### 2026-12-20 19:19 · Plan

- Dry run on 2026-12-20 (OpenSpec dry run, `crew check`, `crew migrate` on copies): the design's Context holds the results. `crew migrate` reads all three open ledgers since Crew's change `migrate-reading`.
- The change has no spec deltas (`skip_specs`): it changes no behavior of Bell Tower.

## Follow-ups

| ID | What | Moved to |
| --- | --- | --- |

## Completion

- Current reports: none yet
- Acceptance: not started
- Findings: none yet
- Gaps not verified: not known yet
- Commit: not yet committed, and its CI run: not run
- OpenSpec tasks: none done
