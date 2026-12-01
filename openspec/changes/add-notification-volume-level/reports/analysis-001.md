> Saved by the orchestrator from the reviewer's returned text (fallback for a refused write).
> Reviewer: AN-1 code-analyzer; client: Claude Code 2.1.333; mode: subagent, non-interactive; model: claude-opus-5-5.
> Refusal message: "Subagents should return findings as text"

# Analysis report: add-notification-volume-level / round 1

## Review target

- Reviewer / role: AN-1 / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.333 / subagent, non-interactive / claude-opus-5-5
- Date: 2026-11-30 (UTC)
- Change root / assignment: `openspec/changes/add-notification-volume-level` / AN-1
- Task and requirement references: tasks 2.1, 3.1, 4.1, 4.2, 4.3, 5.1 ([tasks.md](../tasks.md)); [design.md](../design.md) decisions 1, 4, 5, 6; requirements "Notification volume setting", "Level capped by master volume", "Notification volume diagnostics" and "Provider parity for notification volume" in [specs/notification-volume/spec.md](../specs/notification-volume/spec.md); [evidence/probe-001.md](../evidence/probe-001.md)
- Scope and relevant neighboring paths: the 16 files in the manifest below; neighbors read: `src/BellTower/Tray/WindowsMicrophoneActivitySource.cs`, `src/BellTower/Tray/AudioQueue.cs`, `src/BellTower/IO/LocalLog.cs`, `docs/development.md`
- Baseline commit: 0b207ae
- Implementation identity (before), `./scripts/review-identity.ps1 -Baseline 0b207ae -Paths src tests README.md docs/compatibility.md openspec/changes/add-notification-volume-level/evidence`:
  - HEAD 0b207aea8c742fa93a4b5217da9cc51540e82ac2, tracked diff SHA-256 246fcf218c8864ee380c75288046decad7f9a89f694a917e5d28fb9eca6345ff
  - Untracked: probe-001.md 5afac5dd…; VolumeCommand.cs 146a9bad…; NotificationVolume.cs d79ad5aa…; WindowsVolume.cs 9ce19823…; NotificationVolumeTests.cs 94c12337…
  - `Summary: head=0b207ae baseline=0b207ae files=16 diff=246fcf218c88 untracked=5/1a75f37c5080`
- Before/after identity: the after run printed the same summary line, so the target did not change. Nothing was written.
- Prior reports / rechecked findings: none

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Duplication | Compared the `WindowsVolume` interop with `WindowsMicrophoneActivitySource` | Same `IMMDeviceEnumerator`/`IMMDevice` declarations, CLSID, `ClsctxAll` and `Release` helper in both files | ANALYSIS-001 |
| Duplication / simplification | Read the sink and doctor callers | Same exception filter in two places, plus a record struct, a tuple and a wrapper that convert between them | ANALYSIS-003 |
| Complexity / performance | Counted COM activations on each playback | Two enumerator creations, two default-endpoint lookups and two activations per alert | ANALYSIS-002 (hypothesis, not measured) |
| COM lifetime on the STA audio thread | Checked release order, null and failure paths, threading, and vtable order and GUIDs against the Core Audio headers | Every RCW is released once in reverse order in `finally`; failed `out` values are null-safe; `MMDeviceEnumerator` is a "Both"-model in-proc server, so the STA worker without a message pump is fine; `IAudioEndpointVolume` (slots 1-13), `IAudioSessionManager` and `ISimpleAudioVolume` order and IIDs match | No finding |
| Error containment | Followed the exceptions that `Marshal.ThrowExceptionForHR` can map against the sink filter and the `AudioQueue.Play` filter | Some HRESULTs map to exception types neither filter catches | Part of ANALYSIS-003 (hypothesis) |
| Architecture | Judged against `docs/development.md` | Policy is in `Core/NotificationVolume`; interop and playback are in `Tray`; Diagnostics reads Tray interop, as the microphone probe already does; one tray path through `AudioQueue` and the sink for both providers, with no provider branch; the capability matrix uses `Same(...)` | No drift; parity is structurally shared (Claude Code and Codex) |
| Behavior consistency (Off) | Traced Off after a level was set | The sink never touches the session when Off, so the last ratio it applied stays in Windows' per-app volume, which persists | ANALYSIS-004 (needs QA and orchestrator triage) |
| Tests | Mapped each test row to a behavior | Doctor and CLI rows check `SessionLevel`/`Normalize` policy again; the doctor test probes the real microphone | ANALYSIS-005 |
| Format | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <13 changed .cs files>` | exit 0 | Passed |
| Build / tests | not run | QA-1 owns functional checks | Not performed |

## Findings

### ANALYSIS-001: Core Audio enumerator and device interop is copied from the microphone probe instead of reused

- Severity: suggestion
- Related task / requirement: 3.1 ("reusing the existing interop declarations where they fit"); design.md Context
- Locations: `src/BellTower/Tray/WindowsVolume.cs:10-13, 67-91` (at 0b207ae + working tree); `src/BellTower/Tray/WindowsMicrophoneActivitySource.cs:280-330`
- Observation: `WindowsVolume` declares its own `IMMDeviceEnumerator` (A95664D2…), `IMMDevice` (D666063F…), `ClsidMmDeviceEnumerator`, `ClsctxAll` and an identical `Release` helper. All five already exist as private members of `WindowsMicrophoneActivitySource`. That is about 30 lines of the same declarations in two places, and both copies must keep the same vtable order. design.md also says the existing interop includes `ISimpleAudioVolume` declarations, but it does not: `IAudioSessionManager2.GetSimpleAudioVolume` there returns `IntPtr`.
- Proposed improvement and benefit: move the shared pieces (`IMMDeviceEnumerator`, `IMMDevice`, the CLSID, `ClsctxAll`, `Release` and a `DefaultRenderEndpoint()`/`CreateEnumerator()` helper) into one `internal static class CoreAudio` in `Tray`, and use it from both files. Keep `IAudioEndpointVolume`, `IAudioSessionManager` and `ISimpleAudioVolume` in `WindowsVolume`. The microphone file's declarations are the fuller ones (all slots), so they become the shared ones. This removes the copy and leaves one place for vtable layout.
- Behavior-preservation risks: it touches the microphone probe. Its `DataFlow` enum parameter and `WindowsVolume`'s `int` parameter must become one type, and a slot-order mistake would break both probes. Nothing breaks if the duplicate stays.
- Evidence type: source observation
- Verification / measurement plan: Release build; the existing microphone diagnostics tests; `bell-tower doctor --data-dir <disposable>` showing both the `microphoneAwareVoice` and `notificationVolume` sections read from real endpoints.
- Relationship: none

### ANALYSIS-002: Each playback activates the default endpoint twice; one lookup could read and set together

- Severity: suggestion
- Related task / requirement: 3.1; "Level capped by master volume" ("evaluated against the device and master volume current at the start of each playback")
- Locations: `src/BellTower/Tray/WindowsVolume.cs:17-65`; `src/BellTower/Tray/WindowsAudioSink.cs:100-118`
- Observation: `ApplyNotificationVolume` calls `ReadEndpoint()` and then `SetSessionVolume()`. Each call creates its own `MMDeviceEnumerator`, calls `GetDefaultAudioEndpoint` and activates an interface, so every alert does two enumerators, two endpoint lookups and two activations. The two `try/finally` bodies are near copies. If the default device changes between the two calls, the master is read from one device and the session is set on another (rare, one alert).
- Proposed improvement and benefit: add one `WindowsVolume.Apply(Func<float, bool, float?> level)` (or `Apply(int target)` that calls `NotificationVolume.SessionLevel`). It looks up the device once, activates `IAudioEndpointVolume` and `IAudioSessionManager` from that one `IMMDevice`, and sets the session only when the policy returns a value. `ReadEndpoint()` stays for doctor. That is about 15 fewer lines, one device per playback, and half the activations. Do not cache endpoint objects across playbacks: the "Output device switched" scenario needs a fresh lookup, and caching would need endpoint notifications, which are a non-goal.
- Behavior-preservation risks: none beyond reordering. Off must still return before any COM call.
- Evidence type: performance hypothesis (cost per activation not measured; alerts arrive seconds to minutes apart, so the expected gain is small), plus a source observation for the duplicated bodies
- Verification / measurement plan: if timing is wanted, one disposable console run that times 100 `ReadEndpoint` + `SetSessionVolume` pairs against 100 merged calls with `Stopwatch`. It must not play audio, and it sets only its own process's session. Otherwise a Release build and the maintainer's Test sound check from task 3.1.
- Relationship: pairs with ANALYSIS-003 (same helper surface)

### ANALYSIS-003: The failure contract is duplicated in the sink and doctor, and is narrower than the exceptions the interop can throw

- Severity: suggestion
- Related task / requirement: 3.1, 4.3; "Volume cannot be read or applied" ("the alert still plays")
- Locations: `src/BellTower/Tray/WindowsAudioSink.cs:115`; `src/BellTower/Diagnostics/DiagnosticsReporter.cs:6, 91, 102, 108-112`; `src/BellTower/Tray/WindowsVolume.cs:5`; `src/BellTower/Tray/AudioQueue.cs:92`
- Observation:
  - The filter `COMException or InvalidCastException or InvalidOperationException or NotSupportedException` appears twice, once per caller.
  - `EndpointVolume` is an internal record struct, but the public `DiagnosticsReporter` constructor cannot expose it. So doctor takes a `Func<(float Master, bool Muted)>` and has a private `ReadEndpoint()` wrapper that converts the struct to a tuple. Two shapes and an adapter carry one reading.
  - `Marshal.ThrowExceptionForHR` maps some HRESULTs to other types, such as `E_INVALIDARG` to `ArgumentException` and `E_ACCESSDENIED` to `UnauthorizedAccessException`. Neither the sink filter nor the `AudioQueue.Play` filter at line 92 catches those. Such an exception would end the STA worker thread and the tray process, not just skip the volume step. The microphone probe already uses the broad rule `exception is not (OutOfMemoryException or StackOverflowException)`.
- Proposed improvement and benefit: give `WindowsVolume` the failure contract once. For example, `TryReadEndpoint(out reading, out reason)` and a `TryApply(...)` that return a short sanitized reason (type name and HRESULT), using the broad filter the microphone probe uses. The sink logs the reason and doctor prints it. Either make `EndpointVolume` public and inject `Func<EndpointVolume>`, or return the tuple directly, and delete the wrapper and the second shape. This removes one copy of the rule and about 8 lines, and makes "never blocks the alert" hold for every failure the interop can raise.
- Behavior-preservation risks: the log code `notification-volume-not-applied` and the doctor wording should stay the same. The broader catch must not swallow failures from the tone or SAPI code, so keep it inside `WindowsVolume`.
- Evidence type: source observation; the escaping-exception path is a hypothesis (no HRESULT that maps this way was seen on the maintainer's device)
- Verification / measurement plan: Release build; the existing doctor test with the injected reading. No new test is requested.
- Relationship: pairs with ANALYSIS-002

### ANALYSIS-004: Switching to Off keeps the last applied per-app volume, so Off alerts stay attenuated

- Severity: warning (behavior consistency; correctness is QA-1's to confirm)
- Related task / requirement: 3.1, 5.1; "Notification volume setting" (Off "SHALL leave alert loudness exactly as before this feature"); design.md decision 4 ("Off is exactly today's behavior") and Non-Goals ("Restoring the previous session volume")
- Locations: `src/BellTower/Tray/WindowsAudioSink.cs:100-106`; `README.md:51` ("Off, the default, leaves volume alone"); `src/BellTower/Diagnostics/DiagnosticsReporter.cs` Off branch ("Bell Tower leaves its volume unchanged")
- Observation: with a level set, the sink writes the tray process's default session volume, for example 0.5 at 50% with master 100%. Windows persists that per-app session volume for the executable path (the proposal relies on this persistence). When the user then picks Off, the sink returns before any COM call, so alerts keep playing at the last ratio Bell Tower wrote: half of master in this example. This lasts until the user moves Bell Tower's Volume Mixer slider or the tray runs from a new versioned path. README and doctor present Off as hands-off, but loudness under Off now depends on the last level used, not on the pre-feature behavior.
- Proposed improvement and benefit: preferred under the project's no-overengineering rule, add one line to the README and the doctor Off text: "Switching to Off keeps the per-app volume Bell Tower last set; reset Bell Tower in Volume Mixer to restore it." An optional small code alternative is for the tray to set its session to 1.0 once when it sees a change from a level to Off (menu click or config reload), with a one-line limitation for a change made while the tray is not running. The orchestrator chooses. A per-playback reset under Off would override a mixer value the user set, so it is not recommended.
- Behavior-preservation risks: the docs-only option has none. The code option writes the session once per transition and must not run when the configuration was Off from the start.
- Evidence type: source observation, plus Windows per-app volume persistence as the proposal describes it; not exercised on a device (that would play audio)
- Verification / measurement plan: a maintainer manual step: set 50% at master 100%, play Test sound, switch to Off, play Test sound again and compare with the Volume Mixer slider for Bell Tower.
- Relationship: may overlap a QA-1 finding; the orchestrator should keep one canonical ID

### ANALYSIS-005: Test rows repeat the policy through other layers, and the doctor test runs the real microphone probe

- Severity: suggestion
- Related task / requirement: 2.1, 4.2, 4.3 (one test per behavior; use fakes)
- Locations: `tests/BellTower.Tests/Diagnostics/MicrophoneDiagnosticsTests.cs:43-56`; `tests/BellTower.Tests/Cli/IdentityControlCliTests.cs:58-70`; `tests/BellTower.Tests/Core/NotificationVolumeTests.cs`
- Observation:
  - The second doctor row (master 0.35 gives 100%) checks the below-target branch of `SessionLevel` again. `NotificationVolumeTests` already covers that branch. The `muted` parameter is always `false`.
  - The CLI reject theory uses `55`, `loud` and `0`. `55` and `0` check the `Normalize` rule again, which the Core theory covers (`55`, `0`). Only one non-number and one out-of-preset value prove that the CLI rejects without changing anything.
  - The doctor test passes `null` as the microphone source, so `DiagnosticsReporter` builds a real `WindowsMicrophoneActivitySource` and probes the test machine's capture endpoints. The microphone test in the same file injects `Probe`.
- Proposed improvement and benefit:
  - Turn the doctor theory into a `[Fact]` with one row and pass the existing `Probe` fake.
  - Cut the CLI reject theory to `loud` and `55`.
  - Optionally fold set, print and reject into the single CLI theory that task 4.2 describes.

  That removes 3 rows and 1 unused parameter, and keeps the OS probe out of a unit test.
- Behavior-preservation risks: none to coverage. Each behavior stays tested once.
- Evidence type: source observation
- Verification / measurement plan: `dotnet test -c Release --no-build --no-restore --filter "FullyQualifiedName~NotificationVolume|FullyQualifiedName~MicrophoneDiagnostics|FullyQualifiedName~VolumeCommand"`
- Relationship: none

## Re-verification

None (first round).

## Assessment and limitations

- Scope covered: all 16 files in the target, plus the neighboring microphone interop, `AudioQueue` error handling, `LocalLog` sanitizing and the layer rules. The architecture fits the documented layers: shared policy is in `Core`, interop and playback are in `Tray`, and Diagnostics stays read-only. Claude Code and Codex share one playback path and one configuration value with no provider branch, so parity holds by construction. This was reviewed in source only; no live mixed-provider run was made.
- COM lifetime is correct as written: every RCW is released once, nothing is held across playbacks, and the STA worker is compatible with the "Both"-model enumerator. No finding.
- Not raised as findings, because they are trivial or harmless:
  - `SessionLevel` clamps `master` above 1, a value the API never returns.
  - The sink calls `Normalize` before `SessionLevel`, which normalizes again.
  - The menu inserts **Notification volume** between Voice and its microphone sub-option.
- Performance: not measured. ANALYSIS-002 is a hypothesis with a bounded measurement plan.
- Checks: `dotnet format --verify-no-changes` on the 13 changed .cs files passed. Build and tests were not run (QA-1 owns them). No audio was played and no volume was changed.
- Decisions needed: ANALYSIS-004 needs a choice between the docs-only limitation and the one-time reset on a change to Off. ANALYSIS-001 to ANALYSIS-003 are optional simplifications that can be merged into one small refactor of `WindowsVolume`.
- Unexpected writes: none. The client refused the report write, so this text is returned inline.

```
status: done
role / client / model: code-analyzer / Claude Code 2.1.333 / claude-opus-5-5
task / finding IDs: AN-1 / ANALYSIS-001, ANALYSIS-002, ANALYSIS-003, ANALYSIS-004 (warning), ANALYSIS-005
changed or report paths: none written; intended path D:\Code\ZeusApps.BellTower\openspec\changes\add-notification-volume-level\reports\analysis-001.md (report text is above)
checks: dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <13 changed .cs files> -> passed; dotnet build/test -> not run (QA-1 owns functional checks)
target identity: before Summary: head=0b207ae baseline=0b207ae files=16 diff=246fcf218c88 untracked=5/1a75f37c5080; after: identical
limitations / decisions needed: the client refused the report write ("Subagents should return findings as text"), so the full report is inline above for the orchestrator to save; ANALYSIS-004 needs a choice between a docs-only limitation and a one-time session reset when the setting changes to Off, cross-check with QA-1; performance points are unmeasured hypotheses; no audio played and no volume changed
next: orchestrator saves the report, triages ANALYSIS-001..005 into the findings ledger, and routes any accepted fixes to the developer
```
