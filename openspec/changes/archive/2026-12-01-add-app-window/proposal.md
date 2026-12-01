# Proposal

## Why

The tray "Sessions" window cannot be used. Its equal-width grid columns cut off content, it shows internal terms (`unverified`, `exact terminal`, `(pending/dismissed)`), and the sessions that need the user are not sorted to the top. Its bottom panel holds 4 text boxes and 9 ungrouped buttons with two separate save paths. Thirteen settings are spread over tray submenus and an extra WinForms dialog, and their result messages all go to one shared status label. The user does not open the window at all, so it gives nothing on top of the strip.

## What Changes

- Add one Bell Tower application window built with WPF and the built-in Fluent theme, following the Windows light/dark setting. Left navigation has the pages **Sessions**, **Sound**, **Reminders**, **Terminals**, **Updates** and **About**.
- **Sessions page**: shows who needs the user and lets them jump there. Live sessions appear as cards grouped **Needs you**, **Working** and **Idle**. Each card shows its full content without truncation: the accent bar, name, client, attention reason with elapsed time or activity, branch, worktree and folder, and the navigation quality in plain words, with a **Go to session** action.
- **Session detail view**: opened from a card and replaces the list, with a back action. It has labeled sections **Identity** (name, change), **Appearance** (color swatches, random, reset), **Checkout**, **Native title** and **Connection**, with a single **Save** and **Revert** for all editable fields. Claude Code and Codex get the same sections. Where a capability is unavailable for one client, the row states the reason instead of showing disabled buttons.
- **Settings pages** take over every setting now in the tray menu: Mute, Voice, notification volume, microphone-aware voice, notification tone with Test sound (Sound); reminders, replacing `ReminderSettingsForm` (Reminders); native title and color presentation (Terminals); check, install and automatic checks (Updates); version, dev-build details and data folder (About).
- Each page shows its own result messages. The single shared overview status label is removed.
- **Tray menu**: shrinks to **Open Bell Tower**, **Mute**, **Test sound** and **Exit**, plus an update-available item that opens the Updates page. Double-clicking the tray icon opens Sessions. **BREAKING** (UI only): Voice, volume, tone, reminders, native presentation and update controls leave the tray menu. Configuration keys and CLI commands are unchanged.
- The WinForms `OverviewForm` and `ReminderSettingsForm` are removed. The tray icon (`NotifyIcon`), the chip strip and the navigation notices stay WinForms and are not changed.

## Capabilities

### New Capabilities
- `app-window`: the single application window, including navigation, the Sessions page and session detail view, the settings pages, page-local status, live refresh that keeps the user's place and edits, theme, and keyboard operation for both Claude Code and Codex.

### Modified Capabilities
- `attention-notifications`: "Tray controls and running overview" now requires a short tray menu that opens the application window. The all-session overview and the Voice control move into the window.
- `application-distribution`: the "Check for updates automatically" toggle and the Check for updates and Install update actions move from the tray menu to the window's Updates page. The tray still signals an available update.
- `notification-volume`: the volume setting is changed from the window's Sound page instead of a tray submenu.

## Impact

- Code: new WPF window, pages and view models under `src/BellTower/Tray/` (or a new `App/` folder). `TrayApplication` menu and event wiring are rewritten, and messages that went to `overview.SetStatus` are routed to the owning page. `OverviewForm` and `ReminderSettingsForm` are deleted. `SessionViewFactory.Overview` is replaced by a session card projection.
- Build: `BellTower.csproj` already references `Microsoft.WindowsDesktop.App.WPF`. It adds `UseWPF` for XAML compilation and suppresses the experimental `WPF0001` warning for `ThemeMode`. No new package dependency.
- Interop: WPF windows are hosted on the existing WinForms message loop and need modeless keyboard interop.
- Tests: `OverviewControlTests` and `ReminderSettingsFormTests` are replaced by view-model tests. Provider theories cover Claude Code and Codex parity.
- Docs: README and user docs describing tray menu items and the Sessions window.
- Unchanged: configuration format, identity store, CLI, hooks, chip strip, notices and navigation behavior.
