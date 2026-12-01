# Design

## Context

- The tray process runs a WinForms message loop: `TrayHost` calls `Application.Run(app)` on an STA thread. `TrayApplication` owns the `NotifyIcon`, its `ContextMenuStrip`, the chip strip, the notices, audio and the 2-second refresh that calls `OverviewForm.RefreshRows`.
- `OverviewForm` is a `DataGridView` plus a free-form panel of edit controls. It raises `Navigate`, `SaveIdentity`, `ConfigureIdentity`, `SetNativeSync` and `UseBellTowerName`, which `TrayApplication` forwards to `SessionCatalog`, `NativeNameControl` and the navigator. `SetStatus` is also used by the tone picker, update checks and navigation results.
- `BellTower.csproj` already has `UseWindowsForms` and a `FrameworkReference` to `Microsoft.WindowsDesktop.App.WPF`, but no XAML is compiled today.
- .NET 10 WPF includes the Fluent theme. `Window.ThemeMode = ThemeMode.System` follows the Windows light/dark setting. The API is experimental (warning `WPF0001`).
- Identity colors come from `Palette.Series` (12 colors). `SessionCatalog.Configure` validates the checkout path and color and throws `ArgumentException` or `IOException` on bad input.
- Native-name sync works for Codex only. Claude Code support is the separate change `sync-native-session-titles`.

## Goals / Non-Goals

**Goals:**
- One WPF window with page navigation, hosted in the existing tray process and message loop.
- View logic in plain C# view models that can be tested without creating WPF controls.
- One shared presentation mapping (state to plain words) used by the cards, the detail view and the chip tooltips, so the two clients cannot drift apart.

**Non-Goals:**
- Porting the chip strip, the notices or the tray icon to WPF.
- Remembering the window's size and position between runs.
- An MVVM framework, a navigation framework or third-party control packages.
- Adding new settings or changing configuration keys or the CLI.

## Decisions

### WPF window on the WinForms message loop
The tray process keeps `Application.Run` from WinForms. The WPF `Window` is created on the same STA thread, and the WPF dispatcher's messages are pumped by the WinForms loop. `ElementHost.EnableModelessKeyboardInterop(window)` is called once after the window is created so text boxes and keyboard navigation receive input. The window sets `ThemeMode = System` on itself, and the project suppresses `WPF0001`. A `System.Windows.Application` object is not created, so WPF has no second lifetime owner.

*Alternatives:* run WPF on its own thread with its own dispatcher. That gives clean separation, but every event into `TrayApplication` would have to be marshalled between threads, which is new risk for no visible benefit. Hosting WPF inside a WinForms form with `ElementHost` keeps WinForms chrome and loses the Fluent window styling.

The window is created lazily on first open, not at tray start. A tray whose window is never opened does not load WPF, and tray shutdown timing stays as it was before (implementation-001 measured a load-sensitive shutdown regression when WPF was loaded at startup).

*First task is a spike.* It checks that keyboard input, Tab order, the theme, DPI scaling on a second monitor, and `Raise()` foreground behavior all work in this setup before the pages are built. If modeless keyboard interop fails, the fallback is to run the window on a dedicated STA thread.

### Plain view models, XAML views
Each page has a view model that implements `INotifyPropertyChanged` with a small base class: `SessionsViewModel`, `SessionDetailViewModel`, `SoundViewModel`, `RemindersViewModel`, `TerminalsViewModel`, `UpdatesViewModel` and `AboutViewModel`. A `ShellViewModel` holds the current page. Views are XAML `UserControl`s chosen through `DataTemplate`s keyed by view model type. Commands use a minimal `RelayCommand`. View models depend on narrow interfaces (configuration, session actions, update actions, navigation), not on `TrayApplication`, so tests can construct them directly.

*Alternative:* CommunityToolkit.Mvvm. It would add a package and source generators for about 10 classes. Not worth it for this size.

### Keyed in-place session refresh
`TrayApplication`'s existing refresh produces session snapshots as before (`SessionViewFactory` gains a card projection in place of `Overview`). `SessionsViewModel.Apply(snapshots, now)` updates existing `SessionCardViewModel` instances by session key, adds new ones, removes ended ones and moves cards between the three group collections only when their group changes. Because the same card objects stay in place, scroll position, focus and the open detail view are kept without the `original*` workarounds in `OverviewForm`. The list uses a non-virtualized `ItemsControl` in a `ScrollViewer`, which is fine for the expected dozen or fewer sessions.

### Draft separated from live state in the detail view
`SessionDetailViewModel` has two parts. The live part (connection, health, native-title status, resolved checkout) is replaced on every refresh. The draft part (name, change, color, checkout path) is copied from the identity when the view opens and is changed only by the user, Save or Revert. Save calls `SessionCatalog.Configure` first, since it validates checkout and color and throws before writing, and then `Rename`. A validation error is mapped to the field that caused it, and the draft is kept. This is two writes, not a transaction. A failure in `Rename` after `Configure` succeeded leaves the color and checkout saved, which is accepted for this single-user tool.

### One shared presentation mapping
A `SessionPresentation` class in Core maps `SessionState`, the identity, `GitContext` and navigation precision to the plain-language texts: group, reason or activity line, navigation sentence and health. It moves the navigation sentences from `ChipView.ToolTip` so chips and cards use the same words. It takes no provider-specific branches except through the provider capability below.

### Capability-driven native-title row
The detail view does not check `provider == "codex"`. It asks a shared `NativeNameCapability` (provider and mode) for `Supported` or `Unsupported(reason)`. For Claude Code the reason is "Writing Claude Code native titles is not supported yet", and `sync-native-session-titles` will change that answer in one place. Session-specific limits, such as a shared backend or a paused name, come from the existing `NativeNamePolicy.StatusFor`. "Use Bell Tower name" releases a native title the session already has rather than synchronizing one, so it is offered for any client whose identity holds a native title, as the former overview did. Only the sync controls depend on `NativeNameCapability`.

### Settings pages over the existing configuration store
Settings view models read `ConfigStore.Read()` whenever the page is shown and write through the existing `ConfigStore.Update(...)` calls that the menu items use today. After each write they raise `ConfigurationChanged`, and `TrayApplication` re-reads `config` exactly as the menu handlers do now. The Reminders page reuses `ReminderSettingsForm`'s limits and validation, which move into `RemindersViewModel`. The tone picker uses the WPF `OpenFileDialog` with the same Downloads\tones start folder. Mute is shared with the tray menu: both read and write `config.Muted`, and the menu reads it in `Opening` as it does now.

### Page-local status and raising
`ShellViewModel.Show(page, message)` sets that page's `Status` and optionally selects the page and raises the window. `TrayApplication`'s current `overview.SetStatus`/`Raise` call sites map to it: tone selection goes to Sound, update results to Updates, and navigation and identity results to Sessions. `NavigationOutcome.SaveFailedStatus` keeps its wording.

### Tray menu
The `ContextMenuStrip` keeps: Open Bell Tower (bold, default), an "Update X available" item shown only while `updates.Hint()` has an offer and opening the Updates page, Mute, Test sound and Exit. Double-click opens Sessions.

## Risks / Trade-offs

- [Modeless keyboard interop or foreground activation misbehaves when WPF runs on the WinForms loop] → The spike task verifies it first. The fallback is a dedicated STA thread for the window, and the decision is recorded in this design.
- [`ThemeMode` is experimental and may change in a later .NET release] → It is set in one place, and a theme change breaks only the styling.
- [Single-file publish size grows with WPF assemblies] → The WPF framework is already referenced. The spike measures the published size and records the change.
- [Two-write Save can partly apply] → Validating writes go first, and the remaining partial case is documented in the detail view's error message.
- [Some users rely on tray submenus out of habit] → The Open Bell Tower entry is the default item, and the README lists where each former menu item now lives.
- [Exit race: once the window has been opened, an exit during a session refresh can end the tray with an unhandled-exception exit code] → Known limitation, no code. The same refresh shape existed before this change. Monitoring data and the version switch are unaffected because the switch waits for the instance mutex, which is released when the process ends.
- [WPF views are not covered by unit tests] → View models carry the logic and are tested with Claude Code/Codex provider theories. Views are checked through one live acceptance run per page and mixed-client sessions.

## Migration Plan

No data migration: configuration, identities and state files are unchanged. Installing the release replaces the window at the next tray start. Rollback is `bell-tower use <previous version>`. `OverviewForm`, `ReminderSettingsForm` and their tests are deleted in the same change.
