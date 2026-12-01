# Tasks

## 1. Hosting spike

- [x] 1.1 Enable XAML compilation (`UseWPF`, suppress `WPF0001`) in `BellTower.csproj` and verify `dotnet build` and the single-file publish both succeed; record the published size before and after in the change evidence
- [ ] 1.2 Add a minimal `AppWindow` (Fluent `ThemeMode=System`, one text box, left navigation list) created on the tray's WinForms STA thread with `ElementHost.EnableModelessKeyboardInterop`, opened from a temporary tray item; verify live that typing, Tab, Enter and Escape work, the theme follows a Windows light/dark switch, the window scales correctly on a second monitor with different DPI, and `Raise()` brings it in front of a focused terminal; record results, and if keyboard interop fails switch to the dedicated-STA-thread fallback and update design.md

## 2. Shared presentation and view-model foundation

- [x] 2.1 Add `SessionPresentation` in Core (group, reason or activity line with elapsed time, unverified wording, navigation sentence, health text, branch/worktree/folder line) and move the navigation sentences out of `ChipView.ToolTip` so chips use it; verify with provider theories for Claude Code and Codex covering each group, unverified waits, every navigation precision, and an unchanged chip tooltip text
- [x] 2.2 Add `NativeNameCapability` (Codex supported, Claude Code "not supported yet" with the reason, session-specific limits from `NativeNamePolicy.StatusFor`) and verify with a provider theory that replaces the `provider == "codex"` check
- [x] 2.3 Add the view-model base (`ObservableObject`, `RelayCommand`), `ShellViewModel` with the six pages and per-page `Status`, and the `Show(page, message, raise)` entry point; verify with a test that a message for one page does not change another page's status

## 3. Sessions page and detail view

- [x] 3.1 Replace `SessionViewFactory.Overview` with a session card projection and implement `SessionsViewModel.Apply` (keyed in-place update, Needs you ordered by longest wait, Working, Idle, counts, empty state); verify with tests for grouping, ordering, group moves, removal of ended sessions, and card instance identity kept across refreshes, as provider theories
- [ ] 3.2 Build the Sessions page XAML (groups, cards with accent bar and wrapping text, Go to session and details actions, double-click and Enter navigate) and verify live at minimum window width that long names, branches and paths wrap without being cut off
- [x] 3.3 Implement `SessionDetailViewModel` (live part replaced on refresh, draft name/change/color/checkout, palette swatches from `Palette.Series`, Random, Reset pins, Save calling `Configure` then `Rename`, field-level validation errors, Revert, discard prompt on back or Escape, ended-session state disabling Save and Go to session, Native title and Connection sections driven by 2.1 and 2.2); verify with tests for save, invalid checkout keeping other edits, revert, refresh during editing, and session ended, as Claude Code/Codex theories
- [ ] 3.4 Build the detail view XAML with labeled sections and back navigation, and verify live that Codex shows native-title actions while Claude Code shows the stated reason with identical other sections

## 4. Settings pages

- [x] 4.1 Implement `SoundViewModel` and page (Mute, Voice, volume Off/10–100%, microphone-aware voice with current mic status, tone: event tones, classic chime, choose WAV starting in Downloads\tones, Test sound; tone errors shown on the page); verify with tests that each control writes the same configuration value as the former menu item and that values are re-read when the page is shown
- [x] 4.2 Implement `RemindersViewModel` and page with the limits and validation moved from `ReminderSettingsForm`; verify with tests for valid save, out-of-range rejection with the allowed range, and the escalation-within-cap rule, then delete `ReminderSettingsForm` and its tests
- [x] 4.3 Implement `TerminalsViewModel` and page (native title and color presentation with the explanation from the former tooltip); verify with a test that toggling writes `NativePresentation` and raises `ConfigurationChanged`
- [x] 4.4 Implement `UpdatesViewModel` and page (running and selected versions, automatic checks toggle, Check for updates, Install update enabled only with an offer, last result); verify with tests over a fake update service for check, no offer, offer, failure and toggle
- [x] 4.5 Implement `AboutViewModel` and page (version display including dev label and commit, data folder) and the window title; verify with a test against `VersionDisplay` for stable and dev builds

## 5. Tray integration

- [x] 5.1 Rewire `TrayApplication`: create the app window, feed `SessionsViewModel.Apply` from the existing refresh, connect session actions (navigate, save, native-name sync, use Bell Tower name) and settings `ConfigurationChanged` to re-read `config`, and route every former `overview.SetStatus`/`Raise` call site to `ShellViewModel.Show` on its page; verify the build and that `OverviewForm` has no remaining references, then delete `OverviewForm`, `OverviewRow` and `OverviewControlTests`
- [ ] 5.2 Shrink the tray menu to Open Bell Tower (default), Update X available (only with an offer, opens Updates), Mute, Test sound and Exit; double-click opens Sessions; verify with a test over the menu builder for item order and the update item's presence, and live that Mute in the tray and on the Sound page stay in agreement

## 6. Documentation

- [x] 6.1 Update README, `docs/attention-reminders.md`, `docs/compatibility.md`, `docs/installation.md`, `docs/development.md`, `docs/attachment-health.md` and `docs/assets.md` so they refer to the application window pages instead of tray menu items and the Sessions grid, and add a release-notes entry in `docs/release-notes-next.md` listing where each former menu item now lives; verify by searching the docs for "tray menu" and "Sessions window" and confirming every remaining hit is accurate

## 7. Acceptance

- [ ] 7.1 Install a dev build and run live acceptance with one Claude Code and one Codex session at the same time: the waiting session appears under Needs you with the matching chip; Go to session from a card, from the detail view and with Enter reaches each terminal; a Claude Code and a Codex identity edit save and show on chip and terminal; a refresh during typing keeps the draft; each settings page changes its value live and a CLI change (`bell-tower volume`) appears on the Sound page; record the results and screenshots in the change evidence
- [x] 7.2 Run the full test suite and `openspec validate add-app-window --strict` and verify both pass
