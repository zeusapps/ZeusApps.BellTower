# Tasks

## 1. Reassertion in the presentation pump

- [x] 1.1 In `src/BellTower/Hosts/TerminalTitlePump.cs`, record the time of each successful write on the destination, and treat an unchanged successful destination as due once the reassertion interval (default 2 minutes, injectable through the constructor alongside `clock`) has passed, writing through the existing write path (design decisions 1–4). Verify with a provider theory (Claude Code, Codex) in `tests/BellTower.Tests/Hosts/PresentationSchedulerTests.cs` using a fake writer and clock: no write before the interval, exactly one rewrite of the same desired value after it, and no Git child for the rewrite.
- [x] 1.2 Verify in the same test file that a failing destination keeps its existing backoff and is never rewritten early, and that two simultaneous sessions (one Claude Code, one Codex) are each rewritten with their own palette and shell.
- [x] 1.3 Log `title-restored` whenever `RestoreUnpresentedAsync` gives back at least one shell for an owner, including a partly failed restore (design decision 5). Verify with one test that ends a presented session and asserts that the log callback receives `title-restored` exactly once, and one test where one of two shells fails and the code is still logged.

## 2. Documentation

- [x] 2.1 Update `docs/session-identity.md` (Color and reset) and `docs/compatibility.md` (session background row, native title and color rows, limitations). Say that the presentation is written again about every 2 minutes for both providers and both hosts, that a manual color reset therefore comes back while presentation is on (opt out through the setting or `-NoBackground`), that Windows Terminal's settings-reload effect on colors is unverified, and that the tray's give-backs are logged as `title-restored` while a managed launch's own exit reset is not. Verify by reading the diff.

## 3. Validation

- [ ] 3.1 Run the full test suite and confirm it is green.
- [ ] 3.2 Installed check, for both providers in Windows Terminal and, where available, VS Code: in a colored session, run a command that resets the background (for example, write OSC 111). Confirm the palette comes back within about 2 minutes, that nothing else in the tab is disturbed, and that exiting still resets the colors and records `title-restored`. In Windows Terminal, also save the settings unchanged while a tab is colored. Record whether the color disappears and comes back, and make the settings-reload wording in `docs/compatibility.md` match (see the 2026-12-19 investigation in `reports/findings.md`). Record which host and provider combinations were exercised, and report any untried ones as unverified.
