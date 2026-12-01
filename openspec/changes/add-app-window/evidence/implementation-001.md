# Implementation 001 (DEV-A)

Baseline: commit 0e5fa81 on branch `add-app-window`. Tasks: 1.1, 1.2, 2.1, 2.2, 2.3, 3.1, 3.2, 3.3, 3.4. Not committed; the working tree holds the changes.

## Published single-file size (task 1.1)

Command (disposable output folders under `artifacts/`, not the installation):
`dotnet publish src/BellTower/BellTower.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o artifacts/pub-<before|after> --no-restore` (the flags of `scripts/package.ps1`).

| Build | `bell-tower.exe` size |
|---|---|
| Before (0e5fa81, `UseWindowsForms` plus the existing WPF `FrameworkReference`) | 176,471,957 bytes |
| After (`UseWPF`, XAML window and view models) | 176,976,837 bytes |
| Change | +504,880 bytes (+0.29%) |

`dotnet build` and the single-file publish both succeed with `UseWPF` and `WPF0001` suppressed. The WPF runtime assemblies were already in the self-contained bundle through the framework reference, so the growth is the compiled XAML and view-model code.

Build note: `UseWPF` removes the `System.IO` and `System.Net.Http` implicit usings, so both projects add them back with `<Using Include=...>`. WPF and WinForms share type names (`UserControl`, `KeyEventArgs`, `Button`, `MessageBox`, `Application`, `ListBox`); the XAML code-behind files use `using` aliases.

## Per-task status

### 1.1 Enable XAML compilation
Implemented. `UseWPF` and `NoWarn WPF0001` in `src/BellTower/BellTower.csproj`; `UseWPF` also in the test project (the smoke test instantiates the window). Size recorded above.

### 1.2 AppWindow hosting
Implemented as the real shell, not a throwaway: `Tray/Shell/AppWindow.xaml(.cs)` with `ThemeMode="System"`, a left `ListBox` navigation of Sessions, Sound, Reminders, Terminals, Updates, About (Sound to About are `PlaceholderPageViewModel` pages showing their title and their status), created on the tray's STA thread on first open (`TrayApplication.RaiseWindow`), with `ElementHost.EnableModelessKeyboardInterop(window)` called in the window constructor and no `System.Windows.Application`. The tray menu item "Sessions" and the tray double-click call `ShellViewModel.Open()`, which selects Sessions and raises the window. `AppWindow.Raise()` shows or restores the window and uses the existing `WindowActivator.Raise` with the same topmost pulse as `OverviewForm` did. Closing hides the window (`OnClosing` cancels); `Exit()` really closes it on tray exit. Window title: `Bell Tower v<display>` (display includes the dev label and commit).

Verified without a desktop session: one STA smoke test creates the window with a view model holding two cards, shows it off-screen, asserts `Application.Current` is null, that the Fluent resource `TextFillColorSecondaryBrush` resolves on the window, that the navigation has six entries, switches pages and opens a detail view, then closes it (XAML loads and renders without error).

Left for live acceptance 7.1 (not done by me): typing, Tab, Enter and Escape in the text boxes; the theme following a Windows light/dark switch; scaling on a second monitor with different DPI; `Raise()` in front of a focused terminal; the dedicated-STA-thread fallback is not needed unless one of these fails. The design.md decision stays as written until that run.

### 2.1 SessionPresentation
Implemented in `Core/SessionPresentation.cs` (the class already existed with `CodexName` and `Title`): `SessionGroup`, `GroupOf`, `GroupTitle`, `WaitingSince`, `Headline` (reason with elapsed wait, unverified wording, or activity), `HealthText`, `GitLine`, `CheckoutSourceText`, `ProviderLabel`, `ChipNavigation` and `CardNavigation`. `ChipView.ToolTip` now calls `ChipNavigation`; its text is unchanged (literal expectations in the test for every precision). Cards use `CardNavigation`, which states the same facts in "Go to session ..." wording.

### 2.2 NativeNameCapability
Implemented in `Core/NativeNameCapability.cs`: `For(provider)` returns `Supported` (Codex) or `Unsupported` with the reason "Writing Claude Code native titles is not supported yet"; `Status(provider, identity)` adds the session-specific status from `NativeNamePolicy.StatusFor` for a supported client. The detail view uses it instead of a `provider == "codex"` check.

### 2.3 View-model base and shell
Implemented: `ObservableObject`, `RelayCommand` (and a typed one for swatches), `PageViewModel` with per-page `Status`, `ShellViewModel` (six pages, `Current`, `Show(page, message, raise)`, `Open()`, `RaiseRequested`). The shell test checks that a message for one page does not change another page.

### 3.1 Sessions projection and SessionsViewModel
Implemented: `SessionViewFactory.Overview` is replaced by `Cards` (record `SessionCard` replaces `OverviewRow`); `SessionsViewModel.Apply` updates cards by key in place, adds and removes by key, moves a card between the three groups only when its group changes, orders Needs you by longest wait and the other groups by name, and exposes counts, `IsEmpty` and the open detail. `SessionGroupViewModel.Sync` uses Insert/Move/Remove so untouched cards keep their element.

### 3.2 Sessions page XAML
Implemented (`SessionsPage.xaml`): group headers with counts, hidden when empty, empty-state text, cards with accent bar, wrapping name, client, headline, branch/worktree, folder and navigation sentence, Go to session and Details buttons; Enter on a focused card and double-click go to the session. Left for live check: wrapping at the 640 px minimum width (window `MinWidth` 640, `MinHeight` 420), keyboard focus order, and the focus rectangle on the card.

### 3.3 SessionDetailViewModel
Implemented: live part replaced on `Update`, draft part (name, change, color, checkout) changed only by the user, Save, Revert or Reset pins; palette swatches from `Palette.Series`; Random color; Reset pins; Use detected checkout; Save calls `Configure` first and then `Rename`; `ArgumentException` from `Configure` is shown at the Checkout field (or the color field), other errors in a general line, drafts kept; ended-session state disabling Save and Go to session while keeping the draft; Native title section driven by `NativeNameCapability`; Connection section from `SessionPresentation`. Discard confirmation is `SessionsViewModel.TryCloseDetail(confirm)`; the view passes a Yes/No message box, for the back button and Escape.

### 3.4 Detail view XAML
Implemented (`SessionDetailView.xaml`): labeled sections Identity, Appearance, Checkout, Native title and Connection, Back button, Save, Revert and Go to session. Codex shows the three native actions; Claude Code shows the stated reason and the note that it is unfinished work. Left for live check: visual parity of the two clients and the layout.

## Status routing (part of the 5.1 behavior brought forward)
`OverviewForm` is replaced, so the former `overview.SetStatus`/`Raise` call sites now go to `ShellViewModel.Show`: navigation results, save-failed viewed status and "Local state could not be refreshed" go to Sessions; tone selection goes to Sound (failure also raises and selects Sound); update check/install messages go to Updates (raised as before). The tray menu is unchanged (5.2 is later); the "Install update" message still says "Use Install update in the tray menu".

## Deleted
`Tray/OverviewForm.cs`, `Tray/OverviewRow.cs` and `tests/BellTower.Tests/Tray/OverviewControlTests.cs` (nothing references them any more). Task 5.1 still has to verify and tick the deletion. `ReminderSettingsForm` stays (task 4.2); its dialog is shown without an owner now.

## Design deviations and decisions
- Detail view "Use Bell Tower name" is offered for a supported client and also for any client whose identity holds a native title, so a Claude Code user can still release a native title (the former overview offered it for both). The two sync controls are offered only where supported. Whether that reading matches "Native-title controls SHALL be offered only where native-name synchronization is supported" needs a decision.
- `NativeNameCapability.For` takes the provider only; the design says "provider and mode", but no mode is known to the tray today.
- Choosing a swatch pins its accent through `SessionCatalog.Configure` (`Palette.FromColor`), which derives a darker background from the accent, so the stored palette's background differs from the series entry's background. `Configure` was left unchanged.
- Reset pins applies at once and drops unsaved edits (the pins are cleared in the stored identity); it is not a draft action.
- Unavailable-connection sessions and dismissed waits fall under Working or Idle by activity; a dismissed (acknowledged) wait no longer counts as Needs you because `RequiresAttention` is false for it.
- `TraySessionActions` (not `TrayApplication`) implements the window's session actions; navigation from it calls `Navigate(key, hideTimer: false)`, so chip timers are kept. Not covered by a unit test (needs a `TrayApplication`).

- The window is created when it is first opened, not in the tray constructor. With the window created at startup, the tray subprocess of `CliTests.ActualConsumerStartsAndRestartsWithCommittedHealth` (700 ms run) crashed with exit code 0xE0434352 in most runs under CPU load (0 of 6 failures at the baseline commit under the same load, 4 to 6 of 6 with the eager window). A trace showed that tray shutdown took about 300 ms longer once WPF was loaded, long enough for an in-flight refresh continuation to post to the already destroyed WinForms synchronization context and crash the process. Creating the window lazily removes WPF from a tray that never opens its window (6 of 6 pass under the same load) and also avoids loading WPF at startup. Opening the window and then exiting still has the old latent race (a refresh in flight at exit); not addressed.

## Checks
See the handoff block returned with this task. Full suite: 1889 passed. Earlier full runs showed unrelated flaky failures under load (`PresentationSchedulerTests`, `VsCodeWindowNavigationTests`, `CodexSharedRuntimeServiceTests`, `CaptureTests`, `PowerShellModuleTests`); each passed when run alone. `SwitchProcessTests` failed only while a `bin/Release/net10.0-windows/win-x64` self-contained publish folder (created by my size measurement) sat inside the build output the tests copy; after deleting that folder they pass. Do not publish with `-r win-x64` into the default `bin` path before running tests.
