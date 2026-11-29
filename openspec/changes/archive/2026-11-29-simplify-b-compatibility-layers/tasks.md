# Tasks

Read first: `proposal.md`, `design.md`, the delta specs, and `.agents/roles/project-facts.md` ("Scope of robustness" and "Tests"). This is change 2 of 4. Before starting, check that `simplify-a-install-and-switching` is implemented on the base branch (the stable ingress path exists in `IngressProvision`). If it isn't, stop and report.

## 1. Observations in the current shape

- [x] 1.1 Remove the legacy permission re-derivation and `AdapterRevision` and `HumanWaitRevision`. Make `Observation.Placeholder` a plain `bool`, and remove the "predates the field" branch. Remove the legacy meaning of a missing `RuntimeApprovalRevision`, and the legacy wait shapes in `SessionState`, `WaitState` and `SessionReducer` (design decision 1). Verify that the reducer tests for Claude Code and Codex (one theory per behavior) pass for: placeholder binding and upgrade, confirmed and provisional waits, episodes, and acknowledgment after a restart.
- [x] 1.2 Remove legacy-producer tracking (`ProducerObservation`, `RecordProducer`, `*-ingress-revision.json`, the call in `CaptureConsumer` and the doctor notice). Verify that doctor's confirmation coverage still reports each provider's confirmation signal, using one theory over the provider.

## 2. One health representation

- [x] 2.1 Make `AttachmentEvidence` the only stored health and ownership source, as in design decision 2. Derive or remove `Attachment.Health`, `Ownership` and `UnverifiedSince`, remove the revision stamp and the unusable-revision path, keep `Generation`, and stop `ConversationLifecycle` writing legacy fields. Verify that the attachment health tests, matched for Claude Code and Codex, still give `verified-live`, `confirmed-ended` and `unverified` as before, and that the overview and doctor show the same states.

## 3. Records and stores

- [x] 3.1 Remove `[JsonExtensionData]` from the monitoring-state records in the right-hand column of design decision 3, and the `AdditionalData` copying. Verify with one test that an unknown field in `AppConfig` and in `SessionIdentity` survives a read and write, and that the build passes.
- [x] 3.2 Remove `.bak` backups and recovery (`AtomicFile`, `StateSnapshotStore`, `IdentityStore`). Make unreadable `state.json` yield empty state with one log line. Have the tray delete leftover `inbox/`, `*-ingress-revision.json` and `.bak` files once at startup, best effort. Verify with one test for each case: corrupt state gives an empty start with the queued captures consumed and identities kept, and the leftovers are removed.
- [x] 3.3 Remove the byte budget (design decision 4), keeping the count, age and settle compaction, and simplify the drain's compaction gate. Verify with tests: compaction after the settle interval, a delayed earlier event after compaction, a resume after compaction, and the ended-count cap. These map to the scenarios of "Bounded monitoring state retention", with both providers as theory data.
- [x] 3.4 Rewrite `RefreshHealth` as in design decision 5. Verify with tests that a repeated failure is logged once until its reason changes, that recovery logs one line, and that doctor reads `failingSince` and `lastSuccess`.
- [x] 3.5 Remove the comments about older shapes in `ProviderTitleState` and `TitleRestoreStore`. Verify by reading the diff.

## 4. One ingest path

- [x] 4.1 Remove the `event` command, the `inbox/` path, `DataPaths.Inbox`, `CaptureProtocol.InboxName`, doctor's inbox count, the null-plan "normalized event path" in `IngressProvision`, and `CaptureEnvelope.Role` (design decision 6). Move every test and tool caller to capture envelopes. Verify that `git grep -n "Inbox\|\"event\"" -- src tests tools` finds no use of the removed path, and that the full suite passes.

## 5. Tests and docs

- [x] 5.1 Apply the "Tests" rules to the remaining tests of the reducer, stores and capture consumer (design decision 7). Delete the duplicates, merge Claude Code and Codex twins into theories, and remove tests of removed code. Verify that the suite passes, and record the line counts before and after for `tests/BellTower.Tests/Core`, `IO` and `Providers` in `evidence/test-size.md`.
- [x] 5.2 Update the docs:
  - `docs/hook-ingress.md`: remove the legacy inbox, the `role` field and the additive-snapshot paragraph;
  - `docs/architecture.md`;
  - `docs/follow-ups.md`: delete the `bound-ended-session-state` entries;
  - a pending release-notes entry: monitoring state may reset once, and names, colors and change associations are kept.

  Verify that the docs no longer describe removed paths as current.

## 6. Acceptance

- [x] 6.1 Run the Release build, the full .NET suite, the VS Code tests, format verification and `openspec validate simplify-b-compatibility-layers --strict`, and record the results.
- [x] 6.2 One QA review and one code-analyzer review of the stable implementation target. Fix blocking findings, and record suggestions as deferred.
- [x] 6.3 Installed check with the user's explicit authorization. Switch to a dev build of this change with `./scripts/install-dev.ps1` while a Claude Code and a Codex session run. Confirm that both sessions reappear with their names and colors, and that a permission wait in each appears and clears. Record the result, or "Not performed".
