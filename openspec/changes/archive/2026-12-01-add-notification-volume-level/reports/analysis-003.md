> Saved by the orchestrator (Claude Code). Reviewer: code-analyzer AN-3, Claude Code 2.1.333, subagent auto mode, claude-opus-5-5. The client refused the reviewer's own write with the message "Subagents should return findings as text"; the returned text follows verbatim.

# Analysis report: add-notification-volume-level / AN-3 (USER-001 fix + regression)

## Review target

- Reviewer / role: code-analyzer subagent (AN-3) / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.333 / subagent, auto mode / claude-opus-5-5
- Date: 2026-12-01T08:56Z
- Change root / assignment: `openspec/changes/add-notification-volume-level` / AN-3
- Task and requirement references: USER-001 ([findings.md](findings.md#user-001-simple-ratio-plays-alerts-louder-than-the-target)); tasks 1.1, 2.1, 4.3, 5.1 ([tasks.md](../tasks.md)); [design.md](../design.md) decision 2 and its Outcome paragraph; requirements "Level capped by master volume" and "Notification volume diagnostics" ([spec](../specs/notification-volume/spec.md)); evidence [probe-002](../evidence/probe-002.md), [manual-001](../evidence/manual-001.md)
- Scope and relevant neighboring paths: `src/BellTower/Core/NotificationVolume.cs`, `src/BellTower/Diagnostics/DiagnosticsReporter.cs`, `src/BellTower/Diagnostics/CapabilityMatrix.cs`, `README.md`, `docs/compatibility.md`, `tests/BellTower.Tests/Core/NotificationVolumeTests.cs`, `tests/BellTower.Tests/Diagnostics/MicrophoneDiagnosticsTests.cs`; neighbors `src/BellTower/Tray/WindowsVolume.cs`, `src/BellTower/Tray/WindowsAudioSink.cs` (`ApplyNotificationVolume`)
- Baseline commit: 0b207ae
- Implementation identity: `pwsh -NoProfile -File scripts/review-identity.ps1 -Baseline 0b207ae -Paths src tests README.md docs` -> HEAD 0b207aea8c74; 15 files (4 untracked: `Cli/VolumeCommand.cs`, `Core/NotificationVolume.cs`, `Tray/WindowsVolume.cs`, `Core/NotificationVolumeTests.cs`; 11 modified); tracked diff SHA-256 ae35efe1eb1ccfedfe4963a3dd552b301c259c2d61bde71d147038dcb6f49842; `Summary: head=0b207ae baseline=0b207ae files=15 diff=ae35efe1eb1c untracked=4/1ba0cb38376d`
- Before/after identity: after the analysis the same command printed `Summary: head=0b207ae baseline=0b207ae files=15 diff=ae35efe1eb1c untracked=4/1ba0cb38376d`. It is identical, so nothing changed.
- Prior reports / rechecked findings: [analysis-001](analysis-001.md), [analysis-002](analysis-002.md). Deferred ANALYSIS-001, ANALYSIS-002, the duplication part of ANALYSIS-003 and ANALYSIS-005 were checked only for whether the fix changed them.

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Formula correctness against the measurement | Throwaway PowerShell calculation in the scratchpad, not committed. For every preset 10..90 and every probe-002 master from 15 to 100 above it: error = dB(master) + 20·log10(session) − dB(target) | Exponent 1.75: worst error −0.25 dB (target 10%, master 85..100%); at target 50% the error is −0.03..0.00 dB. Simple ratio: worst error +14.75 dB (target 10%, master 100%) | The USER-001 fix matches the measured curve within 0.25 dB for every preset. The old ratio was up to about 15 dB too loud. This is a calculation on the recorded data, not a listening test. |
| Simplicity trade-off: fixed exponent vs endpoint dB reading | Source and API reasoning | `GetMasterVolumeLevel` returns the dB value only at the master's current position. The spec's target is "the device with its slider at the target". Reading the device's dB at the target position would require moving the master slider, which the spec forbids. A dB-based variant would therefore still need a model for the target side. On a device with a different taper it would stay approximate, and on this device it would gain at most 0.25 dB. | The fixed exponent is the right trade-off: one constant, no extra COM call and no dB-range handling. No finding. |
| Simplification / leftovers | Read `NotificationVolume`, `WindowsVolume` and `ApplyNotificationVolume` | The fix adds no dB read; the helper reads only the volume scalar and the mute state. The old ratio left no branch or comment behind. The formula exists in one place, `NotificationVolume.SessionLevel`, and both the sink and `doctor` call it. | Nothing to remove. The `Math.Min(1f, master)` clamp was already noted as trivial in analysis-001 and is not raised here. |
| Duplication | Searched `src`, `tests`, `README.md`, `docs/compatibility.md` and the change's specs and tasks for `SessionLevel`, `curve`, `tapered`, `approximate` and `1.75` | The policy is computed once. The accuracy statement appears in four places with the same meaning: `README.md:51`, the `DiagnosticsReporter.cs:83` scope text, `CapabilityMatrix.cs:69` and `docs/compatibility.md:88`. Each says the level is matched to the measured Windows volume curve and is approximate where a device's curve differs. | The wording is consistent and nothing contradicts. Only the evidence reference is weak (ANALYSIS-031). |
| Text consistency with spec and design | Read the spec requirements "Level capped by master volume" and "Notification volume diagnostics", the design decision 2 Outcome and the tasks 1.1 note | The doc comment and the test name say `min(target, master)`, as the spec does. The compatibility row states `min(1, (target / master)^1.75)`, as do the design Outcome and the tasks 1.1 note. The capability matrix stays Unverified for both providers. | Consistent |
| Tests | Read the tests and recomputed the expected values | 0.5^1.75 = 0.2973; (50/76)^1.75 = 0.4806; (50/75)^1.75 = 0.4918, shown as "49%" | The rows are correct, with one row per branch. Doctor row 2 still repeats the Core below-target branch. That is deferred ANALYSIS-005, which the fix did not change, so it is not raised again. |
| Architecture / parity | Checked the layers against `docs/development.md` and looked for provider branches | Policy stays in `Core`, interop in `Tray`, and `Diagnostics` only reads. There is no provider-specific code. One `Same(...)` matrix row and both compatibility columns are updated. | No drift. Claude Code and Codex share the change by construction. This was a source review only, with no live run. |
| Performance | Inspection | One `Math.Pow` per playback, next to two COM activations | Negligible; no hypothesis worth a finding. ANALYSIS-002 is unchanged. |
| Format | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <5 .cs files touched by the fix>` | exit 0 | passed |

## Findings

### ANALYSIS-031: The code and docs point to the exponent's measurement with a path that cannot be found now and breaks at archive

- Severity: suggestion
- Related task / requirement: 2.1, 5.1; design decision 2 Outcome
- Locations: `src/BellTower/Core/NotificationVolume.cs:6` (`(evidence/probe-002.md)`); `docs/compatibility.md:88` ("see the change's `evidence/probe-002.md`")
- Observation: the sweep in probe-002 is the only justification for the constant `CurveExponent = 1.75`. Both references use a path relative to the change folder and leave out the change name, so neither can be found from `src/` or `docs/`. At archive the file moves to `openspec/changes/archive/<date>-add-notification-volume-level/evidence/probe-002.md`. Other rows of `docs/compatibility.md` link archived evidence by its full repository-relative path.
- Proposed improvement and benefit: name the change in the code comment (for example `add-notification-volume-level evidence/probe-002.md`). At archive time, turn the compatibility reference into a link to the archived path, as the other rows do. A future reader can then find the curve behind the constant when a device sounds wrong. The fix is two one-line text edits.
- Behavior-preservation risks: none; only a comment and documentation change.
- Evidence type: source observation
- Verification / measurement plan: after archive, open the linked path from `docs/compatibility.md`.
- Relationship: none

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| USER-001 (analysis view only; QA-3 owns the recheck) | diff=ae35efe1eb1c untracked=4/1ba0cb38376d | `SessionLevel` returns `min(1, (level/100 / min(1, master))^1.75)`. Against probe-002 the error is at most 0.25 dB for every preset, compared with up to +14.75 dB for the old ratio. The texts are consistent. | The fix is the simplest model that meets the spec on the measured device. The audible recheck remains a maintainer step. |
| ANALYSIS-001, ANALYSIS-002, ANALYSIS-003 (duplication part), ANALYSIS-005 | same | Apart from updating expected test values, the fix touched none of the interop, the failure contract or the test layering. | Unchanged; they stay deferred and are not raised again. |

## Assessment and limitations

- Scope covered: the seven files the fix touched and the playback code that calls the policy. The fixed-exponent model is the right simple choice for this single-user project. It fits the measured curve within 0.25 dB. Reading the endpoint's dB value would improve only the master side, would still need a model for the target, and would add a COM call and dB-range handling for no audible gain. Matching each device exactly would require moving the master slider, which the spec forbids.
- The wording in README, `doctor`, the capability matrix and `docs/compatibility.md` matches the spec, the design Outcome and the tasks 1.1 note. The matrix stays Unverified for both providers, which fits the pending audible and live acceptance.
- Not measured: actual loudness. No audio was played and no system volume was changed. The dB error figures come from a calculation on the recorded probe-002 data. Build and tests were not run, because QA-3 owns functional checks.
- Unexpected writes: none. The report write was refused, and the calculation scripts are in the scratchpad, outside the repository.
- Decisions needed: ANALYSIS-031 is optional and can be done during the archive step.
