<!-- Saved by the orchestrator from the reviewer's returned text. Reviewer: code-analyzer subagent (ANALYSIS-002); client Claude Code 2.1.332; mode subagent, auto mode; model claude-opus-5-5. Refusal: the client refused the reviewer's write of reports/analysis-002.md (the reviewer returned "The client refused my write of `reports/analysis-002.md`"; no further refusal text was given). -->

```
status: partial
role / client / model: code-analyzer / Claude Code 2.1.332 (subagent, auto mode) / claude-opus-5-5
task / finding IDs: tasks 1.1-5.2; new ANALYSIS-100 (warning), ANALYSIS-101 to ANALYSIS-106 (suggestions)
changed or report paths: none written; assigned path openspec/changes/simplify-b-compatibility-layers/reports/analysis-002.md (write refused, report inline below)
checks: git grep -n "Inbox\|\"event\"" -- src tests tools -> passed (no matches); review-identity before and after -> passed (identical); dotnet build / dotnet test / format verify -> not run (QA-002 is running on the same target and bin/obj outputs; static analysis only)
target identity: before head=758464d baseline=758464d files=137 diff=92705414fe76 untracked=6/63e81e183207; after head=758464d baseline=758464d files=137 diff=92705414fe76 untracked=6/63e81e183207
limitations / decisions needed: the client refused the report write, so the report is inline below and the orchestrator saves it. Performance points are unmeasured hypotheses. Decisions: ANALYSIS-106, whether to keep one drain-batch ordering test; ANALYSIS-101, whether doctor keeps an "unverified" wait field.
next: orchestrator saves the report and triages; ANALYSIS-100 to the developer before closing task 5.2; the rest can be deferred.
```

---

# Analysis report: simplify-b-compatibility-layers / ANALYSIS-002

## Review target

- Reviewer / role: code-analyzer subagent (assignment ANALYSIS-002) / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.332 / subagent, auto mode / claude-opus-5-5
- Date: 2026-11-29 (UTC)
- Change root / assignment: `openspec/changes/simplify-b-compatibility-layers` / ANALYSIS-002
- Task and requirement references: tasks 1.1 to 5.2 ([tasks](../tasks.md)), [design](../design.md) decisions 1 to 7 (decision 6 includes the orchestrator decisions), [session-tracking delta](../specs/session-tracking/spec.md), [attention-notifications delta](../specs/attention-notifications/spec.md), developer handoff [implementation-001](../evidence/implementation-001.md) and [test-size](../evidence/test-size.md)
- Scope and relevant neighboring paths: `src/BellTower/Core` (`Attachment`, `AttachmentEvidence`, `AttachmentHealth`, `ConversationLifecycle`, `NativeAdoption`, `SessionReducer`, `SessionState`, `WaitState`, `Observation`), `src/BellTower/IO` (`StateStore`, `StateSnapshotStore`, `LeftoverFiles`, `RefreshHealth`, `LocalLog`, `AttachmentStore`, `IdentityStore`, `AtomicFile`), `src/BellTower/Providers` (`CaptureConsumer`, `CaptureAdoption`, `ClaudeDeclineWatcher`, `OpenSpecSelectionObserver`), `src/BellTower/Sessions` (`CodexPermissionPump`, `AgentLauncher`, `AttachmentLifecycle`), `src/BellTower/Setup` (`HookCommandBuilder`, `IntegrationSetup`, `ProviderSettingsEditor`), `src/BellTower/Diagnostics`, `src/BellTower.Protocol`, `tools/BellTower.Ingress.Bench`, `tools/BellTower.Smoke`, `tools/BellTower.FieldAcceptance`, `tests/BellTower.Tests/{Core,IO,Providers,Testing}`, `docs/architecture.md`, `docs/attachment-health.md`, `docs/hook-ingress.md`
- Baseline commit: `758464d`
- Implementation identity: `./scripts/review-identity.ps1 -Baseline 758464d -Paths src tests tools docs openspec/changes/simplify-b-compatibility-layers/evidence` before the analysis: HEAD `758464d`, 137 changed files, tracked diff SHA-256 `92705414fe76e0844ad6534cd988aa6c9f3d5b19581a990abf693997dcb68aec`, 6 untracked files (`evidence/implementation-001.md` `951911c8…`, `evidence/test-size.md` `5044fc36…`, `src/BellTower/IO/LeftoverFiles.cs` `fcb85932…`, `tests/BellTower.Tests/Testing/AttachmentOwnership.cs` `c9a634eb…`, `tests/BellTower.Tests/Testing/HookCapture.cs` `cd227d85…`, `tests/BellTower.Tests/Testing/SelectionObserverExtensions.cs` `d4f4ee59…`). Summary: `head=758464d baseline=758464d files=137 diff=92705414fe76 untracked=6/63e81e183207`
- Before/after identity: after the analysis the same command printed `head=758464d baseline=758464d files=137 diff=92705414fe76 untracked=6/63e81e183207`. Identical; no unexpected mutation.
- Prior reports / rechecked findings: none (ANALYSIS-001 produced no report; its allocation is void)

Source locations below refer to the reviewed identity: baseline `758464d` plus the dirty tree with diff `92705414fe76`.

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Architecture: `Record` versus `Drain` | Read `StateStore.cs` with its baseline diff, `CaptureConsumer.Prepare`, `SessionReducer.Apply`, and all four `Record` producers | Both paths reduce through the same `SessionReducer.Apply` under the same `DataLock(paths, "state")`. `Record` is validate, read, apply, save. `Drain` adds the capture side effects (adoption, identity, selection, evidence), reconciliation and retention. No policy is duplicated. The `Validate` block is moved verbatim from the deleted `EventStore.Validate`, not copied. | Sound. Nothing to fix. `Validate` was considered for removal (in-process producers only) and kept: `WaitEvidenceTests.AFailedPublicationIsLoggedOncePerSessionAndNeverThrows` relies on it, and the decline watcher's `At` comes from transcript timestamps, so the future-time guard still has external input. |
| Architecture: in-tray producers | Read `CodexPermissionPump.SubmitConfirmation`, `ClaudeDeclineWatcher.Check`, `AgentLauncher`, `AttachmentLifecycle.Detach` | Claude (decline watcher) and Codex (runtime pump) producers use the same `Record` call. Both run on `Task.Run` and now wait up to 5 s for the state mutex, where `EventStore.Publish` took no lock. Both catch `IOException` and retry on a later tick (the pump logs `permission-confirmation-unavailable`; the watcher does not add the key to `published`). | Parity holds. Lock contention is a performance hypothesis, below. |
| Architecture: health representation | Read `Attachment.cs`, `AttachmentEvidence.cs`, `AttachmentHealth.cs`, `ConversationLifecycle.Reduce`, `StateStore.ReconcileAttachments`, `AttachmentStore.Adopt`, and the `Hosts` diffs | `AttachmentVerdict(Attachment, Health, UnverifiedSince)` cleanly separates the attachment record, which is saved when it changes, from the session-stored verdict. There is one caller (`StateStore.cs:181`). The anchor reset at `AttachmentHealth.cs:40-44` replaces the old per-attachment `UnverifiedSince` reset on replacement. The removed `Health == "unavailable"` checks in `Navigator`, `TerminalPresentationResolver` and `TerminalTitleService` each re-verify the live process on the same condition. `NativePresentation.IsAdoptedDirect` dropped `Ownership: "observed"`, which is implied by its `LifecycleOwner: AgentProcess` check. | Sound. Two leftovers: the label round trip (ANALYSIS-102) and the grace rule restated for a missing attachment (ANALYSIS-105). |
| Simplification: leftover legacy shapes | `grep -rniE "legacy\|older …\|predates\|budget\|\.bak\|inbox\|AdditionalData\|…"` over `src`, `tools` and `docs`. Traced `WaitState` construction (`grep "new WaitState("`) and `HumanConfirmation.Unverified` uses. | One production construction (`SessionReducer.cs:439`) always sets `Episode` and sets `Confirmation = Provisional` for permission and question waits. The null-episode and null-confirmation fallbacks remain. | ANALYSIS-101, ANALYSIS-104. `ChangeOrigin` and `SessionIdentity.Role` legacy items are `simplify-c` scope and are not raised. |
| Simplification: `RefreshHealth`, `LocalLog` | Read both files and the design decision 5 text | Bounding is duplicated (`RefreshHealth.cs:36`, `LocalLog.cs:22`). `LocalLog`'s rule comments contradict decision 5. `RefreshHealth.cs:38-41` is dead. | ANALYSIS-103 |
| Simplification: `LeftoverFiles` | Read `LeftoverFiles.cs`, its call in `TrayApplication.cs:60` and `StorageTests.LeftoversOfEarlierVersionsAreRemovedAtStartup`. Checked the baseline `.bak` producers (`git grep "\.bak" 758464d -- src`). | The patterns match exactly what the baseline wrote (`state.json.bak` and identity `.json.bak` only). The required cleanup is backed by task 3.2 and the design's migration plan. The installed older stable release keeps writing these files, so the cleanup stays useful while that release is supported. A failing `inbox/` delete skips the later deletes until the next start. | Acceptable as best effort; no finding under the no-overengineering rule. |
| Simplification: setup | Read `HookCommandBuilder`, `IntegrationSetup` and `ProviderSettingsEditor` diffs | `Hook(provider)` and `Build(verb, provider)` are now separate (hooks and status line). `Fast` is gone. The `IntegrationSetup.HookIngress` test seam follows the existing `RemoveTaskAction` precedent. | No finding. |
| Duplication: test helpers | Read `Testing/HookCapture.cs`, `AttachmentOwnership.cs`, `SelectionObserverExtensions.cs`, `HookSequence.cs`. Counted `CaptureFactory.Create` and `CaptureSpool.Write` uses in tests, plus the lines this change added (`git diff 758464d -- tests`). | `HookCapture.Deliver` is used 12 times and `Owned` 20 times. `SelectionObserverExtensions` keeps the removed production overload's signature as a test-side extension that goes through a real envelope (about 20 call sites unchanged). `LaunchConsumptionAllocationTests` re-implements `Deliver` inline. | Part of ANALYSIS-106. `SelectionObserverExtensions` is acceptable: it exercises the production envelope path. |
| Duplication: tests (rule 5.1) | Listed test names in `Core`, `IO` and `Providers` that differ only by provider. Counted `[Theory]`, `[Fact]` and provider literals per file. Read the candidate pairs. | Only one twin pair remains (`AutoApprovedNewRequestCannotReannounceAnOlderWait` and its Codex counterpart). Other provider-named tests cover provider-specific behavior: the Codex transient-flag versus stored runtime path, Claude credited delay, fixtures. There are several same-behavior duplicates within and across layers. | ANALYSIS-106 |
| Docs (task 5.2 acceptance) | Grepped `docs/*.md` for removed paths | `architecture.md` and `attachment-health.md` still describe removed paths as current. | ANALYSIS-100 |
| Parity | Per-area inspection above | Every removal is in shared code or applies alike to `HookAdapter`, `ClaudeDeclineWatcher` and `CodexPermissionPump`. The new tests are theories over the provider (`CorruptStateStartsEmpty…`, `EachProviderReportsItsOwnConfirmationSignal`). `MixedSimultaneousClaudeAndCodexSessionsAreDecidedIndependently` is kept. | No parity gap found. All checks above cover both Claude Code and Codex code paths by inspection; none ran a live client. |
| Performance | Inspection only | (1) `Record` reads and writes the whole `state.json` per observation, and the next `Drain` writes it again because of the `recorded` flag (`StateStore.cs:94`). The baseline wrote one small inbox file and the drain batched it. (2) Background producers now contend for the state mutex (5 s wait). (3) Compaction now runs on every drain over all ended sessions (`StateStore.cs:91`). `Compact` returns false for an already-compacted session, and `RepeatedStraysOnACompactedSession…NoSaveLoop` covers the save loop. | Hypotheses, not measured. Expected volume is a few in-tray observations per wait, decline or launch end, and one or two sessions per attachment, so none is worth code. If it is ever measured: time `Record` plus the following `Drain` on a `state.json` with 200 ended sessions, using a `Stopwatch` in a throwaway harness. |
| Task 4.1 verification | `git grep -n "Inbox\|\"event\"" -- src tests tools` | No matches (exit 0, empty). The remaining lower-case `inbox` locals are in ANALYSIS-104. | Passed |
| Build, test, format | Not run | QA-002 owns the functional checks and is assigned on the same target. A concurrent Release build or format load from this analysis could lock the same `bin/` and `obj/` outputs. | Not performed; static analysis only |

## Findings

### ANALYSIS-100: Docs still describe removed ingest, migration and extension-data paths as current

- Severity: warning
- Related task / requirement: 5.2 ("Verify that the docs no longer describe removed paths as current"); design decisions 1, 3 and 6
- Locations:
  - `docs/architecture.md:37`: "the shared adoption step (`CaptureAdoption`) that both ingestion paths call, the tray's `CaptureConsumer` over spooled envelopes and `bell-tower event` (`HookIngestor`) … so it applies to captures from an older hook image before setup is rerun", and "an observation recorded before the placeholder fields existed is replayed with that rule".
  - `docs/architecture.md:49`: "(this includes snapshots written before this policy, which are migrated as unverified and never newly announced)", and "`SessionState.EffectiveConfirmation` and `RequiresAttention` are the confirmed-eligibility contract used by reminders and escalation candidate tracking". `EffectiveConfirmation` has no production caller (see ANALYSIS-101).
  - `docs/attachment-health.md:18`: "Durable title/background opt-ins and unknown extension data remain intact", which describes the removed `HostTarget` and `Attachment` extension data.
- Observation: `HookIngestor`, the `event` command, the placeholder-field legacy replay, snapshot migration and attachment extension data are all removed in this change. `docs/hook-ingress.md`, `docs/development.md` and `docs/attachment-health.md:41` were updated correctly.
- Proposed improvement and benefit:
  - In `architecture.md:37`, describe one ingestion path (`CaptureConsumer`), and drop the older-hook-image clause and the "recorded before the placeholder fields existed" clause.
  - In `architecture.md:49`, drop the migration parenthesis, and name `RequiresAttention` alone (or the reminder code that is actually used) as the contract.
  - In `attachment-health.md:18`, drop "and unknown extension data".
  - Benefit: task 5.2 acceptance is met, and the docs match `docs/development.md`.
- Behavior-preservation risks: none (docs only).
- Evidence type: source observation
- Verification / measurement plan: `grep -nE "HookIngestor|bell-tower event|both ingestion paths|migrated as unverified|extension data remain" docs/architecture.md docs/attachment-health.md` returns nothing.
- Relationship: none

### ANALYSIS-101: Legacy wait-shape fallbacks remain; doctor's unverified wait count can no longer be non-zero

- Severity: suggestion
- Related task / requirement: 1.1 (remove "waits without an episode, timing-only snapshots"); design decision 1; attention-notifications delta
- Locations:
  - `src/BellTower/Core/SessionState.cs:39-46`: `EffectiveConfirmation`, with `wait.Confirmation ?? HumanConfirmation.Unverified` for permission and question waits.
  - `src/BellTower/Diagnostics/ConfirmationCoverageReporter.cs:92`: `Unverified = waits.Count(wait => wait.Confirmation == HumanConfirmation.Unverified)`.
  - `src/BellTower/Core/WaitState.cs:19` (`string? Episode = null`), `:22-23` (comment "A wait without an episode uses an opaque fallback"), `:30-36` (the `Episode ?? SHA-256(...)` fallback in `ConfirmationScopeId`).
  - `src/BellTower/Core/SessionReducer.cs:606` (`wait.Episode ?? fallbackEpisode`).
- Observation:
  - The only production construction of a wait (`SessionReducer.cs:439-442`) always passes `Episode = observation.Id` and sets `Confirmation = Provisional` for permission and question waits. Confirmation later only becomes `Confirmed`, so `HumanConfirmation.Unverified` is never stored.
  - After the change from `is null or Unverified` to `== Unverified` (correct for removing the null legacy shape), doctor's `confirmationCoverage.<provider>.waits.unverified` is always 0 for both providers.
  - The null-episode and null-confirmation fallbacks only served the removed legacy shapes.
  - `EffectiveConfirmation` has no production caller. Its only callers are `HumanWaitCorrectionTests.cs:332,500` and `CodexPermissionTests.cs:130`, even though its comment says "for reminders and diagnostics". It was test-only already at the baseline, so this is pre-existing, but it is the method that hosts the fallbacks.
- Proposed improvement and benefit, about 15 production lines:
  - Drop the always-zero `Unverified` counter from doctor.
  - Make `WaitState.Episode` required. That removes the hash fallback and `?? fallbackEpisode`, and touches only 3 test constructions.
  - Either delete `EffectiveConfirmation` and point its three test asserts at `IsConfirmed` or `RequiresAttention`, or keep it without the `?? Unverified` branches.
  - Keep the `HumanConfirmation.Unverified` member: enums are serialized as strings (`IO/Json.cs:13`), so it costs nothing, and the chip's "Unverified" wording is UI text, not the enum.
  - Benefit: one wait shape, as decision 1 intends, and no dead doctor output.
- Behavior-preservation risks:
  - A non-permission, non-question wait with a null `Confirmation` still means "Confirmed" (`SessionState.cs:45`), so keep that branch.
  - The doctor output loses one field. The developer already removed `ingressImage`, `budgetBytes` and `percentOfBudget` in the same way.
  - A `state.json` written by the older stable release with null-episode waits would fail the new required field. That reset is the accepted behavior (`StateSnapshotStore.Read` gives empty state).
- Evidence type: source observation
- Verification / measurement plan: build. The existing permission-wait, episode and `ConfirmationCoverageTests` theories (Claude Code and Codex) pass. `grep -n "Episode ??\|Confirmation ?? HumanConfirmation.Unverified" src` returns nothing.
- Relationship: ANALYSIS-100 (the doc claim about `EffectiveConfirmation`)

### ANALYSIS-102: The ownership label and the lifecycle owner are two vocabularies for one stored fact, with a round trip

- Severity: suggestion
- Related task / requirement: 2.1; design decision 2 ("Derive or remove `Attachment.Ownership`")
- Locations:
  - `src/BellTower/Core/Attachment.cs:8-16`: derived `Ownership` label from `LifecycleOwner`.
  - `src/BellTower/Core/AttachmentEvidence.cs:106-113`: `LifecycleFor(label, hasProcess)`, the inverse mapping.
  - `src/BellTower/Core/NativeAdoption.cs:88`: `LifecycleFor(captured.Ownership, captured.Process is not null)`, a label round trip.
  - `src/BellTower/Core/NativeAdoption.cs:106,146,208,228`: `Ownership == "managed"` comparisons.
  - `src/BellTower/Core/NativeAdoption.cs:247` and `src/BellTower/Hosts/AttachmentCapture.cs:133`: `LifecycleFor("observed"/"managed", …)` on literals.
  - `src/BellTower/Diagnostics/CaptureHealthReporter.cs:64`: the label as diagnostics output.
  - `tests/BellTower.Tests/Testing/AttachmentOwnership.cs`: `Owned(label)` keeps the label as the test vocabulary, with 20 call sites.
- Observation:
  - After this change, the only stored fact is `Evidence.LifecycleOwner`. Production converts it to a label and back.
  - `NativeAdoption.cs:88` equals `AttachmentEvidence.Of(captured).LifecycleOwner`, except that an `AgentProcess` owner without a process maps to `Unknown`.
  - The literal conversions at `:247` and in `AttachmentCapture.cs:133` are the constants `LifecycleOwners.AgentProcess` and `LifecycleOwners.BellTower` (or `AgentProcess` when an agent process is known).
- Proposed improvement and benefit:
  - Keep `Ownership` only as the diagnostics label.
  - Compare `AttachmentEvidence.Of(x).LifecycleOwner == LifecycleOwners.BellTower` in `NativeAdoption`.
  - Write constants at capture time.
  - Delete `LifecycleFor` (about 8 lines). Let the test helper take a `LifecycleOwners` value, or drop it in favor of setting `Evidence` directly.
  - Benefit: one vocabulary for ownership in policy code, and no inverse table to keep in sync.
- Behavior-preservation risks:
  - Keep the "observed without a process is unknown" rule at `NativeAdoption.cs:88` and `AttachmentCapture.cs:133`, which today comes from `hasProcess`.
  - `Of` discards evidence of another generation, and `Ownership` inherits that. Comparisons must go through `Of`, not raw `Evidence`.
- Evidence type: source observation
- Verification / measurement plan: build. `NativeAdoptionTests`, `PlaceholderAdoptionTests`, `ConversationLifecycleTests` and `AttachmentHealthTests` (provider theories) pass unchanged except for the helper's argument.
- Relationship: none

### ANALYSIS-103: `RefreshHealth` and `LocalLog` restate one bounding rule, and `LocalLog`'s rule comments contradict decision 5

- Severity: suggestion
- Related task / requirement: 3.4; design decision 5
- Locations:
  - `src/BellTower/IO/RefreshHealth.cs:36`: strips control characters and caps at 200.
  - `src/BellTower/IO/LocalLog.cs:22`: the same strip and the same 200 cap.
  - `src/BellTower/IO/LocalLog.cs:7`: "The caller sanitizes paths out of the reason".
  - `src/BellTower/IO/LocalLog.cs:15`: "never pass raw exception messages".
  - `src/BellTower/IO/RefreshHealth.cs:38-41`: dead reset.
- Observation:
  - Decision 5 removes masking. `RefreshHealth` now passes the exception message, which may contain paths, to `LocalLog`. That breaks the two rules `LocalLog` still states. This is a contradictory rule, not wording.
  - The same bound is implemented twice.
  - `loggedReason` is null whenever `record.FailingSince` is null: it starts null, and `Succeeded` resets it whenever it clears `FailingSince`. So the `if (record?.FailingSince is null) loggedReason = null;` block never changes state. `RefreshHealth` is 86 lines against the design's "about 50".
- Proposed improvement and benefit:
  - Reword the two `LocalLog` comments to the new rule: the reason is bounded here, and local logs may contain paths.
  - Keep one bounding helper. For example, `RefreshHealth` can keep its bound for the persisted record and `LocalLog` its own for other callers, both through a shared static method.
  - Delete lines 38-41.
  - Benefit: removes a contradictory rule a future change would follow, and about 6 lines.
- Behavior-preservation risks: none for the log content. `RefreshHealthTests.ARestartedTrayRecovers…AndTheReasonIsBounded` still holds the bound.
- Evidence type: source observation
- Verification / measurement plan: the three `RefreshHealthTests` and `StateReporterTests` pass.
- Relationship: none

### ANALYSIS-104: Names, comments and a parameter left from the removed inbox, legacy chain and older producers

- Severity: suggestion
- Related task / requirement: 4.1; design decision 6
- Locations:
  - Local variables named `inbox` that hold the live capture spool (`CaptureProtocol.SpoolName`), 29 occurrences:
    - `src/BellTower/Providers/CaptureConsumer.cs:29`
    - `src/BellTower.Protocol/CaptureSpool.cs:8`
    - `src/BellTower/Diagnostics/CaptureHealthReporter.cs:23`
    - `src/BellTower/Setup/ProviderHookProbe.cs:264`
    - `tools/BellTower.FieldAcceptance/Scenarios/PackagedHookBenchmarkScenario.cs:20,72`
    - `tools/BellTower.FieldAcceptance/Harness/CaptureObserver.cs`
    - `tools/BellTower.Ingress.Bench/Program.cs:151`
  - `src/BellTower/Hosts/AttachmentCapture.cs:111`: the comment "(the consumer applies the same rule to older producers)".
  - `tools/BellTower.Ingress.Bench/Program.cs:296,300,303,340`: the `requireSilent` parameter, which every caller now passes as `true`.
  - `tools/BellTower.Ingress.Bench/Program.cs:339`: the comment "both paths must return neutral JSON".
- Observation:
  - The decision-6 rename stopped at the constant. In the same tree, `inbox` now names only the legacy folder that `LeftoverFiles.cs:13` deletes, so the two meanings sit side by side.
  - The older-producer comment and the bench's two-path parameter and comment describe the removed legacy control leg and producers.
- Proposed improvement and benefit:
  - Rename the locals to `spool`.
  - Drop the clause from the `AttachmentCapture` comment.
  - Remove `requireSilent` and its branch, and reword the comment.
  - Benefit: no reader confuses the spool with the deleted inbox. This is a mechanical change of about 35 lines.
- Behavior-preservation risks: none (local names, comments, and a parameter that is constant at every call).
- Evidence type: source observation
- Verification / measurement plan: build. `grep -rn "\binbox\b" src tools --include=*.cs` lists only `LeftoverFiles.cs`.
- Relationship: none

### ANALYSIS-105: The unavailable-after-grace rule is restated in `StateStore` for a missing attachment

- Severity: suggestion
- Related task / requirement: 2.1; design decision 2
- Locations:
  - `src/BellTower/IO/StateStore.cs:186-188`: the `?? session.AttachmentUnverifiedSince ?? now`, `now - since >= grace ? "unavailable" : "unverified"` and `effectiveSince` normalization.
  - `src/BellTower/Core/AttachmentHealth.cs:59-60`: the same rule for a present attachment.
- Observation:
  - `Evaluate` now takes the session's previous health and anchor, so it owns stickiness. `StateStore` still applies its own copy of the grace rule when the attachment record is missing.
  - The `effectiveSince` line exists only to undo the `?? now` fallback when the verdict is `verified-live`.
  - The copy is pre-existing, but this change made folding it straightforward.
- Proposed improvement and benefit:
  - Let `AttachmentHealth` produce the verdict for a missing attachment from the previous health and anchor (for example, an `Evaluate` overload or a nullable attachment). `ReconcileAttachments` then copies `verdict.Health` and `verdict.UnverifiedSince` without `??` chains.
  - Benefit: the grace and stickiness rule lives in `Core` once. `StateStore` drops about 4 lines and its own health policy, in line with `docs/development.md` layering (policy in `Core`, persistence in `IO`).
- Behavior-preservation risks: a missing attachment must keep its current result. The anchor is the session's anchor, or now. There is no `RegisteredAt`, and it never becomes `verified-live`.
- Evidence type: source observation
- Verification / measurement plan: the `AttachmentHealthTests` theories (Claude Code and Codex) pass. One existing missing-attachment case, if present, still gives `unverified` then `unavailable` after the grace. No new test is requested.
- Relationship: none

### ANALYSIS-106: Remaining duplicate tests and one re-implemented capture helper (task 5.1 remainder)

- Severity: suggestion
- Related task / requirement: 5.1; design decision 7; project-facts "Tests"
- Locations:
  - Config unknown-field survival is tested three times:
    - `tests/BellTower.Tests/IO/StorageTests.cs:111` (`UnknownFieldsOfTheUsersConfigurationAndIdentitySurviveAReadAndWrite`, its config half)
    - `:137` (`MicrophoneVoiceSettingDefaults…OrUnknownFields`, the `futureSetting` assert)
    - `:152` (`ReminderDefaultsAndSettingsReloadPreserveUnknownConfiguration`)
  - `tests/BellTower.Tests/IO/BoundedStateTests.cs:251-298` (`ABacklogLargerThanOneBatchStillTracksALateResumeAfterTheEndHasBeenCompacted`, about 50 lines with its own `Queue` helper). It was written for the backlog compaction gate, which this change removes. What it asserts now (a late resume after a compacted end revives the session) is the reducer policy covered by `:209` (`CompactionFloorsAtTheEndSoALateResume…`) and `:326` (`AResumeDrainedAfterAStrayPrompt…`), re-tested through the drain and batch layer.
  - The twin pair `tests/BellTower.Tests/Core/PermissionNotificationTests.cs:210` (`AutoApprovedNewRequestCannotReannounceAnOlderWait`, Claude) and `tests/BellTower.Tests/Core/HumanWaitCorrectionTests.cs:60` (`CodexAutoApprovedNewRequestCannotReannounceAnOlderWait`).
  - `tests/BellTower.Tests/IO/LaunchConsumptionAllocationTests.cs` (the added inline parse, envelope, spool and drain sequence, about 5 lines). It re-implements `Testing/HookCapture.Deliver` with a different attachment.
- Observation:
  - The twin's shared behavior is the same: an older confirmed wait, then a newer auto-approved request, with the episode kept and no announcement. `PermissionNotificationTests.cs:26` already has the provider-aware `Confirm(state, provider, …)` helper that the file's other theories use.
  - Only the Codex test's continuing-positive-status step (runtime confirmation with scope `Id(1), Id(3)`) is Codex-specific. The developer's reason for not merging (the extra runtime path) covers that step only.
- Proposed improvement and benefit:
  - Keep the identity half of the new unknown-field test and drop its config half, or drop the two older `futureSetting` asserts.
  - Delete the backlog test, unless the orchestrator wants one drain-batch ordering test. In that case keep it and delete the reducer-level duplicate instead.
  - Make the auto-approved test one theory over the provider, using `Confirm`, and keep a short Codex-only test for the continuing-status step.
  - Give `HookCapture.Deliver` an optional `Attachment` and use it in `LaunchConsumptionAllocationTests`.
  - Benefit: one test per behavior, and about 60 fewer test lines in `IO` and `Core`.
- Behavior-preservation risks: none in product code. Make sure the kept tests still contain a drain that consumes more than one batch if that ordering matters to the orchestrator (`CaptureConsumer.BatchSize`).
- Evidence type: source observation
- Verification / measurement plan: the full suite passes. Record the new line counts in `evidence/test-size.md`. A review does not request new tests.
- Relationship: none

## Re-verification

None (no assigned rechecks).

## Assessment and limitations

- Scope covered: the four orchestrator-named questions and the full change diff in `src`, `tools`, the scoped tests and the docs, by static inspection. This review found no blocking defect.
  - `StateStore.Record` and `Drain` share one reduce path and one lock, with no duplicated policy.
  - The derived `Attachment.Ownership` and `AttachmentVerdict` are a sound replacement for the dual representation. One label round trip is left (ANALYSIS-102), and one grace rule is restated in `IO` (ANALYSIS-105).
  - The new helpers are proportionate. `LeftoverFiles` is requirement-backed and safe.
  - Claude Code and Codex parity holds: every removal is shared or matched in both adapters, and there is no unexplained parity gap.
  - Only one Claude Code and Codex twin pair remains. The rest of 5.1 is same-behavior duplication (ANALYSIS-106).
- ANALYSIS-100 (warning) blocks task 5.2's own acceptance line. Everything else is a deferrable suggestion.
- Measurements not performed: all three performance points are hypotheses (see the Performance row), and none justifies code for this single-user workload.
- Checks not run: build, tests and format verification, to avoid interfering with the concurrent QA-002 run on the same outputs. The task 4.1 `git grep` was run and passed. No live client or installed instance was used.
- Unexpected writes: none. The identity was unchanged before and after. The client refused the attempt to write this report, so the orchestrator saves it from the inline text.
- Decisions needed: for ANALYSIS-106, whether to keep one drain-batch ordering test. For ANALYSIS-101, whether doctor keeps an `unverified` wait field. The orchestrator owns triage and ledger status.
