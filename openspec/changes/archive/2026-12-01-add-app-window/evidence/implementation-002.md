# Implementation 002 (DEV-B)

Baseline: commit 0e5fa81 on branch `add-app-window`; builds on the uncommitted DEV-A work. Tasks: 4.1 to 4.5, 5.1 remainder, 5.2, 6.1 and the Random/Reset pins fix. Nothing committed; no live checks run.

## Per-task status

### 4.1 Sound page
`Tray/Shell/SoundViewModel.cs` over `SettingsPageViewModel` (reads the store whenever the page is shown through `OnShown`, writes through `ConfigStore.Update`, then raises the configuration-changed callback). Controls: Mute, Voice, microphone-aware voice with the current microphone status, notification volume (Off and 10 to 100%), tone (event tones, classic chime, choose WAV starting in `Downloads\tones`), Test sound. Tone errors show as the page's Status. Same config values as the former menu items (`Muted`, `Voice`, `MicrophoneAwareVoice`, `NotificationVolume`, `ToneFile`/`ToneName` through `ToneLibrary`). XAML: DataTemplate in `AppWindow.xaml`.

### 4.2 Reminders page
`RemindersViewModel`: enable applies at once; the five numbers are validated and stored together by Save. Limits and messages as in the old form (1 to 1440 minutes, 1 to 10 count, escalation within the cap); the rejected-value message states the allowed range. `ApplySettings` moved here unchanged (keeps unknown root and reminder fields). `ReminderSettingsForm` and `ReminderSettingsFormTests` deleted; the field-preservation test lives on in `SettingsViewModelTests`.

### 4.3 Terminals page
`TerminalsViewModel`: toggles `NativePresentation`, with the former tooltip text as the explanation.

### 4.4 Updates page
`UpdatesViewModel` over `IUpdateActions`; `TrayUpdateActions` carries the former tray logic (forced check through `UpdateDiscovery`, explicit install through the `update` command process). Shows running and selected versions, the offer, the automatic-check toggle (`updates.enabled`), Check for updates, Install update (enabled only with an offer and not while busy) and the last result. The check message now says "Use Install update on this page."

### 4.5 About page and window title
`AboutViewModel` (version display including dev label and commit, data folder); the window title is `AboutViewModel.WindowTitle(display)`.

### 5.1 remainder
`TrayApplication` builds all page view models; every settings write raises `ConfigurationChanged`, which re-reads `config`. The old submenu code, the reminder dialog call, `CheckUpdateAsync` and the per-item handlers are removed. The status routing from DEV-A is unchanged. `OverviewForm`, `OverviewRow` and `OverviewControlTests` were already deleted (DEV-A); no references remain.

### 5.2 Tray menu
`Tray/TrayMenu.cs`: Open Bell Tower (bold), Update X available (shown only while `updates.Hint()` has an offer; opens the Updates page), separator, Mute, Test sound, separator, Exit. Double-click opens Sessions. Mute writes `Muted`, re-reads the config and reloads the Sound page, and the menu reads `config.Muted` each time it opens, so both agree.

### 6.1 Docs
Updated README, `docs/attention-reminders.md`, `docs/compatibility.md`, `docs/installation.md`, `docs/development.md`, `docs/attachment-health.md`, `docs/assets.md`, and also `docs/architecture.md`, `docs/releases.md`, `docs/session-identity.md`, `docs/session-titles.md`, `docs/validation.md` (stale "overview"/"Sessions window"/tray-menu wording). `docs/release-notes-next.md` has a new entry with a table of where each former menu item lives. A final search for "tray menu", "Sessions window" and "overview" leaves only accurate hits (the new tray menu description and release-note table).

### Random color and Reset pins as draft choices
Random color already was a draft choice (`DraftColor = random`, applied by Save). Reset pins was immediate in DEV-A; it is now `SessionDetailViewModel.ResetPending`: pressing it clears the draft fields and shows "All pins will be reset and a new color chosen when you save"; Save calls `Configure(key, null, null, reset: true)` first and then applies whatever the user edited after pressing it through the usual Configure and Rename calls (compared with the cleared state); Revert clears the pending reset and restores the draft. Test: `ResetPinsIsADraftChoiceAppliedBySaveAndClearedByRevert` (claude/codex theory).

## Tests added (one per behavior)
Sound controls write the menu-equivalent values; sound values re-read when shown; tone error on the page; reminders validation, range and escalation rule with save; reminders keep unknown fields; Terminals toggle raises ConfigurationChanged; Updates check, offer, install, failure and toggle; About/title for stable and dev; tray menu order and update item; reset-pins draft. The existing window smoke test now selects every page, so each template loads.

## Decisions and limits
- Tone selection and Reminders Save do not need the configuration-changed callback for correctness (the tray re-reads config every 250 ms); Reminders and Sound raise it anyway on config writes made through the shared `Write`.
- Reset pins followed by Save can partly apply if a later edit (for example an invalid checkout) fails: the reset is already stored and the error is shown at the field, the draft kept.
- A page that is already shown does not refresh until it is shown again (selected, or the window opened); the tray Mute handler reloads the Sound page explicitly.
- Background update failures are not reported into the window (the tray reported none before either); explicit check and install results show on the Updates page.
- The tray header line "Bell Tower vX" was dropped from the menu; the version is on the About page, the window title and the tray tooltip.
- Not run: live checks (typing, theme, DPI, foreground, tone dialog, real update install), as in DEV-A.
