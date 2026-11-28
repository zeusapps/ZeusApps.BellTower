# Proposal

## Why

Each hook capture picks its attachment identity from what it sees right then, and the reducer pins a session to the identity that registered it. When the first hook cannot find the agent process and a later hook can, the identities differ. Every later non-registration event is then ignored, and the conversation silently stops updating.

- **ANALYSIS-265 (regression in 0.1.11).** A Bell Tower-launched Codex conversation whose first hook misses the process registers under the fail-closed shared identity. Its later, identified hooks carry the launch identity and are dropped. The workaround is to restart the conversation. Under 0.1.9, the same conversation was repaired by the later identified hook.
- **ANALYSIS-242 (pre-existing since 0.1.9).** A plain Claude Code conversation whose hooks find no agent process gets a new random identity on every hook. It produces one attachment file per hook and never keeps a session.
- **ANALYSIS-241, plain Codex variant.** A plain Codex conversation registers under the shared identity and drops its later identified hooks, the same way.

This breaks the existing "Recoverable attachment health" requirement, which says a temporary capture failure is repaired on later evidence. This change restores that for both providers without weakening 0.1.11's rule that an inherited launch identifier is never proof of ownership.

## What Changes

- A capture with no agent process identity becomes an explicit **placeholder** for its conversation. Both providers use the same stable `<provider>-session-<hash>` form, which replaces the random per-hook identifier. A placeholder never claims a process, host, terminal or presentation.
- The session binding rule is defined once, where every ingestion path meets (the session reducer):
  - A placeholder event for a session that already has an attachment is delivered to that attachment.
  - A direct, process-backed attachment for a session bound to a placeholder **upgrades** the session: it is rebound to the direct attachment, and its waits, turn, episode and operations are kept.
  - A session bound to a proven shared backend, or to a different direct attachment, keeps the current rule. Only a registration rebinds it, and that clears state.
- A Bell Tower launch still has to pass the existing launch proof before it upgrades a session. When it does, the session gets that launch's name, change and palette, unless the user has already set them for that session.
- The 0.1.11 known-regression notes for ANALYSIS-265 are replaced, and the harness checks that expect the null-process loss now expect the repaired behavior.
- Out of scope: passing `CODEX_HOME` and `CLAUDE_CONFIG_DIR` to a hook-started tray (ANALYSIS-100). That becomes a separate change about the provider home of each session. Also out of scope: removing old random-ID attachment files, which are inert.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `session-tracking`: "Recoverable attachment health" now covers a process-less first capture for both providers and both launch kinds, and adds the placeholder and upgrade behavior. "Conversation and running attachment identity" now requires that a capture with no process not give a conversation a new identity.

## Impact

- **Core:** `NativeAdoption` (placeholder outcome, distinct from a proven shared backend) and `SessionReducer` (deliver and upgrade rules, keeping state on upgrade). The observation carries whether its attachment is a placeholder. A journal written by an older producer is replayed as today.
- **Hosts:** `AttachmentCapture`, so that a missing process no longer mints a random identifier.
- **Ingestion:** `CaptureConsumer` and `HookIngestor` both rely on the shared rule, with no logic of their own. `IdentityStore` applies an upgraded launch's presentation once.
- **Harness:** the `faults-and-rollback` heal and ghost-plain checks for both providers change from expected failure to pass.
- **Docs:**
  - a release-notes entry for whichever release first includes the fix (not tied to a release here);
  - the capability matrix entry for ANALYSIS-265;
  - `docs/distribution-validation.md` (its expected-failure list);
  - `docs/follow-ups.md`, where ANALYSIS-100 is re-scoped.
- **Compatibility:** no change to the capture protocol version or the stored data format. Existing attachment records stay readable.
