> Saved by the orchestrator. Reviewer: AN-R2 code-analyzer; client: Claude Code 2.1.333, delegated code-analyzer subagent (non-interactive); model: claude-opus-5-5. The client refused the reviewer's own write of this report ("The client refused my write of `reports/analysis-002.md` once and I did not retry, so the full report text is below for you to save"). The text below is the returned report, verbatim.

# Analysis report: add-app-window / AN-R2

## Review target

- Reviewer / role: AN-R2 / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.333 / delegated code-analyzer subagent (non-interactive) / claude-opus-5-5
- Date: 2026-12-01T13:16Z
- Change root / assignment: `openspec/changes/add-app-window` / AN-R2 (recheck)
- Task and requirement references: ANALYSIS-001, ANALYSIS-002 ([analysis-001](analysis-001.md)); developer handoff [implementation-003](../evidence/implementation-003.md); app-window "Session detail parity between clients", "Settings pages", "Page-local status messages"
- Scope and relevant neighboring paths:
  - Recheck: `src/BellTower/Hosts/NavigationReasons.cs`, `src/BellTower/Diagnostics/DiagnosticsReporter.cs`, `src/BellTower/Tray/NoticeForm.cs`, `src/BellTower/Core/NativeNameCapability.cs`, `src/BellTower/Core/NativeNamePolicy.cs`, `src/BellTower/Sessions/NativeNameControl.cs`, `src/BellTower/Tray/Shell/SessionDetailViewModel.cs`, `src/BellTower/Tray/Shell/SessionDetailView.xaml`
  - Light regression: `src/BellTower/Updates/UpdateDiscovery.cs`, `src/BellTower/Tray/TrayApplication.cs` (update failure callback, status routing), `src/BellTower/Tray/Shell/SoundViewModel.cs`, `src/BellTower/Tray/Shell/UpdatesViewModel.cs`, `tests/BellTower.Tests/Tray/Shell/SettingsViewModelTests.cs`
  - Neighbors read: `src/BellTower/Sessions/SessionCatalog.cs`, `src/BellTower/Updates/ReleaseClient.cs`
- Baseline commit: 0e5fa81 (branch `add-app-window`, dirty tree)
- Implementation identity: `./scripts/review-identity.ps1 -Baseline 0e5fa81 -Paths src tests docs README.md` before the analysis printed `Summary: head=0e5fa81 baseline=0e5fa81 files=66 diff=696dccc851f9 untracked=35/0682d3a6d5de`, which matches the assignment.
- Before/after identity: the same command after the analysis printed the identical summary. There were no unexpected edits.
- Prior reports / rechecked findings: [analysis-001](analysis-001.md); ANALYSIS-001, ANALYSIS-002. ANALYSIS-003 to ANALYSIS-007 are deferred and out of scope.

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| ANALYSIS-001 recheck | Case-insensitive search of `src` for `tray menu` and `Terminals page` | `NavigationReasons.cs:29` and `DiagnosticsReporter.cs:136` now name the Terminals page of the Bell Tower window. The only remaining hits are 3 comments that refer to the former tray menu (`RemindersViewModel.cs:6`, `SettingsPageViewModel.cs:7`, `TrayUpdateActions.cs:8`). | Verified |
| ANALYSIS-002 recheck | Read the fix files and their diff against 0e5fa81; searched `src` for provider-name decisions about native-title writing | `For` is used by `StatusFor`, `SetEnabled` and the detail view, and the caption comes from `NativeNameSupport.Caption`. `NativeNameControl.UseBellTowerName` still decides by provider name. | Still failing (residual) |
| Regression: automatic update failure callback | Read `UpdateDiscovery.RunAsync` and `CheckAsync`, `ReleaseClient`, and `TrayApplication.UpdateCheckFailed` | The callback also reports the cache's "GitHub requested a later retry." short-circuit. That short-circuit runs before the checks for "not due" and "disabled". | ANALYSIS-021 |
| Regression: status routing | Read the `SoundViewModel` and `UpdatesViewModel` callbacks, the `TrayApplication` wiring at lines 85-93, and the new test | The page sets its own `Status`. The callback then calls `shell.Show` with the same page and message, which is a no-op set, and raises the window. `UpdateCheckFailed` marshals through `strip.BeginInvoke` and is guarded by `disposed`, `IsHandleCreated` and a catch of `InvalidOperationException`. The `shell!` lambdas run only after construction. | No finding |
| Parity (Claude Code and Codex) | Inspection | Both clients use the same detail view and status paths; only the capability answer differs. | No new gap |
| Formatting | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <15 fix files>` | exit 0 | Passed |
| Build / tests | Not run | Implementation-003 reports 1900/1900; QA rechecks on the same identity. | Not performed |

## Findings

### ANALYSIS-021: Background update reporting also reports the cached retry short-circuit, even with automatic checks off

- Severity: suggestion
- Related task / requirement: QA-002 fix; app-window "Page-local status messages"
- Locations:
  - `src/BellTower/Updates/UpdateDiscovery.cs:37-40`: the cached `RetryAfter` returns an error before the `!force` "not due" and "disabled" returns.
  - `src/BellTower/Updates/UpdateDiscovery.cs:55-67`: `RunAsync` reports any `Error` once per distinct message, and `reported` is never reset.
  - `src/BellTower/Tray/TrayApplication.cs:216-228`
- Observation: everything below needs a GitHub response that carries `Retry-After`, which is rare for this user.
  - **Double raise:** a check that fails with a `Retry-After` header (`ReleaseClient.cs:26-31`) is reported and raises the window. The next 15-minute pass returns "GitHub requested a later retry." from the cache. That is a new message, so the window raises a second time for the same failure.
  - **Raise with automatic checks off:** the cached retry is checked before the "disabled" and "attempted within a day" conditions. A retry window left by a manual check therefore also raises the window when automatic checks are off.
  - **Raise after a restart:** the cache persists, so the same raise happens again at the next tray start (for example after a version switch) while the retry window lasts.
  - **Missed repeat:** `reported` is never reset, so if the same message recurs after a successful check, it is not reported.
- Proposed improvement and benefit: per the robustness scope, a one-line known limitation is enough. If code is preferred, the smallest fix moves the `!force` "not due"/"disabled" return above the `RetryAfter` short-circuit in `CheckAsync` (a two-line reorder). Forced checks are unchanged.
- Behavior-preservation risks: a forced check from the Updates page must still report "GitHub requested a later retry."
- Evidence type: source observation (not reproduced)
- Verification / measurement plan: if the reorder is chosen, run the existing update discovery tests.
- Relationship: new in the QA-002 fix

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-001 | diff=696dccc851f9 untracked=35/0682d3a6d5de | Both product strings name the Terminals page of the Bell Tower window. The `NoticeForm` comment is fixed. The `src` search leaves only 3 accurate comments about the former tray menu. `ClickReasonTests` uses the constant. | Verified |
| ANALYSIS-002 | diff=696dccc851f9 untracked=35/0682d3a6d5de | Details below | Still failing (one residual copy) |

ANALYSIS-002 details:

- **Fixed:**
  - `NativeNamePolicy.StatusFor` (`NativeNamePolicy.cs:46`) and `NativeNameControl.SetEnabled` (`NativeNameControl.cs:13`) now branch on `NativeNameCapability.For(provider).Supported`. They keep `ClaudeWriteStatus` and the `NotSupportedException`.
  - The detail view model uses `Status` directly (`SessionDetailViewModel.cs:205`).
  - The caption comes from `NativeNameSupport.Caption` (`:206` and `SessionDetailView.xaml:102`).
  - The separate unknown-provider answer is gone. `_ =>` is now the single unsupported answer, which is the "keep it as the single unsupported case" option from analysis-001 rather than a removal.
- **Remaining:** `NativeNameControl.UseBellTowerName` still decides by provider name:
  - `if (session.Provider is not ("codex" or "claude")) throw new ArgumentException(...)`
  - `if (session.Provider == "codex") { SetEnabled(...); return; }`

  When `sync-native-session-titles` turns Claude Code on in `NativeNameCapability`, "Use Bell Tower name" would keep the release-only path for Claude Code unless this method is also edited.
- **Fix:** about 3 lines. Branch on `NativeNameCapability.For(session.Provider).Supported` and drop the unknown-provider guard, as was done in `SetEnabled`.
- **Verification:** the existing native-name control tests for both providers.
- **Not part of this finding:** the `NativePresentationName` format at `SessionCatalog.cs:35` and the `"codex"` filters in `NativeNamePump` and `CodexNameService` are Codex adapter formatting and transport, not the capability decision.

## Assessment and limitations

- **Result:** ANALYSIS-001 is verified. ANALYSIS-002 is mostly fixed but stays failing on one residual check, with a fix of about 3 lines. The light regression pass found ANALYSIS-021, a rare double or unprompted window raise. The status routing is fine. Both clients were considered for every item.
- **Not performed:** build and tests (developer-reported; QA rechecks) and live window checks (task 7.1).
- **Unexpected writes:** none. The identity is identical before and after.
- **Decision needed:** ANALYSIS-021 as a one-line known limitation, or the two-line reorder.
