Ledger format: 1

# Ledger: adopt-crew

PM-owned ledger. Only the PM writes it. The rules for each section, including what the PM may rewrite, are in the ledger format, `docs/ledger.md` in the kit.

## Now

- Updated (UTC): 2026-12-20 20:55
- Stage: 3. Build 2 (group 3, profile and rules) running
- Target: see the Runs row of Build 2
- Waiting for the user: nothing
- Next: on the hand-back, Build 3 (group 4)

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
| 2026-12-20 19:53 | "yes, looks good. Let's give it a try!" (gate A) | Plan committed as `2c6860e`; `93af759` tagged `pre-crew` (local); Crew's installation approved for group 5 |
| 2026-12-20 20:54 | "okay, your recommendations looks good" on the comparison | Every row as `comparison.md` proposes: In Crew CMP-001 and CMP-011; Bell Tower rules CMP-002, CMP-003, CMP-004 (no roadmap; `docs/follow-ups.md`), CMP-007, CMP-008 (no screenshots), CMP-009, CMP-010; Proposals for Crew CMP-005, CMP-006; Drop CMP-012 to CMP-017. Plan additions: `.claude/settings.json` with the PM output style; `docs/agent-workflow.md` removed; the spec `repository-agent-workflow` retired in this change. Settings: `review` final QA and code analyzer, no group reviews, 2 fix rounds; `models` developer and QA `sonnet`, code analyzer `sonnet` effort `high`, `overrides` `ask` |

## Runs

Specialists are general-purpose agents of the client that follow the role files in Crew's `plugin/agents/`, because Crew is not installed on this machine yet.

| Run | Role | Client / model | Override reason | Scope | Base | Started (UTC) | Ended (UTC) | Outcome | Outputs | Reserved IDs |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Build 1 | developer | Claude Code / sonnet | none | group 1, task 1.1 | `2c6860e` | 2026-12-20 19:53 | 2026-12-20 19:55 | handed off | [`handoff-build-1.md`](handoff-build-1.md) | none |
| Analysis 1 | code-analyzer | Claude Code / opus, effort high | none | group 2, task 2.1: comparison | `2c6860e` + `files=31 diff=a5152242ed9f untracked=29/e6352780acee` | 2026-12-20 19:55 | 2026-12-20 19:56 | handed off: blocked, identity differs | none | CMP-001-099 (none used) |
| Analysis 2 | code-analyzer | Claude Code / opus, effort high | none | group 2, task 2.1: comparison (again) | `2c6860e` + `files=33 diff=b796ee5edc57 untracked=30/9b5623cca22c` | 2026-12-20 19:56 | 2026-12-20 20:03 | handed off: 18 rows | [`comparison.md`](comparison.md) | CMP-001-099 (used 001-018) |

## Findings

Open 0 · deferred 0 · verified 0 · dismissed 0 · duplicate 0

| ID | Source | Task / requirement | Severity | Blocking | Status | Owner | Verified by |
| --- | --- | --- | --- | --- | --- | --- | --- |

## History

### 2026-12-20 19:19 · Plan

- Dry run on 2026-12-20 (OpenSpec dry run, `crew check`, `crew migrate` on copies): the design's Context holds the results. `crew migrate` reads all three open ledgers since Crew's change `migrate-reading`.
- The change has no spec deltas (`skip_specs`): it changes no behavior of Bell Tower.

### 2026-12-20 19:55 · Build 1

- `before-crew/manifest.md`: 53 rows, 28 files copied from `93af759`, 25 generated OpenSpec files listed; every copy's hash equals the committed bytes. The PM spot-checked the count and one hash. Comparison started.

### 2026-12-20 19:56 · Analysis 1 blocked

- The analyzer stopped before any work: the identity differed. The cause was the PM: the brief's identity covers `openspec`, which holds the PM's own files, and the PM gave the identity from Build 1's hand-back, before its handoff was written and before the PM ticked 1.1 and wrote the ledger. Nothing else changed. The PM measured the identity again after this entry and started Analysis 2 with it; the PM makes no write in the change between the measurement and the hand-back.

### 2026-12-20 20:03 · Comparison

- 18 rows: In Crew 2, Bell Tower rule 7, Proposal for Crew 2, Drop 7. Two files outside the compared set still describe the old workflow: `docs/agent-workflow.md` and the main spec `repository-agent-workflow`. The PM checked CMP-001 (Crew's how-to names `.claude/settings.json`, which Bell Tower lacks) and CMP-011 (the hygiene rules are in Crew's role contract).

### 2026-12-20 20:55 · Decisions and plan update

- The PM updated the proposal, design decisions 3 to 5, tasks (new 3.2, 4.2, 6.2; renumbered), the brief (paths; the identity now covers `docs`) and `.openspec.yaml` (`retire_capabilities: true`, no `skip_specs`), and wrote the delta that removes the 13 requirements of `repository-agent-workflow`.

## Follow-ups

| ID | What | Moved to |
| --- | --- | --- |
| CMP-005 | The profile template names the project's follow-up list, and says what the PM does with no roadmap | Crew's roadmap, small changes (at the close) |
| CMP-006 | Specialists read the profile's Product rules, or the template says where specialist rules go | Crew's roadmap, small changes (at the close) |
| PM | Crew's how-to and README wait for the exact Codex `AGENTS.md` line; the pilot's line goes back to Crew | Crew's roadmap, small changes (at the close) |
| CMP-016 | Bell Tower's `scripts/review-identity.ps1` and its tests are unused after the move | A later Bell Tower change |

## Completion

- Current reports: none yet
- Acceptance: not started
- Findings: none yet
- Gaps not verified: not known yet
- Commit: not yet committed, and its CI run: not run
- OpenSpec tasks: none done
