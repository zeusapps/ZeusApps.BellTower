# Design

## Context

See proposal.md for the motivation. Observed behavior on the current build:

- Claude Code `/clear` emits `SessionStart` with `source: "clear"` and a new `session_id`. The new transcript starts with `custom-title` and `agent-name` records holding the previous title, and Claude repeats the `custom-title` record later in the transcript.
- The Claude history reader merges each `custom-title` record. A title is "ours" only if it matches the names Bell Tower recorded for *this* identity (`NativeNamePolicy.Ours`). A new identity has none, so the copied title pauses synchronization and becomes `NativeTitle`. `Name = ManualName ?? NativeTitle ?? Subject` then hides all later work.
- `HookOutput` only answers `SessionStart` for `startup` and `resume`.
- Codex sends `SessionStart` with the same source values, including `clear` and `fork` (`openai/codex` `hooks/src/events/session_start.rs`). Codex native names are read through the runtime and are not promoted to `NativeTitle`, but a name found at first synchronization still pauses writes. Whether Codex carries a thread name over on clear, or on `/new` in the same process, is not verified yet.
- `NativeTitleReleased` already exists. It holds a title the user released with **Use Bell Tower name**, causes later copies of that title to be ignored, and is cleared when a different title appears.

## Goals / Non-Goals

**Goals:**

- One shared rule in Core: in a conversation started with the `clear` source, the native name present at the start is carried over and is released, not a user title and not a reason to pause.
- Thin adapters: Claude decides "present at the start" from transcript position, Codex from the runtime name read before the first prompt.
- The stale name is replaced, including once by a fallback name.

**Non-Goals:**

- Linking the new conversation to the cleared one (via its attachment or the previous session ID). The decision is that `/clear` is always a new conversation, so no lineage is needed.
- Changing fork, compact or resume behavior.
- Reclassifying or migrating identities written by earlier builds.

## Decisions

1. **Mark the identity at registration.** When the capture consumer applies a `Register` observation whose `RegistrationSource` is `clear` for a new identity, it sets a provider-neutral marker on the identity (for example `ClearedStart`). The marker is additive and optional, so older identities are unaffected.
   - *Alternative:* detect a copied title by comparing it with the previous session's title on the same attachment. Rejected: it needs lineage, fails when the attachment is a placeholder, and the decision made it unnecessary.

2. **Release the carried-over name through `NativeTitleReleased`.** The shared policy method (for example `NativeNamePolicy.Inherit(identity, name)`) records the name as released. It does not touch `NativeTitle` or the pause state, and closes the start window. Afterwards the existing merge logic ignores repeats and treats a different name as a user rename. The window closes at the first user-prompt observation, or once a native name has been inherited.
   - *Alternative:* a separate "inherited title" field. Rejected: it would duplicate the released-title semantics that already cover "ignore this exact name until it changes".

3. **Claude adapter: position in the transcript.** For a `ClearedStart` identity, `custom-title` records before the first `user` message record are carried over and are passed to `Inherit`. Later records go through the existing merge. Position, not timing, decides, so the result does not depend on when the history pass runs relative to the hooks. It also stays correct after `HistoryState.Reset`, which leaves `NativeTitleReleased` and the marker alone.

4. **Codex adapter: runtime read before the first prompt.** For a `ClearedStart` Codex identity, a native thread name read before the first `UserPromptSubmit` is passed to `Inherit` instead of the first-synchronization pause. If the probe (task 1) shows that Codex never carries a name over, the rule still holds trivially. The adapter change is then limited to routing the start window, and the capability matrix records the result.

5. **Replace the stale name once with a fallback.** The shared write policy normally refuses fallback names. For an identity whose carried-over name was released and that has no Bell Tower publication yet, it allows one write of the resolved name even when that name is a fallback. After that the normal rules apply. For Claude the name lands through the hook title output; for Codex through the runtime write where available.

6. **Claude hook output for `clear`.** `HookOutput.For` accepts `SessionStart` with source `clear`. When the tray has not yet published a snapshot for the new key, the output stays neutral and the next `UserPromptSubmit` delivers the name, as the existing timing rule describes.

7. **Bounded wait at a cleared Claude start.** Only for `SessionStart` with source `clear`, when no fresh snapshot exists for the new key, the hook polls for it for at most about one second, well inside the 3 s hook timeout, and then answers from it or returns neutral output. The capture is queued before the wait starts. If the tray only picks up captures on a timer longer than the wait, the hook wakes the tray through an existing signal, or the wait is sized to one tray pass. The developer measures this; it is not assumed. Startup, resume and prompts do not wait. The fallback name stays the branch name, as for any new session; the user chose this over a separate marker for cleared sessions.
   - *Alternative:* a `new:` marker in the native title until work starts. Rejected by the user: it adds a second naming rule, and the chip and speech would differ from the title.

## Risks / Trade-offs

- [The cleared-start hook ran before the tray had published the new session's name] → Live acceptance showed this race: one cleared session got its title straight away, another kept the old one until a prompt. Decision 7 adds a bounded wait, and the tray presents a newly seen session at its next 250 ms tick instead of after the 2 s overview gate. Known limitation: if an overview pass is already running when the cleared session arrives, the bound can be missed with many sessions or slow Git; the title then lands at the next prompt.
- [The user renames the new conversation to exactly the carried-over name] → It is ignored; documented as a known limitation.
- [Claude changes where it copies the title, for example after the first user message] → The copy would be read as a user rename again. Mitigation: the regression test uses a fixture captured from a real cleared transcript, and live acceptance re-checks it on the installed Claude Code version.
- [Codex behavior cannot be reproduced on the available version] → The parity status stays "unverified" in the capability matrix with the probe result, not "restricted".
- [Already-stuck identities stay stuck] → **Use Bell Tower name** releases them; release notes mention it.

## Migration Plan

None. The marker is additive; identities without it behave as today. Session restarts after an update pick up the new behavior for new clears.
