# Probe: Claude Code hook `sessionTitle`

Date: 2026-11-30. Client: Claude Code 2.1.332.

## 1.1 Headless run (decision 6 branch)

Setup: a fresh scratch directory under `%TEMP%` (outside the repository), a settings file passed with
`--settings` that defined only a `SessionStart` and a `UserPromptSubmit` command hook, and
`--setting-sources local` so no user-level hooks (including any Bell Tower install) were loaded.
Each hook printed `{"hookSpecificOutput":{"hookEventName":"<event>","sessionTitle":"<value>"}}` with a distinct value
(`probe-title-start`, `probe-title-prompt`). One run: `claude -p "Reply with the single word ok." --max-turns 1`.

Result:

- Both hooks ran; the transcript contains a `hook_success` attachment for `SessionStart:startup` carrying the hook output.
- The transcript gains `{"type":"custom-title","customTitle":"probe-title-prompt","sessionId":"<id>"}` records
  (the emitted value, verbatim) and a matching `agent-name` record. The `custom-title` record is re-emitted
  at several points in the file (the title is re-appended as the conversation grows).
- Only the last title is observable at the end of a one-turn run (`probe-title-prompt`, from `UserPromptSubmit`).
  Whether the `SessionStart` value was persisted on its own before it was replaced was not isolated.

Decision 6: a hook-set title IS persisted as a `custom-title` record with the emitted value. Implement the
read-back branch: the history reader confirms a `custom-title` that equals a recently published name, and treats any
other as a native user title.

The probe session's transcript remains in the client's own per-project transcript folder (not edited by this change).

## 1.2 Minimum version and unknown fields

From the public Claude Code changelog:

- `hookSpecificOutput.sessionTitle` for `UserPromptSubmit`: added in 2.1.94.
- `hookSpecificOutput.sessionTitle` for `SessionStart` on startup and resume: added in 2.1.152
  (source `fork` was later reported separately as a SessionStart source).

Minimum version for both hooks: Claude Code 2.1.152. Hook documentation (`code.claude.com/docs/en/hooks`) states the
SessionStart title has "the same effect as `/rename`" and applies for sources `startup`, `resume`, `fork`.

Whether an older client ignores an unknown `sessionTitle` field: not verified (no older client was available to
probe). It is documented as unverified; the design treats the risk as "no title", not a failure.
