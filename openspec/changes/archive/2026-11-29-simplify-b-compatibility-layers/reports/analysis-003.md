<!-- Saved by the orchestrator from the reviewer's returned text. Reviewer: code-analyzer subagent (ANALYSIS-003); client Claude Code (version not observed; prior round 2.1.332); mode subagent, auto mode; model claude-opus-5-5. Refusal message: "Subagents should return findings as text, not write report files". -->

```
status: done
role / client / model: code-analyzer / Claude Code (version not observed in this session; the prior round recorded 2.1.332), subagent, auto mode / claude-opus-5-5
task / finding IDs: recheck ANALYSIS-100 (verified), ANALYSIS-101 (verified, static), ANALYSIS-106 (verified, but the backlog-test deletion left dead code); new ANALYSIS-200 (warning)
changed or report paths: none written; the assigned path was openspec/changes/simplify-b-compatibility-layers/reports/analysis-003.md. The write was refused, so the full report is inline below.
checks: ANALYSIS-100 plan grep -> passed (no matches); ANALYSIS-101 grep for "Episode ??" and "Confirmation ?? HumanConfirmation.Unverified" over src -> passed (no matches); review-identity before and after -> passed (identical); dotnet build / dotnet test / format verify -> not run (QA-003 runs them concurrently on the same outputs; static analysis only)
target identity: before head=758464d baseline=758464d files=139 diff=0d29a8b8fe06 untracked=7/56bc22044475; after head=758464d baseline=758464d files=139 diff=0d29a8b8fe06 untracked=7/56bc22044475
limitations / decisions needed:
- Report write: the client refused it with "Subagents should return findings as text, not write report files". I did not retry, and the full report is below for the orchestrator to save.
- Decision: whether to fold ANALYSIS-200 into this round. It deletes about 16 lines of dead test helpers.
- No live client was used.
next: the orchestrator saves the report and triages ANALYSIS-200, a trivial deletion for the developer. Combine it with the QA-003 outcome to close ANALYSIS-100, 101 and 106.
```

---

# Analysis report: simplify-b-compatibility-layers / ANALYSIS-003

## Review target

- Reviewer / role: code-analyzer subagent (assignment ANALYSIS-003, recheck) / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code (the version was not observed in this session; the prior round recorded 2.1.332) / subagent, auto mode / claude-opus-5-5
- Date: 2026-11-29 (UTC)
- Change root / assignment: `openspec/changes/simplify-b-compatibility-layers` / ANALYSIS-003
- Task and requirement references: tasks 1.1, 5.1 and 5.2 ([tasks](../tasks.md)), [design](../design.md) decisions 1 and 7, fix handoff [implementation-002](../evidence/implementation-002.md), [test-size](../evidence/test-size.md)
- Scope and relevant neighboring paths:
  - Product code: `src/BellTower/Core/WaitState.cs`, `src/BellTower/Core/SessionState.cs`, `src/BellTower/Core/SessionReducer.cs`, `src/BellTower/Diagnostics/ConfirmationCoverageReporter.cs`, `src/BellTower/IO/ConfirmationEvidence.cs`, `src/BellTower/IO/Json.cs`.
  - Tests: `tests/BellTower.Tests/Core/PermissionNotificationTests.cs`, `tests/BellTower.Tests/Core/HumanWaitCorrectionTests.cs`, `tests/BellTower.Tests/Providers/CodexPermissionTests.cs`, `tests/BellTower.Tests/Providers/WaitEvidenceTests.cs`, `tests/BellTower.Tests/IO/BoundedStateTests.cs`, `tests/BellTower.Tests/IO/StorageTests.cs`, `tests/BellTower.Tests/IO/LaunchConsumptionAllocationTests.cs`, `tests/BellTower.Tests/Testing/HookCapture.cs`.
  - Docs: `docs/architecture.md`, `docs/attachment-health.md`, `docs/hook-ingress.md`, `docs/release-notes-next.md`.
- Baseline commit: `758464d`
- Implementation identity: `./scripts/review-identity.ps1 -Baseline 758464d -Paths src tests tools docs openspec/changes/simplify-b-compatibility-layers/evidence` before the analysis gave HEAD `758464d`, 139 changed files and tracked diff SHA-256 `0d29a8b8fe06ed2552295cc3ae7072f3e1aeebc8947a7e28e1867fa7bfc65e0d`. It listed 7 untracked files:
  - `evidence/implementation-001.md` `951911c8…`
  - `evidence/implementation-002.md` `7636d682…`
  - `evidence/test-size.md` `35331591…`
  - `src/BellTower/IO/LeftoverFiles.cs` `fcb85932…`
  - `tests/BellTower.Tests/Testing/AttachmentOwnership.cs` `c9a634eb…`
  - `tests/BellTower.Tests/Testing/HookCapture.cs` `1d0e4e37…`
  - `tests/BellTower.Tests/Testing/SelectionObserverExtensions.cs` `d4f4ee59…`

  Summary: `head=758464d baseline=758464d files=139 diff=0d29a8b8fe06 untracked=7/56bc22044475`. It matches the assignment.
- Before/after identity: after the analysis, the same command printed `head=758464d baseline=758464d files=139 diff=0d29a8b8fe06 untracked=7/56bc22044475`. The two are identical, so nothing changed unexpectedly.
- Prior reports / rechecked findings: [analysis-002](analysis-002.md), rechecking ANALYSIS-100, ANALYSIS-101 and ANALYSIS-106. ANALYSIS-102 to 105 are deferred and not re-raised.

Source locations below refer to the reviewed identity: baseline `758464d` plus the dirty tree with diff `0d29a8b8fe06`.

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| ANALYSIS-100 plan | `grep -nE "HookIngestor\|bell-tower event\|both ingestion paths\|migrated as unverified\|extension data remain" docs/architecture.md docs/attachment-health.md`, plus a wider grep for `EffectiveConfirmation\|older hook image\|placeholder fields existed\|unknown extension data` over `docs src tests tools`. I also read the doc diffs. | The plan grep returns nothing (exit 1). `architecture.md:37` names one ingestion path (`CaptureConsumer`) and drops the older-image and placeholder-replay clauses. `architecture.md:49` drops the migration parenthesis and names `RequiresAttention` alone. `attachment-health.md:18` drops "unknown extension data". The only wider match is `hook-ingress.md:57`, which correctly says an older-image observation "is not re-derived". The other matches are stale binaries under `bin/` and `obj/`. | Verified |
| ANALYSIS-101 plan | `grep -rn "Episode ??\|Confirmation ?? HumanConfirmation.Unverified\|fallbackEpisode" src tests tools`. I also read the `WaitState`, `SessionState`, `ConfirmationCoverageReporter` and `ConfirmationEvidence` diffs and `SessionReducer.Confirm` (`:590-616`). | There is no `Episode ??` or `?? HumanConfirmation.Unverified` in source. The `fallbackEpisode` matches at `SessionReducer.cs:590,607` are the fresh episode for a re-confirmed seen chip (`seen ? fallbackEpisode : wait.Episode`), which is a current rule and not the removed legacy fallback. `EffectiveConfirmation` is deleted. Its three test asserts now read `Confirmation`, or `NativeUserInputPending` for the Codex question case. Doctor drops `Unverified` from `Count`, as the orchestrator decided. `HumanConfirmation.Unverified` has no remaining reference in `src` and stays as an enum member, as recommended. `ConfirmationCoverageReporter` still uses `paths`, and the legacy `ReadProducer` helpers are gone with no orphan. `release-notes-next.md:32` records the dropped field. | Verified. Build and tests belong to QA-003. |
| `WaitState.Episode` coherence | `grep -rn "WaitState("` over `src tests tools`, `grep "Episode ="`, and reads of `IO/Json.cs`, `Directory.Build.props` (`Nullable` enabled) and the `v0.1.11` `SessionReducer` | Production builds a wait in one place (`SessionReducer.cs:439`, `Episode = observation.Id`). The three test constructions (`HumanWaitCorrectionTests.cs:16,47` and `WaitEvidenceTests.cs:312`) all pass a non-null episode. Every `with { Episode = … }` (`SessionReducer.cs:608`) assigns a non-null string. On deserialization, `Json.Options` sets neither `RespectNullableAnnotations` nor `RespectRequiredConstructorParameters`, so a JSON wait without `episode` would read as `null` rather than reset the state. That corrects my ANALYSIS-002 risk note. Every reader tolerates `null`: `ConfirmationScopeId` concatenates it, and the episode checks are equality tests. The newest stable tag `v0.1.11` already writes `Episode = observation.Id` on every wait, so no supported snapshot lacks the field. | Coherent at every construction site. No finding. |
| ANALYSIS-106 (a) | Read `StorageTests.cs:111-170` | `UnknownFieldsOfTheUsersIdentitySurviveAReadAndWrite` (`:111`) covers identity only. The config unknown-field asserts stay in the two older tests (`:134` covers the root field, `:149` the root and nested reminder fields). This was one of the two options ANALYSIS-106 offered. | Verified |
| ANALYSIS-106 (b) | Read `BoundedStateTests.cs` and diffed its test list against the baseline. Counted helper uses. | The backlog test is deleted, as the orchestrator decided. Its local `Queue` helper went with it. The `Feed` class is still used by `AResumeDrainedAfterAStrayPrompt…` (`:270`). `Queued` (`:90-91`) lost its last caller with this deletion, and `QueueCapture` (`:76-88`) already had none after DEV-001 removed the budget tests. Each now appears only as its own declaration. | Verified, with one regression: ANALYSIS-200 |
| ANALYSIS-106 (c), parity | Read the merged `PermissionNotificationTests.AutoApprovedNewRequestCannotReannounceAnOlderWait` theory (`:209-243`), its `Request`, `Confirm` and `Resolve` helpers (`:16-37`), the Codex-only `HumanWaitCorrectionTests.CodexContinuingPositiveRuntimeStatusIsNotCreditedToANewerRequest` (`:57-77`) and the baseline twins. Compared each twin assertion. | Every assertion of the two baseline twins is still covered (see the list after this table). | Parity holds, and nothing in either twin is left uncovered. |
| ANALYSIS-106 (c), new duplication | Inspection, plus `grep -rn "RuntimeApproval = true" tests` | The Codex branch of the merged theory builds a runtime-approval observation inline (`PermissionNotificationTests.cs:222-230`, about 8 lines). It has the same shape as the private `HumanWaitCorrectionTests.RuntimeConfirmation` helper (`:32-39`). This is one site in a file that keeps its own private helpers, as the test files do, and it carries the provider-specific step that the merge needs. | Acceptable. Not raised, because a recheck adds no suggestions. |
| ANALYSIS-106 (d) | Read `Testing/HookCapture.cs` and the `LaunchConsumptionAllocationTests` diff | `Deliver` takes an optional `Attachment? attachment`, and `LaunchConsumptionAllocationTests.cs:64-65` uses it. The `using BellTower.Providers;` line is removed. `System.Text.Json` and `BellTower.Protocol` are still used, by `:39-54`. The other inline sequence, at `:39-46`, writes a modified envelope (a host on the attachment) that `Deliver` does not express, so it is not a copy. | Verified |
| Test-size evidence | Read `evidence/test-size.md` | The after counts and their explanation are updated for DEV-002. | Consistent. I did not re-measure the counts. |
| Build, test, format | Not run | QA-003 runs the functional checks concurrently on the same outputs. | Not performed. Static analysis only. |

These assertions from the two baseline twins are covered after the merge:

- **Older confirmed wait, then a newer request.** The merged theory covers this for Claude Code and Codex: no announcement at the start or at +30 s, the episode is kept, and after the newer request resolves at +31 s attention returns silently with one wait left.
- **Codex runtime confirmation.** The Codex leg stores the runtime confirmation and sets the transient flags, as the baseline Codex twin did.
- **Continuing positive status.** The Codex-only theory keeps this step on both reducer paths: the episode is kept and the newer request stays `Provisional`. That step is Codex-specific, so it is the one documented exception to one theory per behavior.
- **Causal path.** The baseline Codex twin ran the full sequence on the causal path as well. The merged theory runs on the unordered path only, because `TestWorkspace.Event` sets no `IngressAt`. The causal path is shared Core, not provider-specific, and `HumanWaitCorrectionTests.CausalAndUnorderedPathsAgreeOnEpisodesAndConfirmationForTheSameCodexSequence` (`:109-135`) checks that the two paths agree step by step on the same sequence: a confirmed older wait, then a newer request that resolves.
- **Implicit asserts.** The removed explicit `Confirmed` assert and the collect at +30 s after the continuing status are implied by the kept state assertions (`RequiresAttention` at +32 s, the same episode, `Provisional`).

## Findings

### ANALYSIS-200: Two test helpers in `BoundedStateTests` have no callers after the backlog test was deleted

- Severity: warning (a trivial fix, but the assignment's acceptance line "no new duplication or dead code" is not met as stated)
- Related task / requirement: 5.1; ANALYSIS-106 (b); project-facts "Tests"
- Locations:
  - `tests/BellTower.Tests/IO/BoundedStateTests.cs:76-88`: `QueueCapture`
  - `tests/BellTower.Tests/IO/BoundedStateTests.cs:90-91`: `Queued`
- Observation:
  - `Queued` had one remaining caller, the deleted backlog test (`Assert.Equal(CaptureConsumer.BatchSize, Queued(workspace).Length)`). DEV-002 introduced this dead code.
  - `QueueCapture`'s callers at the baseline were the budget tests that DEV-001 removed. I missed it in ANALYSIS-002.
  - `grep -rn "QueueCapture\|Queued(" tests` lists only the two declarations. `IDE0051` is not configured in `.editorconfig`, so the build and the format verification do not catch this.
- Proposed improvement and benefit: delete both helpers, about 16 lines. The `using BellTower.Protocol;` and `System.Text.Json` lines stay, because `Feed` (`:246-264`) uses them. The benefit is no dead test code left from the removed backlog and budget paths.
- Behavior-preservation risks: none, because neither helper is called.
- Evidence type: source observation
- Verification / measurement plan: `grep -rn "QueueCapture\|Queued(" tests --include=*.cs` returns nothing, and the test project builds.
- Relationship: a regression of the ANALYSIS-106 (b) fix

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-100 | `758464d` + diff `0d29a8b8fe06` | The plan grep over `docs/architecture.md` and `docs/attachment-health.md` is empty. I read the replacement text at `architecture.md:37,49` and `attachment-health.md:18`. The wider grep finds no current-tense description of a removed path. | Verified |
| ANALYSIS-101 | `758464d` + diff `0d29a8b8fe06` | The grep for `Episode ??` and `Confirmation ?? HumanConfirmation.Unverified` in `src` is empty. `Episode` is required, with all 1 production and 3 test constructions non-null. The hash fallback is removed. `EffectiveConfirmation` is deleted and its asserts are retargeted. Doctor's `unverified` count is dropped and recorded in the release notes. The other-reason null-means-Confirmed rule stays in `IsConfirmed`. Build and tests are not run here (QA-003). | Verified (static) |
| ANALYSIS-106 | `758464d` + diff `0d29a8b8fe06` | (a) The identity-only unknown-field test is verified. (b) The backlog test is deleted, but it leaves two dead helpers (ANALYSIS-200). (c) The merged provider theory and the Codex-only continuing-status theory cover every baseline twin assertion, with causal-path agreement covered elsewhere. (d) `Deliver` takes an optional attachment, which `LaunchConsumptionAllocationTests` uses. `test-size.md` is updated. | Verified, except (b), whose cleanup is incomplete (ANALYSIS-200) |

## Assessment and limitations

- Scope covered: the three assigned rechecks, plus a regression inspection of every file DEV-002 touched for these findings. The checks were static.
  - ANALYSIS-100 and ANALYSIS-101 hold against their own verification plans.
  - ANALYSIS-106 holds except for two orphaned helpers in `BoundedStateTests` (ANALYSIS-200).
  - The orchestrator decisions are respected: doctor has no `unverified` wait count, and the backlog drain-batch test is deleted.
- Claude Code and Codex parity: the merged auto-approved theory runs both providers through one shared scenario, with a thin provider stand-in (`Confirm`, plus the Codex stored runtime confirmation). The Codex-only theory keeps the one Codex-specific step on both reducer paths. Nothing either twin asserted is lost. I checked this by inspection for both clients, without running a live client.
- `WaitState.Episode`: the required parameter is coherent at every construction site. This corrects the ANALYSIS-002 risk note: a JSON wait without `episode` deserializes to `null`, which every reader tolerates, rather than resetting the state. No supported producer writes such a wait, because `v0.1.11` always sets it.
- New duplication: one inline runtime-approval observation in the merged theory, which is proportionate and not raised. There is no new product-code duplication.
- Checks not run: build, tests and format verification, which QA-003 runs concurrently on the same outputs. Measurements: none were needed.
- Unexpected writes: none. The identity was the same before and after. The client refused the write of `reports/analysis-003.md` ("Subagents should return findings as text, not write report files"), so the orchestrator saves this report from the inline text.
- Decision needed: whether to fold ANALYSIS-200 (delete about 16 dead test lines) into this round. The orchestrator owns triage and ledger status.
