# Probe: Codex `/resume` picker name

Date: 2026-11-30. Client: Codex 0.172.0. Method: source reading of the tagged release (no Codex runtime was started).

Source: `codex-rs/tui/src/resume_picker.rs` at tag `rust-v0.172.0` of the public Codex repository.

- Each picker row carries `thread_name: Option<String>`.
- The displayed label is `thread_name` when set, otherwise the preview text (first user message).
- The picker's search also matches the thread name.

Result: Codex 0.172.0 lists the thread name in its resume picker, so a name written through `thread/name/set`
appears in `/resume`. A trial against a live Codex was not performed.
