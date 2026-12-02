# Tasks

## 1. Codex probe

- [x] 1.1 Using the installed Codex version, with isolated data and settings, check two things for a thread with a native name: whether clearing it (SessionStart `clear`) or starting `/new` in the same process gives the new thread that name, and whether Bell Tower's runtime read would pause it. Record the version, steps and result in `reports/` as the parity evidence for design decision 4.

## 2. Shared policy

- [x] 2.1 Record a provider-neutral cleared-start marker on a new identity when a `Register` observation has `RegistrationSource` `clear`; verify with a provider theory (Claude and Codex) that a `clear` registration marks the identity and `startup`/`resume`/`fork` do not.
- [x] 2.2 Add the shared inherit rule: a carried-over native name is recorded as released, does not set the native user title, does not pause synchronization, and closes the start window; the first user prompt also closes it. Verify with a provider theory covering inherit, a repeat being ignored, and a later different name pausing.
- [x] 2.3 Allow one fallback-name write for an identity whose carried-over name was released and that has no Bell Tower publication yet; verify with a test that the first resolved fallback name is written once and no later fallback name is.

## 3. Provider adapters

- [x] 3.1 Claude history reader: for a cleared-start identity, pass `custom-title` records before the first user message to the inherit rule; verify with a fixture shaped like a real cleared transcript (head title plus repeats, then a change selection), so the name follows the change and synchronization stays enabled.
- [x] 3.2 Claude hook output: answer `SessionStart` with source `clear` from the published snapshot (neutral when it is missing or stale); verify with a hook-output test for the `clear` source.
- [x] 3.3 Codex adapter: route a native name read before the first prompt of a cleared-start identity to the inherit rule instead of the first-synchronization pause; verify with the provider theory from 2.2 and, if task 1 found no carry-over, record that in the capability matrix.
- [x] 3.4 Claude cleared-start hook: when no fresh snapshot exists, wait for it for at most about one second before returning neutral output (only for `SessionStart` `clear`). Make sure the tray publishes the new session's name within that time; measure the tray's capture pickup and add a wake-up if needed. Verify with a hook-output test using an injected clock or wait: a snapshot that appears during the wait is returned, a missing one gives neutral output after the bound, and startup, resume and prompts do not wait.

## 4. Documentation and diagnostics

- [x] 4.1 Update the capability matrix and the native-name documentation: cleared conversations for both providers, the exact-same-name known limitation, and **Use Bell Tower name** for identities stuck under earlier builds; verify that the matrix test and the docs build pass.

## 5. Verification

- [x] 5.1 Run the build, the full test suite and the formatter verification from the project facts; all pass.
- [x] 5.2 Live acceptance on a dev build: in a Claude Code session named by a change, run `/clear`, then work on another change. The chip, tab title and Claude title follow the new change, and synchronization is not paused. Do the same for Codex per the probe result, with one Claude and one Codex session running at the same time. Record anything not performed as unverified.
