# Design

## Context

See `proposal.md` for the motivation. The rules are in `.agents/roles/project-facts.md`, "Scope of robustness" and "Tests". The inventory is in `docs/handoffs/post-0.1.11-handoff.md`, section F, items 3.1 to 3.5, 4.1 to 4.5, 5.1 and 5.4.

**Precondition:** `simplify-a-install-and-switching` is implemented. Every update and switch installs the selected version's ingress at the stable path, so a tray only receives captures from its own version's ingress. The one exception is a switch to a version built before change A (its limitation). Those versions still write capture-v1 with the human-wait fields (since 0.1.9) and the placeholder classification, which happens in the tray, so nothing older than that reaches a tray.

**Where the compatibility code is, at `main` `1c3c499`.** Line numbers may have moved after change A.

| Item | Location |
| --- | --- |
| Re-deriving permission events from producers older than 0.1.9 | `src/BellTower/Core/SessionReducer.cs:198-205`; `Observation.AdapterRevision`, `Observation.HumanWaitRevision` |
| Null `Placeholder` means "earlier binding rule" | `src/BellTower/Core/SessionReducer.cs:44-49`, `Observation.cs:48-50` |
| Legacy wait shapes | `Observation.RuntimeApprovalRevision` ("missing values are legacy"), `SessionState.cs:56,99-100`, `WaitState.cs:9,23`, `SessionReducer.cs:617` |
| Dual health representation | `Core/Attachment.cs:6-8` (`Health`, `UnverifiedSince`, `Ownership`); `AttachmentEvidence.cs:78-140` (`Revision`, `IsUnusableRevision`, "older readers retain it as extension data"); `ConversationLifecycle.cs:72-73,90,104`; `IO/AttachmentStore.cs:107`. About 28 readers of `Health` and `UnverifiedSince` across `Core`, `Hosts`, `IO` and `Tray`. |
| Extension data | `[JsonExtensionData]` on 20 records; see decision 3 |
| Legacy producer tracking | `IO/ConfirmationEvidence.cs:10-55`, `Providers/CaptureConsumer.cs:20`, and its doctor use in `Diagnostics/ConfirmationCoverageReporter.cs` |
| `.bak` recovery | `IO/AtomicFile.cs:7-22` (`backup:`), `IO/StateSnapshotStore.cs:20,88`, `IO/IdentityStore.cs:55,209` |
| Byte budget | `IO/StateSnapshotStore.cs` (`DefaultBudgetBytes`, relieve, fallback passes, `Encodes`), `IO/StateStore.cs:25-27,92-110` (budget gating), `scripts/install-dev.ps1` (gone after change A) |
| Refresh health | `IO/RefreshHealth.cs` (235 lines) |
| Second ingest path | `Cli/EventCommand.cs`, `IO/DataPaths.Inbox`, `IO/StateStore.cs:240-244`, `Providers/CaptureConsumer.cs:30-35`, the inbox count in `Diagnostics/CaptureHealthReporter.cs`, and `CaptureProtocol.InboxName` |
| Ignored `role` field | `src/BellTower.Protocol/CaptureEnvelope.cs:22` |

## Goals / Non-Goals

**Goals:** one shape for each record, one way in for captures, and one health representation, with no code that reads what another version wrote.

**Non-Goals:**
- Changing the alert behavior: the wait model, grace periods, episodes and reminders stay as they are.
- Changing `CausalSessionReducer`'s ordering window.
- Changing identity and change association. That's `simplify-c`.

## Decisions

### 1. Observations are read in the current shape only

- Remove the re-derivation branch at `SessionReducer.cs:198-205` and the `AdapterRevision` and `HumanWaitRevision` fields. The adapters always set the human-wait fields.
- `Observation.Placeholder` becomes a plain `bool`, defaulting to false, and the "predates the placeholder field" branch of the binding condition goes. The binding table of `fix-null-process-hook-identity` is otherwise unchanged.
- `RuntimeApprovalRevision` stays as a generation counter. Only its "missing means legacy, cannot confirm" meaning is removed: a missing value now means "no runtime inspection", which already cannot confirm.

Alternative considered: keep the branches as dead-but-harmless code. Rejected, because each one doubles the cases a reviewer has to reason about in the reducer's hardest conditions.

### 2. One health representation

`AttachmentEvidence` becomes the stored source of truth for health and ownership.
- `Attachment.Health`, `Ownership` and `UnverifiedSince` stop being stored fields. Where readers need them, they become computed, non-serialized properties derived from the evidence: conversation health, lifecycle owner, and the time the conversation was last observed.
- Remove `AttachmentEvidence.Revision`, `CurrentRevision`, `IsUnusableRevision` and the conservative "derived view for records without usable evidence".
- `Generation` stays. It ties evidence to the process it describes, and mismatched evidence is discarded when the process changes. That's correctness for process reuse, not compatibility.
- `ConversationLifecycle` stops writing the legacy fields.

The developer chooses per reader whether to use the computed property or read the evidence directly, whichever is simpler. The observable health states (`verified-live`, `confirmed-ended`, `unverified`) and what doctor and the tray show stay the same.

### 3. Extension data only on the user's data

| Keep `[JsonExtensionData]` | Remove it |
| --- | --- |
| `AppConfig`, `ReminderSettings`, `UpdateSettings`, `Setup/IntegrationOwnership`, `SessionIdentity`, `Protocol/CaptureEnvelope` | `AppState`, `SessionState`, `WaitState`, `Attachment`, `AttachmentEvidence` (all four places), `HostTarget`, `ReminderReceipt`, `EscalationEligibility`, `TitleRestore`, `LaunchPresentation`, `Observation` |

What's kept protects the user's settings and names across a switch to another version and back, and lets ingress and tray tolerate an added field. Remove the copying of `AdditionalData` in `CausalSessionReducer` and `AttachmentStore` along with it.

### 4. State store

- **`AtomicFile.Write`:** drop the `backup` parameter. Writes are always temp file, then replace.
- **`StateSnapshotStore.Read`:** read `state.json`. If it's missing, corrupt or doesn't validate (`SchemaVersion == 1`), return a new `AppState` and log one line.
- **`IdentityStore`:** read only the main file.
- **Byte budget:** remove `DefaultBudgetBytes`, the budget parameter, `relieve`, the fallback passes, `Encodes` and the refused save. `Save` encodes once and writes.
- **Kept:** `MaxEndedSessions` (200), `EndedRetention` (30 days) and `SettleInterval` compaction in `StateStore`. Compaction keeps the state small, so the budget has nothing left to do. The drain no longer needs the "backlog skips compaction unless over budget" special case: compaction runs every drain for sessions that are ended and settled.
- **Unchanged:** the crash-safe drain (commit receipts before deleting captures) and receipt retention.

### 5. RefreshHealth

It becomes about 50 lines:
- **`Failed(exception)`:** the reason is the exception type plus its message, truncated to 200 characters. It logs only when the reason differs from the last logged one, and records `failingSince` on the first failure.
- **`Succeeded()`:** logs one recovery line if a failure was recorded, and sets `lastSuccess`.

The record keeps the same file and fields for doctor. Remove the masking (`Describe` with its profile, user-name and path rules and its time budget), the map of distinct reasons and the repeat interval. The user agreed on 2026-11-28 that the masking can go. The commit hygiene rules still apply to anything quoted into committed files.

### 6. One ingest path

- Remove `EventCommand` and its registration, the `inbox/` read in `CaptureConsumer` and `StateStore`, `DataPaths.Inbox`, `CaptureProtocol.InboxName`, and the inbox count in doctor.
- Tests and tools that wrote normalized events to `inbox/` write capture envelopes through the existing spool helper (`CaptureSpool`) instead. Add one small shared test helper for building an envelope, if none exists.
- `IngressProvision.Plan` returning null for a development CLI ("keeps its separately tested normalized event path") goes too. A development CLI without a package simply has no fast ingress, and setup says so.
- Producers inside the tray (the Codex runtime approval pump, the Claude decline reader, a launch's end and `AttachmentLifecycle.Detach`) wrote observations to `inbox/` too. They are not hooks, so they don't become capture envelopes, which would run the consumer's adoption, identity and hook-delivery steps. They call `StateStore.Record(observation)`, which reduces the observation under the state lock (decided during apply, 2026-11-28).
- `CaptureProtocol.InboxName` named the live capture spool, not the legacy inbox, so it is renamed `SpoolName` rather than removed.
- Remove `CaptureEnvelope.Role` and the docs line "legacy `role` is read and ignored".

### 7. Tests

Apply the "Tests" rules.
- Delete the tests for legacy shapes, legacy producers, the budget fallback, `.bak` recovery, the masking rules and the inbox path.
- Merge what remains in `BoundedStateTests`, `RefreshHealthTests`, `HumanWaitCorrectionTests` and `PermissionNotificationTests` into one test per behavior, with Claude Code and Codex as theory data.
- Add one test for the new behavior of reading unreadable state (empty state, captures consumed, identities kept).

## Risks / Trade-offs

- **[Risk] Some test or tool relies on `inbox/` in a way not listed here.** → The build and the full suite fail, and the developer moves that caller to envelopes. `git grep` for `Inbox` and `"event"` before closing.
- **[Risk] A reader of `Health` subtly depends on the stored legacy value differing from the evidence.** → The matched Claude Code and Codex health tests, plus an installed check of the session overview, cover the visible states.
- **[Trade-off] The first start of this version after an earlier one may drop monitoring state.** → Accepted by the user. Names, colors and change associations live in the identity store, which is kept.
- **[Trade-off] Log lines may now contain local paths.** → Logs are local, and the commit hygiene rules cover what gets committed.

## Migration Plan

No user action. On the first start after the update, a monitoring state the new version can't read is replaced by empty state. Leftover `inbox/`, `*-ingress-revision.json` and `.bak` files in the data directory are deleted once by the tray at startup (best effort) and never read again.
