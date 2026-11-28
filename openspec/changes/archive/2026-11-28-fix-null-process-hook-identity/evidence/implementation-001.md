# Implementation 001: fix-null-process-hook-identity

Tasks 1.1, 1.2, 2.1, 2.2, 3.1, 4.1, 4.2 and 5.1. Nothing is committed. Baseline `b187a3f`.

Review identity (`./scripts/review-identity.ps1 -Baseline b187a3f -Paths src tests tools docs`):
`Summary: head=b187a3f baseline=b187a3f files=28 diff=365b78fc676b untracked=5/bf3b886ed36f`
(The handoff file itself is under `openspec/`, outside the reviewed paths.)

## What was built

- **Core.** `NativeAdoption.IsPlaceholder` (no process and evidence mode not `SharedBackend`) and `AsPlaceholder` (stable `<provider>-session-<hash>`, `shared-runtime`, mode `Unknown`, no process, host or presentation). `Observation` gets two optional fields: `Placeholder` (bool?, null means an older producer) and `SupersedesAttachmentId`. `SessionReducer.ApplyUnordered` implements the binding table: an upgrade keeps waits, episode, turn, operations, approval memory and `ApprovalRevision`; direct to placeholder is delivered under the current attachment; a shared backend and a different direct attachment keep today's rule; observations without the field replay with today's rule. The unordered and the causal reducer share it, so replay is deterministic.
- **Shared adoption step.** New `src/BellTower/Providers/CaptureAdoption.cs`, called by `CaptureConsumer` and `HookIngestor` (neither keeps its own logic): promote, placeholder rule, `AttachmentStore.Adopt`, classification of the adopted record, the `SupersedesAttachmentId` lookup and the identity step. The classification is computed in the consumer from the wire, not from a producer flag, so it applies to captures from the current and 0.1.11 images before setup is rerun.
- **Hosts.** `AttachmentCapture` uses `SharedId(provider, sessionId)` instead of `Guid.NewGuid()` when there is no process and no launch identifier. `ProcessTable.Unavailable()` (internal) is a test seam for hooks that miss the agent.
- **Identity.** `SessionIdentity` gets optional `PaletteOrigin` (derived, launch, user; absent counts as user-set) and `LaunchPresentationPending` (set when a placeholder capture creates the identity). `IdentityStore.ApplyLaunchAtUpgrade` applies the launch name (while `ManualName` is unset), change (while the origin is not `user`) and palette (only while `PaletteOrigin` is `derived`) once, under the identity lock, and clears the mark; a plain upgrade clears it and applies nothing. `IdentityControls` marks a color or reset as user-set.
- **Diagnostics.** The doctor `ownership` section counts placeholders as `placeholder: agent process not yet identified`, apart from `shared-runtime`. The capability matrix row "Conversation whose first hook cannot identify the agent process" is supported for both providers.

## Per task

| Task | Changed | Verified by |
| --- | --- | --- |
| 1.1 | `NativeAdoption`, `CaptureAdoption`, `Observation` | `PlaceholderClassificationTests`: plain Claude GUID, Claude Bell Tower with no process, Codex unknown with and without `BELLTOWER_ATTACHMENT`, the Codex shared form; the same id on every hook; a direct capture and a proven shared backend are not placeholders |
| 1.2 | `AttachmentCapture`, `ProcessTable` seam | `PlaceholderClassificationTests.TheIngressGivesEveryProcessLessCapture...` (both providers: one id and one file per session, two sessions two) |
| 2.1 | `SessionReducer` | `PlaceholderBindingTests` (42 cases, both providers, unordered and causal): every table row, an open wait kept and resolved after the upgrade, late upgrade, ended session, not a registration, legacy replay, journal replay in any order |
| 2.2 | the shared step | `PlaceholderAdoptionTests` (both providers, both ingestion paths): every scenario of the two requirements; Bell Tower and plain launches; first hook and every hook process-less; process-less hook after identification; a nested agent inheriting `att-` upgrades only to its own `OwnId` (Claude and Codex); an unproven Codex provisional capture stays on the placeholder; a proven shared backend is not upgraded (Codex; not applicable to Claude, and the reducer rule is covered for both providers in `PlaceholderBindingTests`); separate placeholders in one directory; mixed simultaneous two Claude plus two Codex |
| 3.1 | `IdentityStore`, `SessionIdentity`, `IdentityControls`, `CaptureAdoption` | `PlaceholderAdoptionTests`: launch name, change and palette shown after the upgrade; user name, change and color kept; plain upgrade applies nothing; a second identified hook applies nothing; an identity without a palette origin keeps its palette |
| 4.1 | `CaptureHealthReporter`, `DiagnosticsReporter`, `CapabilityMatrix`, `docs/compatibility.md` | `PlaceholderDiagnosticsTests` (doctor counts, matrix row for both providers, doc row in sync) |
| 4.2 | `docs/architecture.md`, `docs/attachment-health.md`, `docs/compatibility.md`, `docs/distribution-validation.md`, `docs/follow-ups.md` | read against the implemented rule; both providers named |
| 5.1 | `FaultGroupRun`, `ProviderModel` | one run, see below |

## Existing tests changed (a consequence of the specified behavior)

A capture with no process now claims no launch identity or presentation, and the launch's exit ends only the session bound to its attachment. Four existing tests used a fake agent with no provider-named ancestor and relied on that capture being direct. They passed in my interactive shell only because the test host sat under a real `claude.exe`; a detached (CI-like) run failed them. They now give the fake a provider-named process image (a copy of `cmd.exe`, as the Codex variants already did): `PowerShellModuleTests.SessionFunctionsLaunchNativeChildrenAndRestoreShellEnvironment` (Claude variants), `PrelaunchPresentationTests.ColorPrecedesTheNativeAgentAndItsFirstHookUsesTheSamePalette`, and two `LaunchConsumptionAllocationTests` (their fixture attachments now carry a process).

## Checks

- `dotnet build -c Release --no-restore` -> passed (0 warnings, 0 errors).
- Relevant tests (`Placeholder*`, `CapabilityMatrix`, `FaultInjection`, `LaunchConsumption`, the two PowerShell launch classes) -> passed.
- Full .NET suite with `scripts/test-with-retry.ps1`, run detached from any provider ancestor -> passed (exit 0): 2347 tests, 3 failed on the first run and passed on retry. Flakes by name: `CodexTransportTests.ReplacementIsReportedAfterARestartEvenWhenAFailedAttemptHappenedInBetween`, `CodexSharedRuntimeServiceTests.AStalledSharedBackendBacksOffThePermissionPumpForTheWholeHome`, `HookMaintenanceTests.CleanupHashingDoesNotBlockGeneratedClaudeCodexOrMixedLegacyHooks`. An earlier full run, before the test fixes above, also failed `CodexSharedAccessTests.ARootThreadWhoseIdentifiersAgreeIsMappedAndReadWithoutTurnsOrResume` once; it passed alone and in the last full run.
- `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <21 changed .cs files>` -> passed.
- Node tests: not run (`vscode/` unchanged).

## Task 5.1: `faults-and-rollback` field acceptance

One run: `./scripts/field-acceptance.ps1 -Scenario faults-and-rollback` (baseline 0.1.9 downloaded from the public release, candidate built from this working tree). Result under `artifacts/field-acceptance/runs/20261127-195842/` (not committed).

Result: **FAILED, 173 of 177 checks passed, exit 1.**

- Required passes, in the Claude Code, Codex and mixed groups: `candidate/null-process-startup`, `null-process-repaired` (renamed from `null-process-repaired-or-unavailable`; process captured and verified live for the `heal` conversation of both providers), `null-process-later-hooks/heal` (one session on its own attachment with the applied `PreToolUse` operation and one wait), `null-process-plain-startup/ghostplain` (one stable attachment identifier in the journal, one wait, session on the placeholder), `null-process-unavailable` (ghosts read unavailable after the grace, never working) and `null-process-ancestry`. All passed. The rollback liveness check now expects verified-live for the Codex heal conversation as well (it follows the candidate's verdict) and passed.
- The 4 failures are not among the assigned checks: `upgrade/` and `reupgrade/candidate-hooks-applied-after-setup-refresh/wait-plain` for Codex, in the Codex group and in the mixed group. They were declared expected failures (the documented 0.1.11 limitation, user decision 2026-11-26) and failed because the loss no longer occurs: the plain `codex --no-daemon` conversation that 0.1.9 registered under `codex-session-<hash>` is now followed by the candidate tray (that record is a placeholder, so the first direct hook upgrades the session; the check's own detail reads "was applied ... UNEXPECTED, the documented loss did not occur"). The `rollback/` expected failures (a rolled-back 0.1.9 tray) are unchanged and passed as expected.
- After the run I changed `ProbeCandidateAfterSetup` so the candidate-phase `wait-plain` checks are required passes for every launch kind (the loss stays expected only under the rolled-back 0.1.9 tray), and updated the limitation text and docs to match. **That change was not run again** (one run per check). It is an expectation flip taken from the recorded detail of the failed run and is unverified.

## Decisions and design notes for the orchestrator

1. **Presentation at upgrade is detected from the identity, not from reducer state.** Design decision 3 says the consumer applies the values at the upgrade. `HookIngestor` has no tray state, so both paths use one rule: a placeholder-created identity carries `LaunchPresentationPending`, and the first direct capture of that conversation clears it and, for a Bell Tower launch that kept its identity, applies the values. This gives "once" without reducer state. Consequence: an identity created before this change (for example an open 0.1.11 conversation) has no pending mark, so its session is upgraded and recovers, but no launch name, change or palette is applied to it. The recovery wording ("recovers at its next identified hook") holds; the launch presentation for such an already-open conversation is not applied (the terminal already shows the launch palette).
2. **The upgrade is marked on the observation by the consumer (`SupersedesAttachmentId`) rather than derived by the reducer from the session.** The reducer upgrades when a direct observation names the session's current attachment as its placeholder. The consumer sets it when the conversation's `SharedId` record exists and is a placeholder. This is what lets a session registered by 0.1.9 or 0.1.11 under the old shared-shaped record upgrade, and it is the cause of the extra harness flip above. A conversation that 0.1.9 registered as a real shared backend has no mode on its old record and would also read as a placeholder; once a later hook of that backend arrives its mode is learned and it stops being one.
3. **A process-less Bell Tower launch that never finds its process** now has no launch name or palette in the tray and is not ended by the launch's exit (it becomes unavailable after the grace, or ends at its `SessionEnd` hook). This follows the spec (a placeholder claims nothing; only a launch-proved direct attachment owns the launch identity) and only occurs when the hook cannot see the provider process.
4. A process-less hook for a session already bound to a direct attachment still creates the conversation's placeholder record once (one small extra attachment file per conversation, not per hook). The session is untouched.
5. `ProviderModel.NullProcessPlainStartupGetsFreshIds` was removed (no longer true); `UnclassifiedStartupFailsClosed` stays as a fact about the adapter shape. `LossPredicates.FreshIdLoss` is no longer used by the harness but is still unit-tested; left in place.
6. Compatibility: no capture protocol change, no stored-record rewrite, and all new fields are optional and additive. 0.1.11 readers ignore them through `AdditionalData`.

## Not run

- Task 6.3 (installed dev-build check), the node tests, and a second harness run (see above).

## Pending release notes

No file collects unreleased changes (`docs/release-notes-0.1.11.md` is versioned and was not touched). Entry for the first release that includes this fix:

- **Fixed (Claude Code and Codex): a conversation whose first hook cannot identify the agent process no longer loses its later events.** Such a hook now belongs to one stable placeholder for its conversation, instead of a random per-hook identifier (plain Claude Code, ANALYSIS-242) or a shared identity that dropped later hooks (Bell Tower-launched and plain Codex, ANALYSIS-265 and the plain variant of ANALYSIS-241). The next hook that identifies the agent process upgrades the conversation to that process's own attachment and keeps its pending waits. A Bell Tower launch is upgraded only after its launch proof, and then shows its name, change and palette.
- **An open conversation affected by 0.1.11 recovers at its next identified hook; no restart is needed**, and setup does not need to be rerun for this fix. (Its launch name and palette are not re-applied if its identity was created before the upgrade.)
- Remove the 0.1.11 "Known regression (Codex)" entry from the known limitations of the release that carries this fix. After a manual rollback to 0.1.9, a plain `codex --no-daemon` conversation that 0.1.9 registered is still not followed by 0.1.9 until it registers again.
