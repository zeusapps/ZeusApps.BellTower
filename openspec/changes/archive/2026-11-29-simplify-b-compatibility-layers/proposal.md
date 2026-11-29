# Proposal

## Why

The tray, its stores and its reducer carry a layer of code so that different Bell Tower versions can share `state.json` and so that hook images from before 0.1.9 keep working:
- legacy event shapes re-derived in the reducer;
- legacy wait snapshots;
- a second, "legacy" attachment health representation that is still written "so an older tray reads it";
- revision stamps;
- extension data on monitoring records;
- `.bak` recovery;
- a byte budget with re-encoding passes;
- legacy-producer tracking;
- a second ingest path (the normalized `event` command and the `inbox/` folder).

The user is the only user and accepted on 2026-11-28 that a version switch may reset monitoring state. After `simplify-a-install-and-switching`, every session's hooks run the selected version's ingress, so the tray never sees an older producer. This layer can go.

This is change 2 of 4. It requires `simplify-a-install-and-switching` to be implemented first: the stable ingress path is what guarantees that ingress and tray always belong to the same version. The decisions are recorded in `docs/handoffs/post-0.1.11-handoff.md`, section F (Areas 3 and 4, items 5.1 and 5.4), and in `.agents/roles/project-facts.md`, "Scope of robustness".

## What Changes

- **Old producers.** Remove the re-derivation of permission events from ingress images older than 0.1.9 (a null `AdapterRevision`). Remove legacy-producer tracking: `ProducerObservation`, `RecordProducer`, `*-ingress-revision.json` and the doctor notice.
- **Old snapshots.** Remove the reading of legacy wait shapes: a missing `RuntimeApprovalRevision`, waits without an episode, timing-only snapshots, and "legacy unverified waits keep their episode". A null `Observation.Placeholder` now means false.
- **One health representation.** `AttachmentEvidence` becomes the only source of an attachment's health and ownership. The separately written `Health`, `Ownership` and `UnverifiedSince` fields, the revision stamp and the "unusable revision" path are removed.
- **Extension data.** Drop `[JsonExtensionData]` from monitoring-state and history records. It stays on the user's own data (`AppConfig`, `ReminderSettings`, `UpdateSettings`, `IntegrationOwnership`, `SessionIdentity`) and on the wire `CaptureEnvelope`.
- **State store.**
  - Remove `.bak` backup and recovery for `state.json` and identities: a corrupt file means starting empty.
  - Remove the byte budget: the relieve step, the re-encoding passes that remove ended sessions, and the refused save.
  - Keep the cap on ended sessions (count and age) and the compaction of settled ended sessions, which drops their replay history. Looking more closely at the code, that compaction is what keeps the state small, so it stays.
- **Refresh health.** `RefreshHealth` becomes a small logger. It logs when a failure's reason changes, keeps the reason bounded in length, and stores `failingSince` and `lastSuccess` for doctor. It no longer masks paths or the user name, and it no longer has a per-reason rate-limit map or a time budget.
- **BREAKING (developer tooling): one ingest path.** Remove the normalized `event` command and the `inbox/` folder. Tests and tools feed capture envelopes instead.
- **Remove the ignored `role` envelope field.**
- **Tests:** delete the tests of removed code, and apply the "Tests" rules in `.agents/roles/project-facts.md` to the remaining tests of the reducer, stores and capture consumer.

Out of scope:
- identity, fork and change-association simplification (`simplify-c`);
- hook tray start and doctor wording (`simplify-d`).

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `session-tracking`: bounded monitoring state without a byte budget; failure logging without masking.
- `attention-notifications`: the shared human-wait policy no longer migrates snapshot data from other versions.

## Impact

- **Code:**
  - `src/BellTower/Core`: `SessionReducer`, `SessionState`, `WaitState`, `Observation`, `Attachment`, `AttachmentEvidence`, `ConversationLifecycle`, `AttachmentHealth`, and the records with extension data;
  - `src/BellTower/IO`: `StateStore`, `StateSnapshotStore`, `AtomicFile`, `IdentityStore`, `ConfirmationEvidence`, `RefreshHealth`, `AttachmentStore`, `ProviderTitleState`, `TitleRestoreStore`;
  - `src/BellTower/Providers/CaptureConsumer.cs`, `src/BellTower/Cli/EventCommand.cs`, `src/BellTower/IO/DataPaths.cs`;
  - `src/BellTower.Protocol/CaptureEnvelope.cs`;
  - the attachment-health readers in `Hosts` and `Tray`;
  - `src/BellTower/Diagnostics` (`StateReporter`, `ConfirmationCoverageReporter`, `CaptureHealthReporter`).
- **Tests:** `BoundedStateTests`, `RefreshHealthTests`, `HumanWaitCorrectionTests`, `PermissionNotificationTests`, `StorageTests`, `CaptureTests`, `CliTests`, and every test that writes to `inbox/`.
- **Tools:** `tools/BellTower.FieldAcceptance` and `tools/BellTower.Smoke`, wherever they use the `event` command.
- **Docs:**
  - `docs/hook-ingress.md`: remove the legacy inbox, the role field and the additive-snapshot paragraph;
  - `docs/architecture.md`;
  - `docs/follow-ups.md`: delete the `bound-ended-session-state` entries.
- **User-visible:**
  - After installing this version, monitoring state from an earlier version may be dropped once, and sessions reappear by their next hook.
  - Names, colors, change associations and configuration are kept.
- **Both clients:** every removal is in shared code or applies to both providers' adapters alike. The tests remain matched for Claude Code and Codex.
