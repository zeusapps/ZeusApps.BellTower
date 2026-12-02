# Proposal

## Why

`/clear` starts a new conversation with a new session ID, but Claude Code copies the previous conversation's custom title into the new transcript. It writes it on the first line and repeats it throughout. Bell Tower has published no name for the new session yet, so it reads that copied title as a native rename by the user. The title becomes the session's native user title, native-name synchronization pauses, and the name outranks every change the conversation later works on. The terminal title and the strip chip then keep showing an old change through any number of later `/clear`s and side changes. Codex reports the same `clear` session-start source, so the same rule must hold there.

## What Changes

- A conversation started by `/clear` is always a new conversation for naming purposes. A native name carried over from the conversation that was cleared is never treated as a user override, even when the user set it with `/rename` before clearing.
- Copies of the carried-over name are ignored for as long as it stays unchanged. A different name set natively in the new conversation is still a user rename and pauses synchronization as today.
- Bell Tower replaces the carried-over name with the new conversation's resolved name. For Claude Code the name is delivered at the cleared session start as well as at startup, resume and each prompt. If the resolved name comes from a fallback, it is still written once so that the stale name does not stay.
- For Codex, a probe of the clear source and of new threads in the same process (`/new`) decides whether a thread name carries over. The same shared rule applies, with matched scenarios for both clients and mixed simultaneous sessions.
- Known limitation: renaming the new conversation to exactly the carried-over name is ignored.
- Identities already stuck under an earlier build are not reclassified. **Use Bell Tower name** releases them, as it does today.

## Capabilities

### New Capabilities

(none)

### Modified Capabilities

- `session-identity`: adds a requirement that a native name carried over by a cleared conversation is not a user title and is replaced by Bell Tower's name, for both providers.

## Impact

- Shared native-name policy in Core (inherited-name rule, one-time fallback write).
- Claude adapter: transcript history title reading and the session-start hook title output (`clear` source).
- Codex adapter: registration source handling and the runtime name read at a cleared start, after the probe.
- Capability matrix and user documentation for native names and the known limitation.
- Tests: one provider theory for the shared rule, plus a Claude hook-output case for the `clear` source.
