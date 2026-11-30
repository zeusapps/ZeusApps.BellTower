> Saved by the orchestrator. Reviewer: AN-4 (code-analyzer), Claude Code 2.1.332, auto mode subagent, model `claude-opus-5-5`. The client refused the reviewer's native write with: "Subagents should return findings as text, not write report files". The report below is the reviewer's returned text, verbatim.

# Analysis report: simplify-d-hook-start-and-doctor / AN-4 (light recheck of DEV-4)

## Review target

- Reviewer / role: AN-4 / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.332 (`claude --version`), auto mode, subagent, model `claude-opus-5-5`
- Date: 2026-11-30T13:39Z to 13:41Z
- Change root / assignment: `openspec/changes/simplify-d-hook-start-and-doctor` (worktree `simplify-d-hook-start-and-doctor`) / AN-4. A light recheck of ANALYSIS-021 and of the DEV-4 test correction for QA-031, with a scope check and a control-byte scan.
- Task and requirement references: tasks 3.2, 4.1, 4.2 and 5.1 ([tasks](../tasks.md)); [findings](findings.md) rows ANALYSIS-021 and QA-031
- Scope and relevant neighboring paths: the files DEV-4 edited:
  - `docs/distribution-validation.md`
  - `tests/BellTower.Tests/Hosts/HookTrayStartTests.cs`
  - [evidence/full-run.md](../evidence/full-run.md)

  Neighbors read for the rechecks: `tests/BellTower.Tests/Testing/StandIns.cs` and `tests/BellTower.Tests.FakeLauncher/Program.cs`.
- Baseline commit: `d358079`
- Implementation identity (before): `./scripts/review-identity.ps1 -Baseline d358079 -Paths src tests tools docs scripts ZeusApps.BellTower.slnx openspec/changes/simplify-d-hook-start-and-doctor/evidence`
  - HEAD `d3580790bb38`. The manifest has 67 entries, the same set as in AN-3, with the same 5 untracked files.
  - Tracked diff SHA-256: `d37c2730881466bcac251d3cc35f97754d8c208394fca463cf01f58f5fab081a`.
  - `Summary: head=d358079 baseline=d358079 files=67 diff=d37c27308814 untracked=5/0d4c71bfb86f`. This matches the assigned target. The previous target was `diff=e5896f9ea82f untracked=5/1945fbc9daeb`.
- Before/after identity: the same command after the analysis printed `Summary: head=d358079 baseline=d358079 files=67 diff=d37c27308814 untracked=5/0d4c71bfb86f`. The two lines match, so nothing changed unexpectedly.
- Prior reports / rechecked findings: [analysis-003](analysis-003.md), [qa-003](qa-003.md) and the [findings](findings.md) ledger. Rechecked: ANALYSIS-021 and QA-031 (the DEV-4 correction).

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| DEV-4 scope | Compared the manifest with AN-3. Listed every file under the identity paths and the change root that changed after the ledger's DEV-4 assignment (14:33 local), excluding `bin` and `obj` | The manifest set is unchanged. Only four files changed after that time: the three assigned files (14:34:10, 14:36:18 and 14:38:38) and `reports/findings.md` (14:33:53, the orchestrator's DEV-4 assignment entry, outside the identity paths) | DEV-4 changed only `docs/distribution-validation.md`, the test file and `evidence/full-run.md` |
| Control bytes | Python scan by numeric byte value (script in the session scratchpad, not typed escapes). It flags any byte 0-31 other than 10 (LF) and 13 (CR), and 127 | All three files: `lines with control bytes 0`. The scan includes TAB (9) and form feed (12) | Clean |
| ANALYSIS-021 | `grep -rn "tools/Shared" docs src tests tools scripts` and `grep -rn "tools\\Shared" ...` | Both exit 1 with no match. `docs/distribution-validation.md:21` now says "(the sampling plan and statistics come from `tools/BellTower.FieldAcceptance/Scenarios/HookTiming.cs`)", and that file exists | Verified |
| QA-031 correction: test rules | Read `HookTrayStartTests.cs:519-537` against "Tests" in project facts | Lines 529-533 poll every 50 ms while `Captures() < 12` or the alive count is not 1, and stop at `DateTime.UtcNow + StandIns.Deadline` (25 s). The fixed `Task.Delay(1500)` is gone. The loop ends on the settled state, so the deadline only bounds a hang. A passing run takes no fixed wall-clock budget. The test starts real processes for tray start, which is OS integration and allowed. It stays one test, and the provider alternation (`index % 2`) remains the mixed-provider case for state both clients share | Follows the rules |
| QA-031 correction: duplication | Searched `tests/BellTower.Tests` for wait helpers (`WaitFor`, `WaitForFakes`, `WaitUntil`, `Eventually`, `PollUntil`) | `Harness.WaitForFakes` (`HookTrayStartTests.cs:126-134`) waits only for a fake count. `StandIns.WaitFor` (`StandIns.cs:52-60`) waits only for a flag file. Neither fits the compound condition (captures and alive count). No predicate-wait helper exists. The new loop repeats the four-line deadline-and-50-ms idiom of those two helpers with the same constant. Under recheck rules this is not raised | No existing helper duplicated |
| QA-031 correction: two live trays | Read the loop against `FakeLauncher/Program.cs:86-100` | The fake takes the tray-instance mutex, then writes its record. A loser exits at once, and the winner stays until the release file. If two fakes stay alive, the loop condition stays true until the deadline, and `Assert.Single(harness.Fakes(), fake => harness.Alive(fake.Pid))` at line 535 then fails. The poll starts only after all 12 hooks have exited, so every tray process start has already happened. A residual window remains: a surviving second fake that has not yet written its record when the condition first holds would be missed. The old fixed 1.5 s delay had the same kind of window, with a different length | Still detects two live trays that persist |
| Formatting | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include tests/BellTower.Tests/Hosts/HookTrayStartTests.cs` | Exit non-zero. Every error is `ENDOFLINE` (one per line). Filtering out `ENDOFLINE` leaves no error or warning | Fails on line endings only. See ANALYSIS-041 |
| Line endings | Python CR and LF counts by byte value | The test file has 0 CR and 558 LF. `StandIns.cs` and `HookTrayStart.cs` in the same worktree are CRLF. The same test file in the main checkout at `d358079` is CRLF (965 CR, 965 LF). `docs/distribution-validation.md` has 0 CR and 23 LF. `evidence/full-run.md` is mixed: lines 41, 43 and 45-49 are LF only, and the rest are CRLF. `.editorconfig` sets `end_of_line = crlf` for `[*]`, and `core.autocrlf` is `true` | DEV-4's writes produced LF. See ANALYSIS-041 |
| Parity | Inspection | The test keeps the `claude`/`codex` alternation in one mixed run. The docs edit is a path clause | No parity effect for Claude Code or Codex |
| Build / test | Not run | QA owns functional checks. DEV-4 records Release build 0 warnings, `HookTrayStartTests` 38/38 three times and the full suite 1835/1835 in [evidence/full-run.md](../evidence/full-run.md) | Not performed by this role |

## Findings

### ANALYSIS-041: DEV-4 wrote its three files with LF line endings, so the format check fails on the test file

- Severity: suggestion
- Related task / requirement: 5.1 (format verification)
- Locations at the reviewed identity:
  - `tests/BellTower.Tests/Hosts/HookTrayStartTests.cs` (entire file)
  - `docs/distribution-validation.md` (entire file)
  - `openspec/changes/simplify-d-hook-start-and-doctor/evidence/full-run.md` lines 41, 43 and 45-49
- Observation:
  - The test file in the working tree is LF only (0 CR, 558 LF). `.editorconfig` requires CRLF, and every other changed `.cs` file in the worktree is CRLF.
  - `dotnet format --verify-no-changes --include` on the test file now fails with `ENDOFLINE` on every line. QA-1, QA-2, AN-1 and AN-2 ran the same check with this file in the include set, and it passed. This suggests DEV-4's rewrite converted the file. I could not observe the file's pre-DEV-4 bytes, so this is an inference.
  - DEV-4's note in `evidence/full-run.md:49` says the ENDOFLINE result is the "same as the baseline file". It is not: the baseline checkout of this file in the main worktree is CRLF.
  - `git diff` and the review identity do not see the difference, because `core.autocrlf=true` normalizes line endings. The blob Git commits is LF either way, so the committed content is unaffected.
- Proposed improvement and benefit: the developer rewrites the three files with CRLF, or runs `dotnet format --include` on the test file (developer only). This restores a passing format check on the working tree. The alternative is no code change: Git normalizes on commit, and the next checkout is CRLF. In that case the inaccurate "same as the baseline file" note should be corrected.
- Behavior-preservation risks: none. Only line endings change.
- Evidence type: measured result (byte counts and the formatter output)
- Verification / measurement plan: CR count equals LF count for each of the three files, and `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include tests/BellTower.Tests/Hosts/HookTrayStartTests.cs` exits 0.
- Relationship: new. It is a regression of the DEV-4 round. It has the same root cause class as ANALYSIS-003 and ANALYSIS-022, where the developer's write path changed bytes the developer did not type.

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-021 | `diff=d37c27308814` / `0d4c71bfb86f` | `grep -rn "tools/Shared" docs src tests tools scripts` returns nothing, and so does the backslash form. `docs/distribution-validation.md:21` names `tools/BellTower.FieldAcceptance/Scenarios/HookTiming.cs`, which exists | verified |
| QA-031 (DEV-4 correction, analyzer view) | same | `HookTrayStartTests.cs:528-536` replaces the fixed delay with a bounded poll on the capture count and the alive count. The poll uses `StandIns.Deadline` only as a hang guard, so it follows the "Tests" rules. It does not duplicate an existing helper. A pair of persistent live trays still fails `Assert.Single`. QA owns the functional re-run | verified (structure). Test file line endings are raised separately as ANALYSIS-041 |

## Assessment and limitations

- Outcome: ANALYSIS-021 is verified. The QA-031 correction is structurally sound: a bounded poll ends on the settled state, the deadline only guards a hang, no existing helper is duplicated, and two persistent trays are still detected. There is one new regression finding, ANALYSIS-041 (suggestion). DEV-4 wrote its files with LF endings, so the working-tree format check fails on the test file with `ENDOFLINE` only. Committed content is unaffected because Git normalizes line endings. The orchestrator decides whether to normalize the files or accept the result and correct the evidence note.
- Scope: DEV-4 changed only the three assigned files. None of them has a control byte.
- Not performed: build and test runs (QA owns them), the pre-DEV-4 bytes of the test file (not observable, so the conversion is inferred from earlier passing format checks), and any live or elevated check.
- Checks run: both identity runs (they match), both `tools/Shared` greps (no match), the control-byte scan (clean), CR and LF byte counts, and `dotnet format --verify-no-changes` on the test file (ENDOFLINE only).
- Unexpected writes: none. The client refused my write of this report to `reports/analysis-004.md`, so nothing was written to the repository. The scan script is in the session scratchpad, outside the repository.
