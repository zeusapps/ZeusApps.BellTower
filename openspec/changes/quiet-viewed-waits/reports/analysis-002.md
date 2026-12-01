<!--
Saved by the orchestrator. Reviewer: code-analyzer subagent (recheck of ANALYSIS-001). Client: Claude Code 2.1.333, Agent SDK subagent, auto mode. Model: claude-opus-5-5.
Refusal: the client refused the analyzer's native write of this report path ("Subagents should return findings as text"; known restriction, see docs/agent-workflow.md#known-client-restrictions). Text below is the analyzer's returned report, verbatim.
-->

# Analysis report: quiet-viewed-waits / round 2 (recheck of ANALYSIS-001)

## Review target

- Reviewer / role: independent analyzer subagent / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code (Agent SDK subagent, auto mode; I did not query the version again, it is the one recorded in round 1) / claude-opus-5-5
- Date: 2026-12-01 (UTC)
- Change root / assignment: `openspec/changes/quiet-viewed-waits` / recheck of ANALYSIS-001 plus regression in the touched code (light review)
- Task and requirement references:
  - task 1.1 in [tasks.md](../tasks.md)
  - [design.md](../design.md), decision "Keep `RequiresAttention`; add `IsViewed`"
  - [attention-reminders spec](../specs/attention-reminders/spec.md), "Escalation eligibility interface" (viewed scenario)
- Scope and relevant neighboring paths:
  - In scope:
    - `src/BellTower/IO/StateStore.cs` (`AdvanceReminders`, `Escalations`, `IsCurrentActionable`, `MarkViewed`)
    - `src/BellTower/Core/SessionPresentation.cs` (the comment above `GroupOf`)
  - Neighbors read:
    - `src/BellTower/Core/ReminderPolicy.cs` (active set and receipt cleanup)
    - `src/BellTower/Core/SessionState.cs` (`IsViewed`)
    - `tests/BellTower.Tests/Core/ReminderPolicyTests.cs` (viewed theory)
- Baseline commit: 55f601f2d9e7008c7cd2f1bf545fafc1544e0b3e
- Implementation identity (before):
  - Summary: `head=55f601f baseline=55f601f files=12 diff=6b7367fa7f82 untracked=0/e3b0c44298fc`. It matches the expected summary.
  - Tracked diff SHA-256: `6b7367fa7f82bac26f854b1510c7b81208cee16b10e19955fae7d1fd23bb56c1`.
  - Manifest: the same 12 `M` files as round 1.
- Before/after identity: after the analysis, the same command printed `head=55f601f baseline=55f601f files=12 diff=6b7367fa7f82 untracked=0/e3b0c44298fc`. The two are identical, so the target was not changed.
- Prior reports / rechecked findings: [analysis-001.md](analysis-001.md) / ANALYSIS-001

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| ANALYSIS-001 fix | Read `git diff 55f601f -- src/BellTower/IO/StateStore.cs` | The retained predicate at `StateStore.cs:45` now ends with `&& !session.IsViewed`, next to `AcknowledgedEpisode != Episode`. `!persisted.IsViewed` is still in `IsCurrentActionable` (`StateStore.cs:79`) | Applied as recommended |
| Production path | Traced `AdvanceReminders` -> `ReminderPolicy.Advance(..., retained)` -> the cleanup loop (`ReminderPolicy.cs:67-75`) | `retained` is built from the persisted `state.Sessions`, where `MarkViewed` (`StateStore.cs:150-159`) writes `ViewedEpisode`. A viewed episode's key is no longer in `retained`, so its receipt is removed, including any `Escalation`, and the state is saved. The episode is also left out of the active set (`ReminderPolicy.cs:64`), so no new receipt is created | Production now drops the receipt and the escalation record, as the design and the Core test say |
| Escalation shown before the next advance | Read `Escalations` and `IsCurrentActionable` | `!persisted.IsViewed` still hides a viewed episode's record if `Escalations` runs after `MarkViewed` and before the next advance | Kept, like the acknowledged check next to it |
| Regression: unviewed episodes | Compared the retained and active predicates before and after | `IsViewed` is false for an unviewed episode, so both sets are unchanged | No change |
| Regression: temporary verification gaps | Read the retained predicate | It still keeps every non-ended, unacknowledged, unviewed episode whatever its `AttachmentHealth`, so a receipt survives a gap as before. Only viewed episodes are dropped. Viewed state does not revert for the same episode, and a new episode gets a new key | No change to how gaps keep receipts |
| Claude Code / Codex parity | Read the changed code | The predicate does not depend on the provider: it works per session key and adds no provider branch. The Core viewed theory runs for `claude` and for `codex` | Same behavior for both clients (by reading the code) |
| `GroupOf` comment | Read `SessionPresentation.cs:51` | It now says Needs you holds waits that are not viewed and Idle holds viewed waits, which matches the code | Comment is correct |
| Format | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include src/BellTower/IO/StateStore.cs src/BellTower/Core/SessionPresentation.cs` | exit 0 | Passed |
| Build / tests | not run | QA owns the functional checks, and a parallel build could compete for the same outputs. This is a light review of a one-line predicate change | Not performed |

## Findings

**No findings.** I used none of the reserved IDs ANALYSIS-020 to ANALYSIS-029.

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-001 | `head=55f601f baseline=55f601f files=12 diff=6b7367fa7f82 untracked=0/e3b0c44298fc` | Source trace from `StateStore.AdvanceReminders` (`StateStore.cs:45`) to the cleanup in `ReminderPolicy.Advance` (`ReminderPolicy.cs:67-75`). A viewed episode is left out of the retained set, so production now drops its receipt and escalation record. That matches the Core test `ViewedEpisodeNeverRemindsAndLosesItsEscalationButANewEpisodeRemindsNormally`. `!persisted.IsViewed` remains in `IsCurrentActionable`. Unviewed episodes and receipts kept through verification gaps are unchanged. The behavior is the same for Claude Code and Codex | verified (source observation; not executed) |

## Assessment and limitations

- Scope: only ANALYSIS-001, plus regression in `StateStore.cs` and the `GroupOf` comment. As the recheck rules require, I raised no new suggestions.
- I did not recheck ANALYSIS-002 to ANALYSIS-005; they were outside this assignment.
- The evidence is a trace through the source. I did not run the build or the store reminder tests; QA owns them.
- Writes: I tried to write only this report, and the client refused it. The target identity is the same before and after.
