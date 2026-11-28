# Design

## Context

See proposal.md, Why, for the defects. These are the current mechanics the design works with:

- **Capture (ingress process).** `AttachmentCapture.Capture` picks the identifier:
  1. `BELLTOWER_ATTACHMENT` when it is set;
  2. otherwise `<provider>-<pid>-<ticks>` for an identified agent;
  3. otherwise `Guid.NewGuid()`.

  `NativeAdoption.Apply` then decides the shape:
  - A Codex `Unknown` capture (which may share a backend) with no process fails closed to `Shared`, which is `codex-session-<hash>`. That is the same shape as a proven shared backend.
  - A Claude `Unknown` capture stays direct with whatever identifier it had, so a plain launch keeps the random GUID.
- **Two ingestion paths meet in the reducer.** The capture spool is read by `CaptureConsumer.Prepare` in the tray. The `bell-tower event` path goes through `HookIngestor.Ingest`, which has no tray state. Both adopt through `AttachmentStore.Adopt` and both end in `SessionReducer.Apply`.
- **The binding.** `SessionReducer.Apply` keys sessions by `provider:sessionId`. When `observation.AttachmentId` differs from the session's, it drops every non-`Register` event. A `Register` rebinds the session and clears its waits, episode, turn, operations and approval memory.
- **Old hook images stay in use after an update.** Hooks run a pinned ingress image until setup is rerun, so a tray with this fix will keep receiving captures from older images for a while (ANALYSIS-5800(b), not fixed here). A fix that lived only in the ingress would not take effect on update.

## Goals / Non-Goals

**Goals:**
- One binding rule in Core for both providers and both ingestion paths, which works on captures from the current and older ingress images.
- Keep the 0.1.11 trust model: process evidence decides direct ownership, and `Reconcile` remains the only gate for a Bell Tower launch.

**Non-Goals:**
- Making the process-tree walk find the agent more often. Why the first hook misses the process is not investigated here; the design tolerates the miss.
- Changing the capture protocol version, the attachment record format, or rewriting existing records.
- Any change to the shared-backend observer path.

## Decisions

### 1. The consumer classifies placeholders from the wire, not from a new producer flag

A capture is a **placeholder** when, after promotion and reconciliation, its attachment has no agent process, is not a proven shared backend (`Evidence.Mode` is not `SharedBackend`), and its identifier is not already stable for the conversation.

- A capture with a launch identifier that the shared policy keeps direct is **not** a placeholder. Today that is a Bell Tower launch of a provider that cannot share a backend, which means Claude Code. It stays the incomplete managed attachment it is today: it keeps its launch palette, is recaptured on later evidence, and ends when its verified launch shell exits (the "Temporary capture failure" and "Verified shell exits" scenarios).
- Only identifiers that change between hooks of one conversation become placeholders: a random identifier, or a fail-closed shared-shaped one for an unproven `Unknown` mode.
- The difference between the providers is the existing adapter fact `MayShareBackend`, not a separate policy. A Codex launch without a process fails closed exactly as in 0.1.11 and gets its launch presentation at the upgrade (decision 3).

The consumer computes this and gives the placeholder the stable identifier `NativeAdoption.SharedId(provider, sessionId)` for both providers, replacing a random GUID or a shared-shaped identifier.

- This runs in the shared adoption step that `CaptureConsumer` and `HookIngestor` both call, so neither path has its own logic.
- The ingress also stops creating a GUID. With no process and no launch identifier it uses the same session-derived identifier, so a new image and an old image agree.
- *Alternative rejected:* a new producer field such as `Placeholder: true`. Captures from a 0.1.11 image would lack it until setup is rerun, which is the very window in which users hit A1.
- *Alternative rejected:* trusting `BELLTOWER_ATTACHMENT` without a process, as 0.1.9 did. It reopens the fail-closed hole: a shared backend that inherits the variable would bind every conversation to one launch.

### 2. The reducer owns the binding rule; the observation carries the classification

The observation gets an additive optional field, set by the consumer, that says whether its attachment is a placeholder. It is stored in the journal, so replay is deterministic. A journal entry without the field is replayed with today's rule, as the spec's replay scenario requires.

`SessionReducer.Apply` resolves an attachment mismatch like this:

| Session bound to | Incoming | Result |
| --- | --- | --- |
| placeholder | placeholder of the same session | same identifier; normal apply |
| placeholder | direct (process-backed, reconciled) | **upgrade**: set `AttachmentId`, keep waits, episode, turn, operations, approval memory and `ApprovalRevision`; then apply the event |
| direct | placeholder | apply the event under the session's current `AttachmentId`; the attachment record is not touched. Exception: a registration that begins a new run (the session ended, or source `resume`) takes today's registration rule and binds to the placeholder, so the next identified hook upgrades (ANALYSIS-001) |
| shared backend, or a different direct | anything | today's rule: only a `Register` rebinds, and it clears state |

- An upgrade is not a registration. It does not reset the `Ended` or `Register` ordering checks. A late upgrade (`observation.At < session.LastObserved`) still upgrades the binding, because a later identified hook is evidence, not a restart. The event itself goes through the normal ordering rules.
- *Alternative rejected:* the rule only in `CaptureConsumer`, which has `AppState`. `HookIngestor` would keep the bug, and replay would not reproduce it.
- *Alternative rejected:* merging the process into the placeholder record and keeping its identifier, as 0.1.9 did. A Bell Tower launch would then lose the presentation and launch shell keyed by its `att-` identifier. The user chose the upgrade on 2026-11-27.

### 3. Launch presentation is applied once, at the upgrade

When a session's identity was created by a placeholder capture, it got no launch name, change or palette, because a placeholder is never direct. When a Bell Tower launch upgrades the session, the consumer applies the launch values through the identity store, under its lock:

- the name, only while `ManualName` is unset;
- the change, only while its origin is not `user`;
- the launch palette from `LaunchPresentationStore.Consume`, only while the palette is still the one derived when the identity was created.

Session identity records whether the user set the name and the change, but not where the palette came from. The guard therefore needs an additive optional palette-origin marker, written when an identity's palette is derived. An identity without the marker counts as user-set, so its palette is kept. This happens once per upgrade, and a plain upgrade applies nothing.

The pending launch presentation is recorded as a mark on the session identity, written when the identity is created from a placeholder. It is not reducer state, because `HookIngestor` has no tray state. Accepted consequence: a Codex conversation already open from 0.1.11, whose identity predates the mark, recovers its session at the next identified hook but does not receive the launch name, change or palette. The terminal already shows the launch palette, because `Start-Codex` and `Start-Claude` prepared it before the agent started. Without this step the tray chip and the terminal would disagree.

### 4. Attachment records

A placeholder record is saved under its session-derived identifier, with `Ownership = "shared-runtime"` (no process, host or presentation, as `Shared` produces today) and evidence mode `Unknown`. It goes through the existing grace and health path: unverified, then unavailable after the grace. After an upgrade the placeholder record is no longer referenced by a session. It is left like any other unreferenced record: one small file per upgraded conversation, with no new cleanup. Old per-hook GUID files are left as they are too (proposal, Out of scope).

## Risks / Trade-offs

- **[Risk] A direct process from the wrong conversation upgrades a session.** → Hooks carry the provider's own `session_id`, and the binding key is `provider:sessionId`, so a capture from another conversation has another key. A nested agent that inherits the launch identifier fails `Reconcile` and gets its own `OwnId`. It then upgrades only its own conversation's placeholder (spec: Unproven launch evidence).
- **[Risk] A proven shared backend is mistaken for a placeholder.** → The classification requires `Mode != SharedBackend`, and a proven backend has a process. The shared-backend scenario is a required regression test.
- **[Risk] Waits are carried into an attachment that does not own them.** → An upgrade only moves from no process to a verified process of the same conversation. Permission confirmation stays scoped to the session's current attachment, so the confirmation rules see the upgraded attachment from then on.
- **[Trade-off] Until setup is rerun, an old ingress image still creates GUIDs for plain Claude.** → The consumer replaces them by Decision 1, so the stored and reduced identity is already stable.
- **[Trade-off] A placeholder record looks like a shared-runtime record in `doctor`.** → Doctor and the capability matrix say "process not yet identified" for mode `Unknown` without a process, separately from the shared-backend wording.

## Migration Plan

- No data migration. New fields are optional, and 0.1.11 readers ignore them through `AdditionalData`.
- Rollback to 0.1.11: the journal fields are ignored and 0.1.11's rule applies again. Known limitation, with no code by user decision (ANALYSIS-002): when 0.1.11 replays the journal, it undoes an upgrade that is still in the session's replay window. A recently upgraded conversation then stops updating until it is resumed or restarted.
- The change is not tied to a release. The release notes of the first release that includes it drop the 0.1.11 "known regression" for ANALYSIS-265. They state that an open affected conversation recovers at its next identified hook, with no restart needed.
