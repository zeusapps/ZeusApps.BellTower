# Implementation 003 (DEV-FIX1)

Baseline 0e5fa81. Fixes for QA-001, QA-002, ANALYSIS-001, ANALYSIS-002; each awaits independent recheck. Nothing committed, no live checks.

- **QA-001.** The Sessions page `Status` line moved out of the list grid into an outer row of `SessionsPage.xaml`, so navigation, save and native-name messages show over both the list and the detail view.
- **QA-002.**
  - Tone failures (`SoundViewModel` callback) and every explicit update check or install result (`UpdatesViewModel` callback) now go through `ShellViewModel.Show(page, message, raise: true)`. The baseline raised the window after every explicit update outcome, success included, so success also raises.
  - Automatic update check failures: `UpdateDiscovery.RunAsync(token, failed)` reports a failed check once per distinct message; `TrayApplication.UpdateCheckFailed` marshals to the UI thread and shows "Automatic update check failed: ..." on the Updates page with raise. Before this change no background failure was reported anywhere.
  - Test: `AnUpdateFailureReachesTheUpdatesPageAndRaisesTheWindow`.
- **ANALYSIS-001.** `NavigationReasons.WindowOnlyPresentationOff` now says "Turn it on on the Terminals page of the Bell Tower window, or select the tab manually."; the `doctor` setting name says "(Terminals page of the Bell Tower window)"; `NoticeForm` comment says application window; `PageViewModel` comment fixed. Remaining "tray menu" hits in `src` (three comments) say "former tray menu" and are accurate.
- **ANALYSIS-002.** `NativeNameCapability.For(provider).Supported` is the only decision. `NativeNamePolicy.StatusFor` and `NativeNameControl.SetEnabled` branch on it and keep `ClaudeWriteStatus` and `NotSupportedException`. The `_ =>` branch is the unsupported answer. `NativeNameCapability.Status` returns the reason when unsupported, else the stored status. The detail view uses `Status` directly and shows `NativeNameSupport.Caption` ("unfinished work ... not a limit of this session"), which only the Claude Code answer carries. The unknown-provider `ArgumentException` in `SetEnabled` is gone: any unsupported provider now throws `NotSupportedException`.

Checks: build 0 warnings/errors; full suite 1900/1900; format verify passed; review identity `diff=696dccc851f9 untracked=35/0682d3a6d5de`.
