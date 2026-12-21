# Tasks

## 1. Silence the alert on navigation

- [x] 1.1 Add the silence rule as a small testable type (record a mark for a session key and episode; tell whether an alert or reminder item is silenced), safe for a UI-thread write and an audio-thread read, and verify with one provider theory over Claude Code and Codex: a silenced episode's alert and reminder items are silenced, another session's items and a later episode of the same session are not
- [x] 1.2 Make the tray's alert validity check treat silenced alert and reminder items as not current, and verify that the existing audio queue tests still pass
- [x] 1.3 Record the mark for the session's current episode in the tray's navigation entry point before navigation is awaited, for the chip, detail card and application window sources and whatever the result, and verify by code reading that the command-line path does not reach it and that the viewed handling is unchanged
- [x] 1.4 Describe the behavior in `README.md` (chip interaction line) and `docs/installation.md` (chip click paragraph): a click silences that wait's sound and speech at once, without dismissing the chip; verify the text matches the spec

## 2. Verification

- [x] 2.1 Run build, tests, interface tests and the format check from the profile, and verify that all pass
- [ ] 2.2 Live check by the user at gate B, with a dev build: clicking a Claude Code chip and a Codex chip during their announcements stops each at once, and another session's announcement keeps playing

## Workflow follow-up

- Archive the change after the reviews and gate B.
