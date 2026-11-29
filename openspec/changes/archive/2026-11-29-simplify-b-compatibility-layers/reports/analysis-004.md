<!-- Saved by the orchestrator from the reviewer's returned text. Reviewer: code-analyzer subagent (ANALYSIS-004); client Claude Code 2.1.332; mode subagent, auto mode; model claude-opus-5-5. Refusal message: "Subagents should return findings as text, not write report files". -->

```
status: done
role / client / model: code-analyzer / Claude Code 2.1.332, subagent, auto mode / claude-opus-5-5
task / finding IDs: recheck ANALYSIS-200 (verified, static); no new findings (IDs ANALYSIS-300 to 399 not used)
changed or report paths: none written. The write of D:\Code\ZeusApps.BellTower\openspec\changes\simplify-b-compatibility-layers\reports\analysis-004.md was refused, so the report text is inline below.
checks: grep -rn "QueueCapture\|Queued(" tests --include=*.cs -> passed (no matches); unused using and helper check in BoundedStateTests.cs -> passed (all used); rebuilt pre-DEV-003 diff hash -> passed (matches ANALYSIS-003 0d29a8b8fe06); review-identity before and after -> passed (identical); build, test and format verify -> not run (QA-004 runs them concurrently; static analysis only)
target identity: before head=758464d baseline=758464d files=140 diff=6318ffe7ea48 untracked=8/18f5b16fe431; after head=758464d baseline=758464d files=140 diff=6318ffe7ea48 untracked=8/18f5b16fe431
limitations / decisions needed:
- Report write: the client refused it with "Subagents should return findings as text, not write report files". I did not retry, and the full report is below.
- No live client was used. No decisions are needed.
next: save the report as reports/analysis-004.md. Combine it with the QA-004 outcome to close ANALYSIS-200.
```

---

# Analysis report: simplify-b-compatibility-layers / ANALYSIS-004

## Review target

- Reviewer / role: code-analyzer subagent (assignment ANALYSIS-004, light recheck) / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.332 (from `claude --version`) / subagent, auto mode / claude-opus-5-5
- Date: 2026-11-29 (UTC)
- Change root / assignment: `openspec/changes/simplify-b-compatibility-layers` / ANALYSIS-004
- Task and requirement references: task 5.1 ([tasks](../tasks.md)), fix handoff [implementation-003](../evidence/implementation-003.md), [test-size](../evidence/test-size.md), finding ANALYSIS-200 in [analysis-003](analysis-003.md)
- Scope and relevant neighboring paths: `tests/BellTower.Tests/IO/BoundedStateTests.cs`, plus the whole identity scope (`src tests tools docs openspec/changes/simplify-b-compatibility-layers/evidence`) to confirm that nothing else changed
- Baseline commit: `758464d`
- Implementation identity: `./scripts/review-identity.ps1 -Baseline 758464d -Paths src tests tools docs openspec/changes/simplify-b-compatibility-layers/evidence` before the analysis gave HEAD `758464d`, 140 manifest entries, and tracked diff SHA-256 `6318ffe7ea4828bfcdf4efd9fd40dba2daacb77c80c45397be2d9a8f88460c69`. It listed 8 untracked files:
  - `evidence/implementation-001.md` `951911c8…` (unchanged since ANALYSIS-003)
  - `evidence/implementation-002.md` `7636d682…` (unchanged)
  - `evidence/implementation-003.md` `aaa09e5e…` (new, the DEV-003 handoff)
  - `evidence/test-size.md` `d8e0023c…` (changed from `35331591…`, an expected DEV-003 update)
  - `src/BellTower/IO/LeftoverFiles.cs` `fcb85932…` (unchanged)
  - `tests/BellTower.Tests/Testing/AttachmentOwnership.cs` `c9a634eb…` (unchanged)
  - `tests/BellTower.Tests/Testing/HookCapture.cs` `1d0e4e37…` (unchanged)
  - `tests/BellTower.Tests/Testing/SelectionObserverExtensions.cs` `d4f4ee59…` (unchanged)

  Summary: `head=758464d baseline=758464d files=140 diff=6318ffe7ea48 untracked=8/18f5b16fe431`. It matches the assignment.
- Before/after identity: after the analysis, the same command printed `head=758464d baseline=758464d files=140 diff=6318ffe7ea48 untracked=8/18f5b16fe431`. The two are identical, so nothing changed unexpectedly.
- Prior reports / rechecked findings: [analysis-003](analysis-003.md), rechecking ANALYSIS-200. The ANALYSIS-003 target was `files=139 diff=0d29a8b8fe06 untracked=7/56bc22044475`.

Source locations below refer to the reviewed identity: baseline `758464d` plus the dirty tree with diff `6318ffe7ea48`.

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| ANALYSIS-200 verification plan | `grep -rn "QueueCapture\|Queued(" tests --include=*.cs` | No matches (exit 1). | Plan holds |
| Unused usings in `BoundedStateTests.cs` | Read the using block (`:1-6`) and grepped for each namespace's types | `System.Text.Json`: `JsonDocument` and `JsonSerializer` in `Feed.Queue` (`:242`). `BellTower.Protocol`: `CaptureFactory` (`:243`) and `CaptureSpool` (`:245`). `BellTower.Core`: `Observation`, `AppState`, `SessionState`, `CausalSessionReducer` (for example `:16`, `:30`). `BellTower.IO`: `Json` (`:65`) and `StateSnapshotStore` (`:74`). `BellTower.Tests.Testing`: `TestWorkspace` (for example `:81`). `Xunit`: the theories and asserts. | None unused |
| Unused helpers in `BoundedStateTests.cs` | Listed every private member and counted its uses | `Providers` (`:14`), `Observe` (`:16`), `EndedSession` (`:30`), `LiveSession` (`:43`), `Plain` (`:52`), `Displayed` (`:63`), `Persist` (`:74`) and `Feed` (`:229`, used at `:256`, with `Feed.Queue` called at `:259` onward) each have at least one caller besides the declaration. | None unused |
| Nothing else changed since ANALYSIS-003 | I rebuilt the pre-DEV-003 version of `BoundedStateTests.cs` in the scratchpad. To the current file I added back, at lines 76-92, the baseline `QueueCapture`/`Queued` block with `CaptureProtocol.InboxName` renamed to `SpoolName`, the rename this change made in `src/BellTower.Protocol/CaptureProtocol.cs`. I put that file's diff section into the current full scoped diff, which uses the script's pinned `git diff` options, and hashed the result. As a control, the same method reproduced the current file's section byte for byte. | The spliced diff hashes to `0d29a8b8fe06…`, which is exactly the ANALYSIS-003 tracked diff. So the only tracked change since ANALYSIS-003 is the deletion of those 17 lines. The manifest count went up by one, the new `implementation-003.md`, and the number of tracked entries is unchanged. Of the untracked files, only `test-size.md` changed. Its IO "After" value of 2197 matches a fresh line count of the current `tests/BellTower.Tests/IO` (2197), and the baseline count is 3109. | Confirmed. The only changes are the deletion, the handoff and the size update. |
| Line-number consistency | Compared the current positions with those cited in ANALYSIS-003 | `Feed` moved from `:246` to `:229`, and `AResumeDrained…` from `:270` to `:253`. Both moved by 17 lines. | Consistent |
| Build, test, format | Not run | QA-004 runs them concurrently on the same outputs. | Not performed. Static analysis only. |

## Findings

**No findings.** This is a recheck, so no new suggestions are raised.

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-200 | `758464d` + diff `6318ffe7ea48` | The plan grep is empty. The pre-fix diff was rebuilt and hashes to the ANALYSIS-003 identity `0d29a8b8fe06`, so the fix is exactly the removal of `QueueCapture` and `Queued` (17 lines). No using or private helper in `BoundedStateTests.cs` is left unused. The test project build is QA-004's to check. | Verified (static) |

## Assessment and limitations

- Scope covered: the ANALYSIS-200 recheck, a check for unused usings and helpers in `BoundedStateTests.cs`, and confirmation that nothing else in the identity scope changed. The diff reconstruction gave byte-level evidence for the last point.
- Claude Code and Codex parity: not affected. The removed helpers had no callers, and the remaining theories still run both providers. This was checked by inspection, without running a live client.
- Checks not run: build, tests and format verification, which QA-004 runs concurrently. No measurements were needed.
- Unexpected writes: none. The identity was the same before and after. The only files written were reconstruction files in the session scratchpad, outside the repository. The client refused the write of `reports/analysis-004.md` ("Subagents should return findings as text, not write report files"), so the orchestrator saves this report from the inline text.
- Decisions needed: none. The orchestrator owns triage and ledger status.
