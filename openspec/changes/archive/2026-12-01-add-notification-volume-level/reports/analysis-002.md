> Saved by the orchestrator from the reviewer's returned text (fallback for a refused write).
> Reviewer: AN-2 code-analyzer; client: Claude Code 2.1.333; mode: subagent, non-interactive; model: claude-opus-5-5.
> Refusal message: "Subagents should return findings as text, not write report files"

# Analysis report: add-notification-volume-level / round 2 (recheck)

## Review target

- Reviewer / role: AN-2 / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.333 / subagent, non-interactive / claude-opus-5-5
- Date: 2026-11-30 (UTC)
- Change root / assignment: `openspec/changes/add-notification-volume-level` / AN-2 (recheck of ANALYSIS-003 plus a light regression check of the DEV-2 fix round)
- Task and requirement references: tasks 3.1, 4.3 and 5.1 ([tasks.md](../tasks.md)); requirements "Volume cannot be read or applied" and "Notification volume setting" (Off) in [specs/notification-volume/spec.md](../specs/notification-volume/spec.md); ledger entries ANALYSIS-003 and QA-001 in [findings.md](findings.md)
- Scope and relevant neighboring paths:
  - In scope: `src/BellTower/Tray/WindowsVolume.cs`, `src/BellTower/Tray/WindowsAudioSink.cs`, `src/BellTower/Diagnostics/DiagnosticsReporter.cs`, `src/BellTower/Diagnostics/CapabilityMatrix.cs`
  - Neighbors read: `src/BellTower/Tray/AudioQueue.cs` (worker thread and catch filters), `src/BellTower/Tray/TrayApplication.cs` (sink construction and the Test sound path), `src/BellTower/IO/LocalLog.cs` (`Write(code, reason)`), and the "Notification volume" row in `docs/compatibility.md`
- Baseline commit: 0b207ae
- Implementation identity before the analysis, from `./scripts/review-identity.ps1 -Baseline 0b207ae -Paths src tests README.md docs/compatibility.md openspec/changes/add-notification-volume-level/evidence`:
  - HEAD 0b207aea8c742fa93a4b5217da9cc51540e82ac2
  - Tracked diff SHA-256 6cf14e4f2ab0dc8bf3a946da8be8014b160616cb1fae618ad4765b1461f4af1b
  - Untracked files: probe-001.md 5afac5dd…; VolumeCommand.cs 146a9bad…; NotificationVolume.cs d79ad5aa…; WindowsVolume.cs e7b3e8bf…; NotificationVolumeTests.cs 94c12337…
  - `Summary: head=0b207ae baseline=0b207ae files=16 diff=6cf14e4f2ab0 untracked=5/91691529e1ec`
- Before/after identity: the run after the analysis printed the same summary line, so the target did not change.
- Prior reports / rechecked findings: [analysis-001.md](analysis-001.md), ANALYSIS-003.
  - ANALYSIS-001, 002 and 005 are deferred and not raised again.
  - ANALYSIS-004 is a duplicate of QA-001, which QA-2 rechecks. Its code is covered here only as a regression check.

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Exception containment | Read the non-private members of `WindowsVolume` and found its callers with `Select-String` for `WindowsVolume.` | Only `TryReadEndpoint` and `TrySetSessionVolume` are non-private. Both wrap the COM code in `catch (Exception e) when (e is not (OutOfMemoryException or StackOverflowException))`, the rule the microphone probe uses. `ReadEndpoint` and `SetSessionVolume` are now private, so no caller can reach the code that throws. The exception types named in round 1 (`ArgumentException`, `UnauthorizedAccessException` and the other `ThrowExceptionForHR` mappings) are now caught. | Containment verified |
| Sanitized reason | Read `WindowsVolume.Describe` | The reason is `<exception type name> 0x<HRESULT>`, with no message text, path or device identifier | Sanitized |
| One reason for sink and doctor | Traced the sink's log calls and doctor's `ReadEndpoint` | The sink logs the reason from the Try methods under the unchanged code `notification-volume-not-applied`. When `TryReadEndpoint` fails, doctor throws `InvalidOperationException(reason)`, catches it with its own broad filter, and prints the reason inside the unchanged wording "not applied: the default output device's volume could not be read (…)" | Both use the same reason; the wording and log code are unchanged |
| No wider catch around tone or SAPI | `git diff 0b207ae -- src/BellTower/Tray/WindowsAudioSink.cs`; read `AudioQueue.Play` | The sink's SAPI catch is still `COMException or RuntimeBinderException` (lines unchanged). There is no new `try` around `SoundPlayer`, and `ApplyNotificationVolume` has no `try` of its own. `AudioQueue.cs` is not in the manifest, so its `InvalidOperationException or COMException or Win32Exception` filter is unchanged. Doctor's broad catch covers only the endpoint read and the pure `SessionLevel` call. | Not widened |
| Regression: `levelApplied` Off restore | Read `ApplyNotificationVolume`. Checked threading in `AudioQueue` (one worker thread) and `TrayApplication.cs:82` (one sink instance; Test sound goes through the same queue) | See the list below this table | No regression. Matches the QA-001 action and the documented limitation for a switch made while the tray is not running or across a restart |
| Regression: capability matrix | Diff of `CapabilityMatrix.cs`; `docs/compatibility.md:88` | `Same("Notification volume", Unverified, …)` covers both providers. The doc row says unverified for both Claude Code and Codex, with the same reasons. `Unverified` is the matrix's "not proven either way" status | Consistent and honest. Parity is by construction: Claude Code and Codex share one path |
| Simplification (recheck only) | Read the doctor's endpoint-read code | Doctor turns the Try result into an exception and catches it again with a second copy of the broad filter. It also keeps the adapter from the struct to the tuple | This is the duplication part of ANALYSIS-003, which the ledger deferred. Recorded under Re-verification, not raised again |
| Format | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include` on the 4 files in scope | exit 0 | Passed |
| Build / tests | Not run | QA-2 owns functional checks and is running at the same time; a parallel build could compete for the same outputs | Not performed |

How the `levelApplied` flag behaves:
- With Off from the start, the sink makes no COM call.
- After a level was set successfully, the first Off alert sets the session volume to 1.0 once. The flag is cleared before that call, so a failed restore is logged once and not retried.
- A failed level set leaves the flag as it was, so Off restores only after a level was actually applied.
- A muted device (`SessionLevel` returns null) keeps the earlier flag value.
- Only the one audio worker thread touches the flag, so it needs no locking.
- If an alert is cancelled before the sink runs, the restore moves to the next alert.

## Findings

**No findings.** I used no ID from ANALYSIS-021..ANALYSIS-030.

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-003, blocking part (exceptions escaping the volume step) | head 0b207ae, diff 6cf14e4f2ab0, untracked 91691529e1ec | Read `src/BellTower/Tray/WindowsVolume.cs:17-50` (Try methods with the `not (OutOfMemoryException or StackOverflowException)` filter, private throwing methods, sanitized `Describe`), `src/BellTower/Tray/WindowsAudioSink.cs:103-136` (only Try calls, unchanged log code) and `src/BellTower/Diagnostics/DiagnosticsReporter.cs:80-114` (same reason in unchanged wording). The diff shows no wider catch around tone or SAPI | verified |
| ANALYSIS-003, deferred part (duplication) | same | Doctor still has its own broad filter, the Try-then-throw-then-catch round trip, and the adapter from `EndpointVolume` to a tuple (`DiagnosticsReporter.cs:91-112`). It is harmless and is the part the ledger deferred | not rechecked as a fix (deferred in triage) |

## Assessment and limitations

- Scope covered: the four files in scope and the neighbors listed above, for Claude Code and Codex alike. Both providers share one tray audio path and one configuration value, with no provider branch. This was a source review only; no live or mixed-provider run was made.
- The blocking part of ANALYSIS-003 is fixed:
  - Every interop failure the volume step can raise, other than out-of-memory and stack-overflow exceptions, is caught inside `WindowsVolume`.
  - It returns one sanitized reason, which both the sink log and doctor use.
  - The log code and doctor wording are unchanged, and tone and SAPI handling are not affected.
- The `levelApplied` Off restore adds no regression and stays within the no-overengineering rule: one in-process flag, one write per change to Off, and a documented limitation for a switch made while the tray is not running. Whether the Off acceptance is met is for QA-2's recheck of QA-001.
- Not performed: build, tests and audible checks. No audio was played and no volume was changed.
- Unexpected writes: none. The client refused the report write.
- Decisions needed: none. Closing ANALYSIS-003 is the orchestrator's call.

```
status: done
role / client / model: code-analyzer / Claude Code 2.1.333 / claude-opus-5-5
task / finding IDs: AN-2 / recheck ANALYSIS-003 (blocking part verified; duplication part stays deferred); no new findings (ANALYSIS-021..030 unused)
changed or report paths: none written; intended path D:\Code\ZeusApps.BellTower\openspec\changes\add-notification-volume-level\reports\analysis-002.md (report text is above)
checks: dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <4 files in scope> -> passed; dotnet build/test -> not run (QA-2 owns functional checks and is running at the same time)
target identity: before Summary: head=0b207ae baseline=0b207ae files=16 diff=6cf14e4f2ab0 untracked=5/91691529e1ec; after: identical
limitations / decisions needed: the client refused the report write ("Subagents should return findings as text, not write report files"), so the full report is above for the orchestrator to save; source review only, no audio played and no volume changed
next: orchestrator saves the report as analysis-002.md, updates ANALYSIS-003 in the ledger, and combines it with QA-2's recheck of QA-001 and QA-002
```
