# Tasks

## 1. Shared policy and settings (Core)

- [x] 1.1 Add the `InPlace` configuration section (`RecentInputMinutes` 1 to 60, default 2; `HeldBackDelayMinutes` 1 to 1440, default 5) with validation, reading a missing section as the defaults; verify with configuration tests for the defaults, a missing section and out-of-range values
- [x] 1.2 Add the in-place decision as a pure function (owning window, foreground window, idle time, recent-input window); verify with tests for match, other window, unknown window, unknown idle and stale input
- [x] 1.3 Make `AlertPolicy` hold back Done and Question episodes that are in place at their first due tick, announce them after the held-back delay if still actionable and not silenced, and drop them otherwise; keep Permission and Error immediate; verify with injected-clock tests, one `[Theory]` over Claude Code and Codex, covering the "Attention in place" and "Held-back announcement" scenarios, including the mixed-session scenario
- [x] 1.4 Make `ReminderPolicy.Advance` leave pending held-back episodes out until their announcement, so the initial delay counts from it; verify with a test that no reminder comes before or together with the held-back announcement, and one that reminders off still lets the announcement through

## 2. Host window facts and tray wiring (Hosts, Tray)

- [x] 2.1 Add a read-only query to the navigators for an attachment's verified owning window: VS Code through the fresh registration and window-ownership verdict, Windows Terminal through the checked `HostTarget.WindowHandle`, none for unverified hosts and the Codex shared backend; verify with tests over fake registrations and windows, without activating any window
- [x] 2.2 Wire the tray tick: read the foreground window and the input idle time, pass the in-place facts, the silenced episodes and the settings to the alert policy, pulse without audio for a held-back episode, pulse with audio for its announcement, pass pending held-back episodes to reminders, and log the hold, announcement and drop; verify with the build, the tests and a functional check on an isolated data folder with fake providers and silent audio
- [x] 2.3 Document the in-place behavior and the held-back announcement in the user documentation of alerts and reminders (`docs/attention-reminders.md` and the README where it describes alert timing); verify the text matches the specs

## 3. Reminders page settings (Tray/Shell)

- [x] 3.1 Add the recent-input window and held-back delay to the Reminders page under their own heading with a one-line explanation, range validation and immediate effect; verify with view-model tests for storing, rejecting out-of-range values and keeping other configuration unchanged
- [x] 3.2 Mention the two settings where the documentation lists the Reminders page settings; verify the text matches the page

## 4. Integration checks

- [x] 4.1 Run the profile's checks (build, tests, interface tests, format check) on Windows and confirm all pass
- [x] 4.2 Live check by the user on a dev build: a Claude Code completion and a Codex question read in place stay silent and sound after the held-back delay if left open; a completion while another window is in front sounds at once; both clients at the same time

## Workflow follow-up

- Archive the change after the reviews and the user's acceptance.
