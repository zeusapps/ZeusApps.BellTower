<!--
Saved by the orchestrator. Reviewer: code-analyzer subagent (AN-R1). Client: Claude Code 2.1.333, Agent SDK subagent, auto mode. Model: claude-opus-5-5.
Refusal: the client refused the analyzer's native write of this report path (known restriction, see docs/agent-workflow.md#known-client-restrictions). Text below is the analyzer's returned report, verbatim.
-->

# Analysis report: quiet-viewed-waits / round 1 (AN-R1)

## Review target

- Reviewer / role: independent analyzer subagent / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.333 / Agent SDK subagent, auto mode / claude-opus-5-5
- Date: 2026-12-01T15:57Z
- Change root / assignment: `openspec/changes/quiet-viewed-waits` / AN-R1
- Task and requirement references: tasks 1.1, 1.2, 2.1, 2.2 in [tasks.md](../tasks.md); [design.md](../design.md) decisions "Keep `RequiresAttention`; add `IsViewed`" and "Navigation source instead of `hideTimer`"; [attention-reminders spec](../specs/attention-reminders/spec.md) (Idle-gated reminder eligibility, Escalation eligibility interface), [attention-notifications spec](../specs/attention-notifications/spec.md) (Viewed wait timer), [app-window spec](../specs/app-window/spec.md) (Sessions grouping, Go to session)
- Scope and relevant neighboring paths: the 12 changed files under `src`, `tests`, `README.md` and `docs`. Neighbors read: `src/BellTower/Tray/SessionViewFactory.cs`, `src/BellTower/Tray/Shell/SessionCardViewModel.cs`, `src/BellTower/Tray/Shell/SessionsViewModel.cs`, `src/BellTower/Cli/FocusCommand.cs`, `src/BellTower/Core/SessionReducer.cs` (viewed carry-over), `StateStore.AdvanceReminders`/`Escalations`/`MarkViewed`, `TrayApplication.Tick`
- Baseline commit: 55f601f2d9e7008c7cd2f1bf545fafc1544e0b3e
- Implementation identity (before): `head=55f601f baseline=55f601f files=12 diff=b7a4c567fd88 untracked=0/e3b0c44298fc` (tracked diff SHA-256 `b7a4c567fd88b9f05e88d966539b795f34385c97575e1513168314335c4a717a`; manifest: the 12 `M` files listed in the assignment)
- Before/after identity: after the analysis, the same command printed `head=55f601f baseline=55f601f files=12 diff=b7a4c567fd88 untracked=0/e3b0c44298fc`. The two are identical; the target was not changed.
- Prior reports / rechecked findings: none

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Duplication: viewed rule | `rg ViewedEpisode\|IsViewed` over `src` | `IsViewed` is used in ReminderPolicy, SessionPresentation and StateStore. `SessionViewFactory.cs:17` keeps its own `ViewedEpisode == Episode` | ANALYSIS-003 |
| Duplication: reminder eligibility | Read `ReminderPolicy.Advance` and `StateStore.AdvanceReminders`/`Escalations`/`IsCurrentActionable` | The live eligibility predicate is written twice. The viewed exclusion is in the active set and the persisted cross-check, but not in the retained set | ANALYSIS-001, ANALYSIS-002 |
| Question: `!persisted.IsViewed` in `IsCurrentActionable` | Traced the production path `Tick -> store.AdvanceReminders(live, ...)` with `retained` built at `StateStore.cs:45` | The term is not a separate copy of policy. It is currently the only thing that hides a viewed episode's escalation, because production keeps the receipt | ANALYSIS-001 |
| Complexity: `Headline` | Read `SessionPresentation.cs:68-89` | Two waiting branches choose the same reason or unverified text | ANALYSIS-004 |
| Simplification: `NavigationSource.Cli` | `rg NavigationOutcome\|MarkViewed`; read `Cli/FocusCommand.cs` | CLI focus goes through `SessionCatalog.FocusAsync` and never calls `ApplyViewed`. Only tests reach `Cli` | ANALYSIS-005 |
| Architecture | Judged against the layer list in `docs/development.md` | `IsViewed` is in Core `SessionState`. The enum is in Tray, next to its only consumer. No IO or UI code in Core | No drift |
| Claude Code / Codex parity | Read the changed code and tests | No provider branch was added. Viewed state is kept per session key. The new `ReminderPolicyTests` and `SessionPresentationTests` cases are provider theories. The `NavigationOutcomeTests` theory over the navigation source tests provider-neutral policy, and the shared-backend test is still a provider theory | No parity gap and no per-provider copy of policy; both clients checked by reading the code |
| Tests | Read the tests | One test per behavior. The old mixed-provider test no longer asserts that a viewed wait still reminds. No duplicate test in another layer. The new Core test asserts receipt removal only on the `retainedEpisodes: null` path, which production does not use (ANALYSIS-001) | Covered under ANALYSIS-001; `Cli` rows under ANALYSIS-005 |
| Performance | Read the code | `IsViewed` is one string comparison. `Headline` and `GroupOf` add constant-time checks per card per refresh | No findings. Nothing measured; no hypothesis worth measuring |
| Format | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <10 changed .cs files>` | exit 0 | Passed |
| Build / tests | not run | QA-R1 owns the functional checks, and a parallel build could compete for the same outputs | Not performed |

## Findings

### ANALYSIS-001: A viewed episode keeps its reminder receipt and escalation record in production; two mechanisms hide it

- Severity: warning
- Related task / requirement: 1.1; attention-reminders "Escalation eligibility interface" (viewed scenario); design "Keep `RequiresAttention`; add `IsViewed`"
- Locations: `src/BellTower/IO/StateStore.cs:45-46` (retained set), `src/BellTower/IO/StateStore.cs:79` (`!persisted.IsViewed`), `src/BellTower/Core/ReminderPolicy.cs:64-72`, `tests/BellTower.Tests/Core/ReminderPolicyTests.cs:63-83` (at the reviewed identity)
- Observation:
  - The design says that excluding a viewed episode from the active set "drops its receipt and escalation record through the existing cleanup". That is only true when `retainedEpisodes` is null, which is the path the new Core test uses.
  - Production calls `ReminderPolicy.Advance` through `StateStore.AdvanceReminders`. That call passes a retained set that holds every non-ended, unacknowledged episode (`StateStore.cs:45`). A viewed episode is in that set.
  - So `ReminderPolicy.cs:70` keeps the viewed episode's receipt, including any escalation, until the episode changes or the session ends. No reminder plays, because the episode is not in the active set.
  - The escalation is hidden from `Escalations` only by the `!persisted.IsViewed` term the developer added to `IsCurrentActionable`. That term is therefore not duplicated policy, and it cannot simply be removed. It is a second mechanism doing the job the design gives to cleanup.
  - The Core test asserts `Assert.Empty(state.ReminderReceipts)`, which production does not do.
  - Acknowledgment, the existing precedent, is excluded in both places: in the retained set (`AcknowledgedEpisode != Episode`) and in the persisted cross-check.
- Proposed improvement and benefit:
  - Add `&& !session.IsViewed` to the retained predicate at `StateStore.cs:45`, the same way acknowledged episodes are excluded. Production then drops the receipt and record as the design says and the Core test asserts. This is a one-line change.
  - Keep `!persisted.IsViewed` in `IsCurrentActionable`. Like the acknowledged term next to it, it hides the record immediately if `Escalations` runs before the next advance.
  - Optional: give `SessionState` one member meaning "the user settled this episode" (acknowledged or viewed), and use it in both StateStore predicates so the next change edits one place.
- Behavior-preservation risks: The retained set also keeps receipts through temporary verification gaps. Dropping a viewed receipt is still safe, because viewed state never reverts for the same episode: `SessionReducer.cs:102,185` carries `Viewed` per wait, and a new episode gets a new receipt key. No ordinal or deadline that could be needed again is lost. Reminders and escalation exposure for unviewed episodes do not change.
- Evidence type: source observation (path traced, not executed)
- Verification / measurement plan: Read `StateStore.cs:45` after the fix. Optionally run the existing store-level reminder tests (`EscalationIsPersistedBeforeScheduledAudioAndRevokedByAcknowledgment`, `TemporaryVerificationGapRetainsReceiptAndCandidateButSuspendsExposure`) to check for regressions. No new test is needed for this alone.
- Relationship: none

### ANALYSIS-002: The live reminder eligibility predicate is written twice

- Severity: suggestion
- Related task / requirement: 1.1
- Locations: `src/BellTower/Core/ReminderPolicy.cs:64`, `src/BellTower/IO/StateStore.cs:77`
- Observation: `AttachmentHealth == "verified-live" && RequiresAttention(now) && Episode is not null && Reason is not null` is both the active-set filter in Core and the live half of `IsCurrentActionable` in IO. This copy existed before the change. The change then extended the two copies differently: Core checks `!IsViewed` on the live session, and IO checks it only on the persisted session. This is the usual risk of copies; the rule now has a different shape in each place.
- Proposed improvement and benefit: Add `public static bool ReminderPolicy.IsEligible(SessionState session, DateTimeOffset now)`, including `!IsViewed`. Use it as the active-set filter and as the first clause of `IsCurrentActionable`. Keep the persisted cross-checks, which guard against a stale snapshot, in IO. This removes one copy (about one line net) and keeps eligibility policy only in Core, where `docs/development.md` puts attention policy.
- Behavior-preservation risks: None at runtime. The two expressions are the same apart from the viewed term, which both paths should apply.
- Evidence type: source observation
- Verification / measurement plan: Build, then run the existing `ReminderPolicyTests`.
- Relationship: related to ANALYSIS-001 (same predicates)

### ANALYSIS-003: The chip view keeps its own copy of the viewed rule, the wait start and the waiting predicate

- Severity: suggestion
- Related task / requirement: 1.2; design "one shared notion of viewed in Core"
- Locations: `src/BellTower/Tray/SessionViewFactory.cs:10,15-17`, `src/BellTower/Core/SessionPresentation.cs:59-63`
- Observation: The chip timer is `session.ViewedEpisode == session.Episode ? "" : Elapsed(unverified ? UnverifiedSince : Since)`, and chips are filtered by `RequiresAttention(now) || PossiblyWaiting(now)`. After this change, `SessionPresentation.WaitingSince` expresses the same timer rule: no start when viewed, otherwise `Since` or `UnverifiedSince`. The private `SessionPresentation.IsWaiting` is the same filter. So "a viewed wait has no timer" is now written in two places, one with `IsViewed` and one with a raw comparison.
- Proposed improvement and benefit:
  - In `Chips`, compute the timer as `SessionPresentation.WaitingSince(session, now) is { } since ? AlertPolicy.Elapsed(since, now) : ""`.
  - Make `IsWaiting` public, either on `SessionPresentation` or as `SessionState.IsWaiting(now)`, and use it as the chip filter. The `Unverified` expression in `SessionCardViewModel.cs:109` could reuse it as well.
  - The strip, cards and grouping then share one timer rule and one waiting rule, for about three lines changed.
- Behavior-preservation risks: The old and new code differ only when a due session has a null `Episode`. The old comparison hides the timer in that case, and `IsViewed` would show it. `ChipView` already asserts `Episode!` there, so the case is not expected.
- Evidence type: source observation
- Verification / measurement plan: Run the existing chip tests and `SessionPresentationTests`. During the task 3.2 live check, confirm that a viewed chip has no timer and an unviewed chip has one.
- Relationship: none

### ANALYSIS-004: `Headline` has two waiting branches that pick the same text

- Severity: suggestion
- Related task / requirement: 1.2
- Locations: `src/BellTower/Core/SessionPresentation.cs:68-80`
- Observation: Both waiting branches pick `Capitalize(ReasonText)` or `UnverifiedWaitText` by `RequiresAttention(now)`. One branch is for a wait with a timer and the new one is for a viewed wait. Only the elapsed-time suffix differs.
- Proposed improvement and benefit: Use a single `if (IsWaiting(session, now))` branch. It picks the text once and appends `", waiting " + elapsed` or `" Waiting " + elapsed` only when `WaitingSince` is not null. That leaves one branch and one place for the reason text. This is optional and of low value.
- Behavior-preservation risks: The exact headline strings must stay the same. `SessionPresentationTests` checks them.
- Evidence type: source observation
- Verification / measurement plan: Run the existing `SessionPresentationTests`.
- Relationship: can be done together with ANALYSIS-003

### ANALYSIS-005: `NavigationSource.Cli` and the source check in `ApplyViewed` are unreachable

- Severity: suggestion
- Related task / requirement: 2.1; design "Navigation source instead of `hideTimer`"
- Locations: `src/BellTower/Tray/NavigationOutcome.cs:7-12,22-24`, `src/BellTower/Tray/TrayApplication.cs:87,120,328-378`, `src/BellTower/Cli/FocusCommand.cs:14`, `tests/BellTower.Tests/Tray/NavigationOutcomeTests.cs:43-57,110-111`
- Observation:
  - The only production callers pass `Chip` (the strip) or `Window` (the Sessions page), and both mark the episode viewed.
  - CLI `focus` uses `SessionCatalog.FocusAsync` and never reaches `NavigationOutcome.ApplyViewed`. The spec's guarantee that CLI navigation does not mark an episode viewed therefore holds by structure.
  - `source == NavigationSource.Cli` in `ApplyViewed` guards a path that no caller takes, and the `Cli` test rows test only that guard.
  - In production, `source` now has one real job: choosing where the notice is anchored in `TrayApplication.Navigate`.
- Proposed improvement and benefit: Keeping `Cli` is acceptable. It costs one enum member, one condition and two test rows, and it matches the design text. The simplest version would:
  - drop `Cli`;
  - remove `source` from `ApplyViewed` and `MarkViewed`;
  - keep a two-value `NavigationSource { Chip, Window }` only to choose the anchor;
  - drop the `Cli` row (`NavigationOutcomeTests.cs:46`) and the `Cli` assertion in the shared-backend test (`:110-111`);
  - update the design by one line.

  That removes a safeguard, and its tests, for a path the user cannot hit. This is a triage decision, not a defect.
- Behavior-preservation risks: None at runtime. If a future CLI path goes through the tray's `Navigate`, its marking behavior would need an explicit choice.
- Evidence type: source observation
- Verification / measurement plan: Check that `rg NavigationOutcome src` shows only tray callers. Build, then run `NavigationOutcomeTests`.
- Relationship: none

## Re-verification

None assigned.

## Assessment and limitations

- Coverage: I read all 12 changed files and the neighboring files listed above, for Claude Code and Codex alike. The shared Core `IsViewed` design is followed for reminders, grouping, wait start and headline, and `RequiresAttention` is unchanged. No provider-specific policy was added and I found no parity gap. The tests follow one test per behavior and use provider theories.
- On the question about `StateStore.IsCurrentActionable`: the added `!persisted.IsViewed` is a check against the persisted state, of the same kind as the acknowledged term beside it. It is not a second copy of policy. It matters only because the retained set does not exclude viewed episodes (ANALYSIS-001). The real duplicate is the live eligibility predicate (ANALYSIS-002).
- On `NavigationSource.Cli`: acceptable as is; removing it is optional (ANALYSIS-005).
- Minor note, not a finding: the comment above `GroupOf` (`SessionPresentation.cs:51`) still says Needs you holds every confirmed or unverified wait and does not mention viewed waits going to Idle. Update it if ANALYSIS-003 or ANALYSIS-004 touches that code.
- Checks: the verify-only format check on the changed `.cs` files passed. I did not run the build or tests, because QA-R1 owns them. I made no performance measurements, and none are warranted.
- Writes: none. My write of the report file was refused by the client, so the text is returned inline for the orchestrator to save. The target identity is the same before and after.
