<!-- Saved by the orchestrator from the reviewer's returned text. Reviewer: code-analyzer subagent (ANALYSIS-001); client Claude Code 2.1.332; mode subagent, auto mode; model claude-opus-5-5. Refusal: the client refused the reviewer's write of reports/analysis-001.md (the reviewer returned "the client refused the report write"; no further refusal text was given). -->

```
status: done
role / client / model: code-analyzer / Claude Code 2.1.332 (subagent, auto mode) / claude-opus-5-5
task / finding IDs: tasks 1.1, 2.1, 3.1, 4.1, 4.2 / ANALYSIS-001 (warning), ANALYSIS-002 (warning), ANALYSIS-003 to ANALYSIS-009 (suggestion)
changed or report paths: none written. Reserved path openspec/changes/simplify-c-session-identity/reports/analysis-001.md; report text is below
checks: review-identity before and after -> passed (match); removed-concept grep over src/tests/docs/tools/scripts/vscode/.agents -> done; test-size recount -> done (Core off by one); dotnet build/test/format -> not run (QA-001 runs them on the same tree concurrently, avoided bin/obj lock contention)
target identity: before: Summary: head=c66c388 baseline=c66c388 files=37 diff=27a55972a6e1 untracked=2/27141de256fb ; after: Summary: head=c66c388 baseline=c66c388 files=37 diff=27a55972a6e1 untracked=2/27141de256fb (match)
limitations / decisions needed: the client refused the report write; the full text is below and the orchestrator saves it. Decision for ANALYSIS-001: either delete the write-only SelectionEvent field (recommended, a net deletion) or keep writing ChangeSourceValue. ANALYSIS-008 is outside the proposal's removal list and may be deferred. No measurements were made; the performance notes are hypotheses only.
next: orchestrator saves the report, triages ANALYSIS-001 and ANALYSIS-002 (cross-check ANALYSIS-001 against QA-001), and records the suggestions as deferred or fix-round items
```

---

# Analysis report: simplify-c-session-identity / ANALYSIS-001

## Review target

- Reviewer / role: code-analyzer subagent (assignment ANALYSIS-001) / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.332 (`claude --version`), subagent in auto permission mode, model `claude-opus-5-5` (role default)
- Date: 2026-11-29 18:46 UTC
- Change root / assignment: `openspec/changes/simplify-c-session-identity`, ANALYSIS-001
- Task and requirement references:
  - Tasks 1.1, 2.1, 3.1, 4.1 and 4.2 ([tasks](../tasks.md)).
  - Design decisions 1 to 4 ([design](../design.md)).
  - Delta specs [session-identity](../specs/session-identity/spec.md) and [release-readiness](../specs/release-readiness/spec.md).
  - Evidence: [implementation 001](../evidence/implementation-001.md), [test size](../evidence/test-size.md).
- Scope and relevant neighboring paths:
  - The changed files under `src/BellTower/{Core,IO,Providers,Sessions,Diagnostics,Tray}`.
  - The changed files under `tests/BellTower.Tests`.
  - `docs/{session-identity,compatibility,follow-ups,development,distribution-validation}.md`.
  - Neighbors: `tools/BellTower.FieldAcceptance`, and the newest stable release `v0.1.11` (`ChangeOrigin`, `OpenSpecSelectionObserver`) for the switch-back path.
- Baseline commit: `c66c388`
- Implementation identity (before): `./scripts/review-identity.ps1 -Baseline c66c388 -Paths src tests docs openspec/changes/simplify-c-session-identity/evidence`
  - HEAD `c66c3888e64e`.
  - 35 tracked entries (2 deleted, 33 modified) plus 2 untracked: `evidence/implementation-001.md` `a2aca89a…` and `evidence/test-size.md` `3cff6d4d…`.
  - Tracked diff SHA-256 `27a55972a6e184a15915fcdf4dacadcb0bbf4dc3bf26542b99ce725734dbb53d`.
  - Summary line `head=c66c388 baseline=c66c388 files=37 diff=27a55972a6e1 untracked=2/27141de256fb`, which matches the assignment.
- Before/after identity: the same summary line after the analysis. Nothing in the target changed.
- Prior reports / rechecked findings: none

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Leftovers (src, tests, docs, tools) | Case-insensitive grep over `src tests docs scripts tools vscode .agents` for every removed name: `WorkFloorAt`, `WorkBranch`, the fork fields, `ForkSuffix`, `IdentityInheritance`, `ChangeSourceValue`, the legacy tiers, `Retained*`, `Release`, `CheckoutWork`, `WorkClear`, `ApplyBranch`, `forked_from_id`, `forkedFrom`, `thread_settings_applied` and `(fork)` | `src` is clean apart from the intended `RemovedFields` list. Leftovers remain in `tools/BellTower.FieldAcceptance`, `docs/development.md:61`, `docs/distribution-validation.md:31` and a few small src/test spots | ANALYSIS-002, ANALYSIS-003 |
| Dead code | Searched for readers of the members the removed paths used | `IdentityStore.Find` lost its only product caller (the fork-parent lookup). `SelectionEvent` is now written but never read. `SelectionStore`, `SelectionOperation` and `SelectionReceipts` were already write-only | ANALYSIS-001, ANALYSIS-003, ANALYSIS-008 |
| `IJsonOnDeserialized` scrub | Read `SessionIdentity.cs:3-21`, `Json.cs` (reflection serializer, Web defaults) and every `AtomicFile.Read<SessionIdentity>` caller; compared with `ChangeOrigin.Of/Derive/Classify` at `v0.1.11` | The hook is the simplest System.Text.Json way to drop specific extension-data keys, and it runs on every read path. Dropping `ChangeSourceValue` while still writing `SelectionEvent` breaks a pin on a switch back to 0.1.11. The origin-less Change drop repeats what `ChangeOrigin.Of` already does | ANALYSIS-001 (warning), ANALYSIS-004 |
| Design deviation: `ApplyBranch` deleted | Read `IdentityResolver.cs:47-55` | `value.ObservedBranch = context.Branch ?? value.ObservedBranch` already records the branch, so a reduced `ApplyBranch` would be an empty wrapper | Agree with deleting it. No finding |
| Design deviation: `WorkClear` enum removed | Read `WorkPolicy.cs:55-64` and searched for callers | One scope is left, and its only caller is `HistoryState.Reset:38`. The explicit Reset in `IdentityControls` never cleared work, at baseline or now | Agree. Removing `CheckoutWork` is also correct, since only the retained rule read it. No finding |
| Copied rules | Read the changed policy lines and searched for their copies | The weak-evidence guard is in both `WorkPolicy.cs:18` and `OpenSpecSelectionObserver.cs:35`. The checkout-source projection is in both `SessionCatalog.cs:35` and `OverviewForm.cs:233` | ANALYSIS-009 |
| Architecture (`docs/development.md`) | Checked layer placement | The scrub sits in Core on a record that already carries JSON attributes, so placement is consistent, and no provider JSON or disk access was added to Core. `docs/development.md:61` itself still describes the removed `CheckoutPolicy.Retained` | ANALYSIS-002 |
| Claude Code and Codex parity | Searched for provider conditions in the changed identity code | No provider-specific identity policy was added, and the Codex-only first-line proof read and fork boundary are gone. The remaining provider conditions are adapter shape only (`Relevant`, the Claude title in `Satisfied`, the Claude-only title assertion in the fork theory). No mixed test is needed because no shared state was added | No policy parity gap. The matrix wording is covered by ANALYSIS-006 |
| Capability matrix and diagnostics honesty | Read `CapabilityMatrix.cs:92-94,141-143`, `DiagnosticsReporter.cs:28`, `docs/compatibility.md:75,91,96-101` and `IdentityHistoryReader.Skip` | The Claude fork row moved from Open to Yes and now claims "copied history is read like its own", which holds only when the copied records carry the fork's session id. The Codex row dropped "no live capture" | ANALYSIS-006 |
| Spec and doc behavior claims | Traced `CheckoutPolicy.Candidates` after a branch switch that removes the change folder | A unique-work checkout of a change without a ticket in its name falls back to launch, which contradicts `docs/session-identity.md:61` ("never moves the checkout") | ANALYSIS-007 |
| Tests rules | Read every changed and new test and compared it with the remaining tests | Several behaviors are tested twice, and the walk-back test is still a Claude/Codex twin | ANALYSIS-005 |
| Test-size evidence | Per-file `git show c66c388:<f> \| wc -l`, plus `git diff --numstat` | Sessions (3411 to 2210) and Providers (6444 to 6444) match. Core measures 3120 to 3075 (−45), but the evidence states 3076 (−44) | Off by one. Not a code defect, so it is recorded here for the orchestrator rather than as a finding |
| Performance | Source inspection only | Hypothesis, not measured: removing the Codex head re-read (`Read(stream, 0, ByteBudget)`) saves up to 256 KiB of I/O per fresh pass over a Codex rollout larger than 256 KiB. Two fewer `IndexOf` scans per line in `Relevant`, and the scrub's loop over extension keys per identity read, are negligible | No finding. No measurement is warranted |
| Build, test, format | Not run | QA-001 runs on the same tree concurrently, so I avoided contending for `bin`/`obj` locks. DEV-001 and the orchestrator report the Release build, 1898 of 1898 tests, format and strict validate as passed | Not performed by this analysis |

## Findings

### ANALYSIS-001: Switching back to 0.1.11 demotes a pinned change, then drops it

- Severity: warning
- Related task / requirement: task 1.1, design decision 1 and the Migration Plan; project facts "Scope of robustness" (user data such as pins must survive a switch in either direction)
- Locations (c66c388 plus the dirty tree, diff `27a55972a6e1`):
  - `src/BellTower/Core/SessionIdentity.cs:6-7` (`ChangeSourceValue` in `RemovedFields`)
  - `src/BellTower/Core/SessionIdentity.cs:58` (`SelectionEvent`)
  - `src/BellTower/Providers/OpenSpecSelectionObserver.cs:84`
  - `src/BellTower/Core/WorkPolicy.cs:49`
  - `src/BellTower/Core/ChangeOrigin.cs:17-21`
  - At `v0.1.11`: `src/BellTower/Core/ChangeOrigin.cs:17,62-63`
- Observation:
  - In v0.1.11, `ChangeOrigin.Of` trusts `ChangeSource` only while `ChangeSourceValue == Change`. Otherwise it calls `Derive`, which returns `legacy-selection` when both `SelectionRoot` and `SelectionEvent` are set.
  - This build removes `ChangeSourceValue` on read, and `ChangeOrigin.Pin` no longer writes it.
  - This build still writes `SelectionRoot` on every work evidence (`WorkPolicy.cs:49`) and `SelectionEvent` on every live OpenSpec selection (`OpenSpecSelectionObserver.cs:84`). Nothing in this build reads `SelectionEvent`, and only `Rename` clears `SelectionRoot`.
  - Take a session whose pin was saved by this build, that has had one live OpenSpec selection and then any later work. After a `use` switch to 0.1.11:
    1. 0.1.11's `Classify` persists the pin as `legacy-selection`, so active work now outranks it.
    2. The next strong work calls `Supersede`, which hides the pin.
    3. After switching forward again, `OnDeserialized` drops the `legacy-superseded` Change. The pin is lost.
  - This follows from reading the source; I did not reproduce it.
- Proposed improvement and benefit:
  - Recommended: delete the write-only `SelectionEvent` property and its write at `OpenSpecSelectionObserver.cs:84`, and add `"SelectionEvent"` to `RemovedFields`. 0.1.11 then derives `user` for a Change whose stored value does not match, so the pin survives the round trip. (A launch value reads as a user pin in 0.1.11, which is harmless.) This is a net deletion of about 3 lines and removes one more leftover of the legacy tier.
  - Alternative: keep a `ChangeSourceValue` property that `Pin` writes, with a comment that 0.1.11 reads it. This is 2 lines but keeps a removed concept alive.
- Behavior-preservation risks: none in this build, because nothing reads `SelectionEvent`. On disk the field disappears at the next save, like the other removed fields. Under the alternative, 0.1.11 continues to work from the matching value.
- Evidence type: source observation, comparing this build with `v0.1.11`
- Verification / measurement plan: a one-off probe on disposable data:
  1. With this build, pin a change, observe one `openspec new change` selection, then apply one strong work, and save.
  2. Load the file with the `v0.1.11` sources, for example from a `git worktree` of the tag, calling its `IdentityStore.Get` with `--data-dir` set to the disposable directory.
  3. Check that `ChangeOrigin.Of` returns `user` and `PinnedChange` is the pin.
  - If the orchestrator wants a regression test, it can assert that a pin saved by this build has no `selectionEvent` in its file. That test needs the acceptance criterion above.
- Relationship: new. QA-001 may report the same switch-back path; if so, keep one canonical ID.

### ANALYSIS-002: The field-acceptance harness and two docs still assert branch invalidation and the retained checkout

- Severity: warning
- Related task / requirement: tasks 3.1 and 4.2; session-identity "Provider active work evidence" ("A branch change SHALL NOT by itself invalidate work evidence")
- Locations:
  - `tools/BellTower.FieldAcceptance/Scenarios/FiveConversationsScenario.cs:66-68`: `ExpectedSource => … "retained"`.
  - `tools/BellTower.FieldAcceptance/Scenarios/FiveConversationsScenario.cs:210-240`, three checks:
    - `branch-change-invalidates-automatic-evidence` waits up to 120 s for `activeWork == ""` and requires `WorkFloorAt != ""`.
    - `branch-change-keeps-working-checkout` expects `retained`.
    - `branch-change-no-resurrection` expects the floor to be unchanged.
  - `tools/BellTower.FieldAcceptance/Harness/ConversationSurfaces.cs:15,19,48`: `WorkFloorAt` in the record and in the fingerprint.
  - `tools/BellTower.FieldAcceptance/Harness/TowerReader.cs:6`: doc-comment example `retained`.
  - `docs/distribution-validation.md:31`: the scenario description says automatic work evidence is invalidated and does not return.
  - `docs/development.md:61`: "Checkout resolution keeps … (`CheckoutPolicy.Retained` …)".
- Observation: the removed behavior is still encoded in two places:
  - The installed-package acceptance tool, which is in the solution. Against a build of this change, the default `five-conversations` scenario would report three false failures, one of them after a 120 s timeout.
  - The architecture reference that reviewers judge against, which names a member that no longer exists.
- Proposed improvement and benefit: about 40 lines removed, and release acceptance stays usable. The policy is already covered by the unit theory `CheckoutResolutionTests.ABranchSwitchKeepsTheWorkAndTheCheckoutUntilNewerWorkSelectsAnotherChange`. The steps:
  1. Delete the invalidates and no-resurrection checks, and `WorkFloorAt` in `ConversationSurfaces`.
  2. Set `ExpectedSource` to `unique-work` for every role, or drop the source clause.
  3. Keep `-keeps-working-checkout`, `-keeps-explicit-state` and `-independent`, which still hold under the new rule, and update their detail texts.
  4. Replace the two doc sentences with the new rule: a branch switch refreshes the Git context and keeps the work and the checkout.
- Behavior-preservation risks: none in the product. The harness evidence of earlier archived changes stays as history.
- Evidence type: source observation
- Verification / measurement plan: Release build of the tools project, then a grep showing no `workFloorAt` or `retained` in `tools/BellTower.FieldAcceptance`. A harness run is not needed for review.
- Relationship: new

### ANALYSIS-003: Small leftovers of removed concepts in src and tests

- Severity: suggestion
- Related task / requirement: tasks 2.1, 3.1 and 4.1
- Locations:
  - `src/BellTower/IO/IdentityStore.cs:87-101`: `Find` has no product caller left. Its only uses are `tests/BellTower.Tests/IO/LiveSessionColorAllocationTests.cs:257,284`.
  - `src/BellTower/Tray/OverviewForm.cs:134,258-264`: the `clear` parameter. Its documented reason was releasing an unpinned retained checkout, and both that comment and the matching `OverviewControlTests` case were deleted. Without the parameter, `checkout.Clear()` followed by `Configure(false, false)` still sends `""` when a pin existed and `null` (a no-op) otherwise.
  - `tests/BellTower.Tests/Sessions/CheckoutResolutionTests.cs:403`: a stale comment, "ANALYSIS-203: only the work that verified the checkout may be cleared by its branch change …".
  - `tests/BellTower.Tests/Sessions/IdentityHistoryTests.cs:121-155`: the name `ClearAndForkBindings…` and its comment "A forked transcript copies another conversation's records". The behavior under test is that records carrying another session id are ignored, which is not specific to forks (see ANALYSIS-006).
- Observation: dead members and stale wording of removed features, about 20 lines.
- Proposed improvement and benefit:
  - Delete `Find`, and have the two tests read through `Get(key, directory)`; both identities already exist.
  - Drop the `clear` parameter.
  - Delete the stale comment.
  - Rename the history test, for example to `ClearRestartsDerivedStateAndRecordsOfAnotherSessionAreIgnored`.
- Behavior-preservation risks: Clear checkout on an unpinned row no longer rewrites the identity file with `CheckoutPin = null`. Nothing visible changes.
- Evidence type: source observation
- Verification / measurement plan: build, plus the existing `OverviewControlTests` and `LiveSessionColorAllocationTests`
- Relationship: new

### ANALYSIS-004: Two mechanisms make an origin-less stored Change "not a pin"

- Severity: suggestion
- Related task / requirement: task 1.1, design decision 1
- Locations:
  - `src/BellTower/Core/SessionIdentity.cs:16-18`: the Change is dropped on read.
  - `src/BellTower/Core/ChangeOrigin.cs:11-12`: `Of` returns null unless the origin is `user` or `launch`.
  - `src/BellTower/Core/SessionIdentity.cs:19-20`: `retained` is read as `launch`.
- Observation:
  - Product code reads `Change` only through `ChangeOrigin.Of` and `PinnedChange`. The read-time `Change = ChangeSource = null` therefore changes nothing at runtime; it only cleans the file.
  - The `retained` to `launch` rewrite is also overwritten within one resolver pass (`IdentityResolver.cs:51`). Task 3.1 asks for it, so keep it.
  - The `IJsonOnDeserialized` hook itself is the simplest correct way to drop the removed extension-data keys, and it covers every read path (`Get`, `Find` and palette allocation). Keep it.
- Proposed improvement and benefit: keep one rule for the Change. Either way, 2 lines go.
  - Smaller option: drop lines 16-18 and keep `Of` as the single origin rule. The stale value stays inert until the next `Pin` overwrites it. The test `StoredFieldsOfEarlierBuilds…` would then assert `PinnedChange` and `Subject` instead of `Change` and the file text.
  - Other option: keep the drop and reduce `Of` to `Change is null ? null : ChangeSource`.
- Behavior-preservation risks: none for this build. Combined with ANALYSIS-001, leaving a `legacy-superseded` Change on disk is also what 0.1.11 expects.
- Evidence type: source observation
- Verification / measurement plan: the existing `StoredFieldsOfEarlierBuilds…` and `AUserPinAndALaunchChangeWinOverWorkEvidence` theories
- Relationship: new

### ANALYSIS-005: Tests that check one behavior twice, and the remaining twin

- Severity: suggestion
- Related task / requirement: task 4.1; project facts "Tests"
- Locations:
  - `tests/BellTower.Tests/Sessions/IdentityRecoveryPolicyTests.cs:213-234`, `ABranchSwitchKeepsTheChangeUntilNewerEvidenceSelectsAnother`. Setting `ObservedBranch` has no effect on `WorkPolicy`, so this only tests "newer history work replaces older". That is already covered by `RecoveryAfterAMonitoringResetPicksTheNewestStrongEvidence` (`:193-211`) and by `IdentityHistoryTests.GrowthLargerThanTheTickBudgetLeavesNoUnreadGap`. The real branch switch from task 3.1 is `CheckoutResolutionTests.ABranchSwitchKeepsTheWorkAndTheCheckoutUntilNewerWorkSelectsAnotherChange`.
  - `tests/BellTower.Tests/Core/SpeechTests.cs:37-49`, `TitlesAndChangesKeepTheirWordsInSpeech`. With the role gone, its first two assertions (the pinned `ttyd-download-chips` phrase) repeat `PinnedChangeSpeaksSubjectAndReasonWithoutPunctuationForBothProviders` (`:24-31`). The variable is still named `legacy`.
  - `tests/BellTower.Tests/Providers/OpenSpecSelectionTests.cs:136-158`. The origin-less seed and `Assert.Null(identity.Change)` re-test the store's read policy through the observer layer. The `StoredFieldsOfEarlierBuilds…` theory owns that behavior.
  - The partial twin merge in `tests/BellTower.Tests/Sessions/IdentityHistoryTests.cs`: `:156-179` (`FirstInstallRecoveryWalksBackBeyondTheFirstChunkAcrossTicks`, Claude) and `:484-503` (`CodexRecoveryWalksBackAcrossChunksAndHonorsFailedExitCodes`, Codex) are two facts for the same shared backward walk. The per-provider `Edit` and `Chatter` helpers this change added at `IdentityRecoveryPolicyTests.cs:180-187` make one theory possible.
- Observation: these four are the duplicates left after task 4.1. `AUserPinAndALaunchChangeWinOverWorkEvidence` overlaps `IdentityPrecedenceTests.ExplicitLayersApplyInPrecedenceOrder` only for the user case and adds the launch case, which is acceptable.
- Proposed improvement and benefit:
  - Delete the branch test that has no effect (about 22 lines).
  - Drop the two repeated speech assertions.
  - Remove the origin-less seed from the observer test.
  - Merge the walk-back pair into one theory over the provider: move the two helpers to `IdentityFixtures`, and keep the failed-exit-code assertion as a Codex adapter case.
- Behavior-preservation risks: none. Each behavior keeps one test.
- Evidence type: source observation
- Verification / measurement plan: the suite passes, and the `Sessions` line count in `evidence/test-size.md` drops further
- Relationship: new

### ANALYSIS-006: The fork rows in the capability matrix claim more than the evidence shows

- Severity: suggestion
- Related task / requirement: tasks 2.1 and 4.2; the release-readiness delta ("the capability matrix states that rule instead of a parity gap"); AGENTS.md (keep the matrix honest)
- Locations:
  - `src/BellTower/Diagnostics/CapabilityMatrix.cs:92-94`, `docs/compatibility.md:75`, `docs/session-identity.md:47`.
  - `src/BellTower/Sessions/IdentityHistoryReader.cs` `Skip`, which ignores records whose `sessionId` or `session_id` is another session's.
  - `tests/BellTower.Tests/Sessions/IdentityHistoryTests.cs:144-154`, which asserts that skip.
- Observation:
  - The rule "a fork is a new conversation and inherits nothing" is shared and needs no provider evidence. The outcome "its copied history is read like its own, so it usually shows the parent's change" does depend on record shape.
  - Claude: only the SDK `forkSession` probe shows rewritten ids. Copied records that keep the parent's `sessionId` are skipped, as `IdentityHistoryTests.cs:144-154` asserts. Interactive `--fork-session` and `/branch` were unverified at baseline and still are, yet the Claude row moved from `Open` to `Yes`.
  - Codex: the row dropped "no live codex fork capture yet", although the copied-history outcome rests on a synthetic fixture.
  - This is wording only, not a policy parity gap.
- Proposed improvement and benefit: keep `Yes` for the rule, qualify the outcome, and mirror the same text in the two docs.
  - Claude: copied records are read when they carry the fork's session id (SDK `forkSession` probe). Interactive `--fork-session` and `/branch` are unverified; copied records that keep the parent's id are ignored, so such a fork starts from the fallback name.
  - Codex: synthetic fixture only, no live `codex fork` capture.
- Behavior-preservation risks: text only. The matrix/doc agreement test must stay in sync.
- Evidence type: source observation
- Verification / measurement plan: the existing compatibility-matrix and doc agreement tests
- Relationship: new

### ANALYSIS-007: A branch switch that removes the change folder moves a unique-work checkout back to launch

- Severity: suggestion
- Related task / requirement: tasks 3.1 and 4.2; session-identity "Git branch and worktree context" ("A branch change … SHALL NOT by itself move the working checkout")
- Locations:
  - `src/BellTower/Core/CheckoutPolicy.cs:41-52` (`Candidates`: a worktree named after the ticket is decisive, otherwise `hasChange` decides)
  - `src/BellTower/Sessions/IdentityResolver.cs:33-35`
  - `docs/session-identity.md:61`
- Observation: this is the case the retained tier covered, and it is now undocumented.
  - Take a session with a `unique-work` checkout for a change whose name has no ticket, such as `simplify-c-session-identity`. If that worktree switches to a branch without the change folder, `hasChange` fails and the checkout falls back to launch, while the chip keeps the change.
  - Worktrees named after the ticket, and checkouts from the provider's cwd, are unaffected.
  - The new theory uses `symbolic-ref`, which keeps the folder, so it does not exercise this case.
  - The doc sentence "never moves the checkout" is therefore too strong.
- Proposed improvement and benefit: per "Scope of robustness", add no code. Instead:
  - Add one known-limitation line to `docs/compatibility.md`: "a branch switch that removes the change folder from its worktree returns a work-mapped checkout to the launch checkout until the provider cwd or a pin names it".
  - Soften `docs/session-identity.md:61` to match.
- Behavior-preservation risks: none
- Evidence type: source observation
- Verification / measurement plan: doc review only
- Relationship: new

### ANALYSIS-008: Write-only selection fields left from the old selector

- Severity: suggestion
- Related task / requirement: task 1.1 (legacy fields); outside the proposal's removal list
- Locations:
  - The fields `SelectionStore`, `SelectionOperation` and `SelectionReceipts` in `src/BellTower/Core/SessionIdentity.cs`.
  - Written at `src/BellTower/Providers/OpenSpecSelectionObserver.cs:69-77,85`.
  - Cleared at `src/BellTower/Sessions/SessionCatalog.cs:51,53`.
  - Referenced in tests in `OpenSpecSelectionTests.cs` and `CheckoutResolutionTests.cs`.
- Observation: no product code in this build or in `v0.1.11` reads these fields. They are state left over from the superseded status/instructions selector. `SelectionEvent` is handled in ANALYSIS-001.
- Proposed improvement and benefit: remove the three properties and their writes (about 12 product lines plus the test assertions), and add them to `RemovedFields`. Because this is outside the proposal's removal list, the orchestrator may defer it to a later simplification change.
- Behavior-preservation risks: none in the product. Tests that assert these values must be trimmed.
- Evidence type: source observation (grep for readers in this build and in `v0.1.11`)
- Verification / measurement plan: build and full suite
- Relationship: new

### ANALYSIS-009: Two shared rules are each copied in two places

- Severity: suggestion
- Related task / requirement: tasks 1.1 and 3.1
- Locations:
  - The weak-evidence guard `PinnedChange is not null || ActiveWork is not null` is in `src/BellTower/Core/WorkPolicy.cs:18` and `src/BellTower/Providers/OpenSpecSelectionObserver.cs:35`. This change rewrote both lines.
  - The checkout-source projection `CheckoutPin is null ? CheckoutSource : CheckoutPolicy.User` is in `src/BellTower/Sessions/SessionCatalog.cs:35` and `src/BellTower/Tray/OverviewForm.cs:233`. Removing `Describe` left these two bare copies.
- Observation: each rule is kept in two layers, so a future change to either rule must touch both copies.
- Proposed improvement and benefit: add one member per rule, for example `SessionIdentity.HasAssociation` (for both guards) and `SessionIdentity.CheckoutOrigin` (for `list` and the overview). About 2 lines saved.
- Behavior-preservation risks: the observer's early return must stay, because it also prevents recording the weak receipt. Only the condition moves.
- Evidence type: source observation
- Verification / measurement plan: the existing weak-evidence and attach/clear tests
- Relationship: new

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| none | not applicable | not applicable | not performed: first analysis round |

## Assessment and limitations

The implementation removes the legacy change tiers, fork inheritance, the history floor, branch binding, the retained checkout, `CheckoutWork` and `WorkClear` cleanly from product code. Both providers share one rule, and no provider-specific identity policy was added. I agree with both design deviations: deleting `ApplyBranch` instead of reducing it, and removing the `WorkClear` enum. The `IJsonOnDeserialized` hook is the right mechanism for dropping removed extension-data keys.

Recommendations for triage:

- ANALYSIS-001 is the only finding that affects the user's data. The removed `ChangeSourceValue` and the still-written `SelectionEvent` together let a pin degrade across a switch to 0.1.11 and back. A decision is needed: delete `SelectionEvent` (recommended, and a simplification in itself) or keep writing `ChangeSourceValue`.
- ANALYSIS-002 removes the removed behavior from the release acceptance harness and from `docs/development.md`.
- The other seven findings are suggestions. ANALYSIS-008 may fit a later change better.

Not performed:

- Build, test and format checks, because QA-001 runs on the same tree concurrently.
- Any measurement; the performance notes are hypotheses only.
- An installed or live probe of the switch back to 0.1.11.

Evidence note for the orchestrator: the Core figure in `evidence/test-size.md` is off by one. It states 3076 (−44); a per-file recount gives 3075 (−45).

Unexpected writes: none. The attempt to write this report was refused by the client, so the text is returned inline.
