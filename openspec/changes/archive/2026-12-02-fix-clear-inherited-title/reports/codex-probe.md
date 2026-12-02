# Codex probe: does a cleared or new thread carry the thread name

Task 1.1. Parity evidence for design decision 4.

## Version and method

- Installed client: codex-cli 0.172.0.
- Method: source and documentation inspection through the repository documentation workflow (`/openai/codex`, two queries). This is **not a native trial**. An authenticated interactive Codex session with a named thread was not available in the isolated environment, and the user profile and default data directory must not be used, so no thread was cleared and no runtime read was performed.

## Result

- Codex sends `SessionStart` with source `clear` (and `startup`, `resume`, `compact`, `fork`); see `codex-rs/hooks/src/events/session_start.rs`. The hook payload carries a new `session_id` (a new `ThreadId`), so Bell Tower already creates a separate identity for a cleared Codex conversation.
- The inspected documentation describes `thread/start` as creating a thread from the supplied options only, and thread names as per-thread state set by `thread/name/set` or `/rename`. None of the inspected sources shows a thread name being copied from the previous thread on clear or on `/new`. Equally, none states that it is not copied.
- Whether Bell Tower's runtime read would pause such a thread: yes, if a name were present. `CodexNameService.Sync` pauses when the identity has published nothing and the runtime reports a non-empty name (first-synchronization pause), whoever set the name.

## Impact on decision 4

- Carry-over by Codex is unverified, not proven absent. Decision 4 stays as designed: for a cleared-start Codex identity, a native name read before the first prompt goes to the shared inherit rule instead of the pause. If Codex never carries a name over, the rule is never triggered and costs nothing.
- Capability matrix status: Codex cleared conversations are recorded as Unverified (no native trial), not Restricted.
- Live acceptance (task 5.2) should check on a Codex build with a named thread whether `/clear` or `/new` yields a non-empty runtime name; if yes the inherit path is exercised, if no the result closes the probe.
