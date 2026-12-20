# Analysis report: share-state-file-reads / ANALYSIS-2 (recheck)

## Review target

- Reviewer / role: Claude Code subagent / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code (the subagent did not observe the version itself; the orchestrator ledger records 2.1.353) / spawned subagent, auto mode / claude-opus-5-5
- Date: 2026-12-20T09:14Z
- Change root / assignment: `openspec/changes/share-state-file-reads/` in worktree branch `share-state-file-reads` / ANALYSIS-2
- Task and requirement references: task 1.3 ([tasks.md](../tasks.md)); design decision 3 ([design.md](../design.md)); findings ANALYSIS-001 and ANALYSIS-002 ([analysis-001.md](analysis-001.md), [findings.md](findings.md))
- Scope and relevant neighboring paths: recheck of ANALYSIS-001 and ANALYSIS-002 plus a regression look at `src/BellTower/Hosts/VsCodeNavigator.cs`, `tests/BellTower.Tests/Hosts/VsCodeWindowNavigationTests.cs`, `src/BellTower/IO/ConfirmationEvidence.cs`, `src/BellTower/Diagnostics/CaptureHealthReporter.cs`, `src/BellTower/IO/IdentityPresentationStore.cs`. Neighbor read: `src/BellTower/IO/Json.cs` (`Decode`, `Options`), `src/BellTower/IO/AtomicFile.cs`.
- Baseline commit: a80b157
- Implementation identity (before): `./scripts/review-identity.ps1 -Baseline a80b157 -Paths src/BellTower/IO/AtomicFile.cs src/BellTower/Tray/TrayApplication.cs tests/BellTower.Tests/IO/StorageTests.cs src/BellTower/Hosts/VsCodeNavigator.cs tests/BellTower.Tests/Hosts/VsCodeWindowNavigationTests.cs src/BellTower/IO/ConfirmationEvidence.cs src/BellTower/Diagnostics/CaptureHealthReporter.cs src/BellTower/IO/IdentityPresentationStore.cs` -> HEAD a80b1577953570688256cdf38458b7cfb5e9db48; manifest `M` for all eight paths; tracked diff SHA-256 d705655ee12fad4ee3ba0262c8370e5385df1fcfb9c8efeb78f46444188c5b77; no untracked files in scope; `head=a80b157 baseline=a80b157 files=8 diff=d705655ee12f untracked=0/e3b0c44298fc`
- Before/after identity: after the analysis the same command printed `head=a80b157 baseline=a80b157 files=8 diff=d705655ee12f untracked=0/e3b0c44298fc`. The two outputs match, so the analysis changed nothing in scope.
- Prior reports / rechecked findings: [analysis-001.md](analysis-001.md): ANALYSIS-001, ANALYSIS-002

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| ANALYSIS-001: one registration reader | `git diff`; `grep ReadRegistration` over `src`, `tests`, `vscode`, `docs` | `ReadRegistration` and its stale comment are removed. `ReadFresh` calls `AtomicFile.Read<HostRegistration>(file)`. Its catch covers `IOException`, `JsonException`, `InvalidDataException`, `UnauthorizedAccessException`, and a null result is skipped. Its only references left are in this change's reports. | Fixed. A missing file (deleted between enumeration and read) now returns null instead of throwing `FileNotFoundException`, and both are skipped. Same outcome. Both clients (VS Code focus is provider-neutral). |
| ANALYSIS-001: test now guards reader-side sharing | Inspection of `RegistrationReaderCoexistsWithAWriterThatHoldsTheFile` | The writer holds the file with `FileAccess.Write`, `ReadWrite \| Delete`. The test asserts `File.ReadAllText` throws, then that `AtomicFile.Read<HostRegistration>` succeeds. The comment matches the code. | One test, one behavior. It is the reader-side regression test that decision 1 lacked. The `File.ReadAllText` assertion stays as a precondition check, so the test cannot pass vacuously; this is acceptable. The developer reports that the test fails with the old reader. Not re-run here with the old reader. |
| ANALYSIS-002: confirmation evidence reader | Diff inspection; `Json.Decode` in `src/BellTower/IO/Json.cs` | `Json.Decode<T>` is `JsonSerializer.Deserialize<T>(text, Json.Options)` and throws `InvalidDataException` on a `null` document. The caller keeps its `File.Exists` and 4 KiB guard and adds `InvalidDataException` to its catch. | Fixed. The options are the same as before. A `null` document still returns null. The results for missing, oversized and invalid files are unchanged. Both clients (Claude and Codex confirmation files share the path). |
| ANALYSIS-002: capture-health lag reader | Diff inspection | `JsonDocument.Parse(File.ReadAllText)` becomes `AtomicFile.Read<JsonElement>`. The 4 KiB and existence guard stays. The catch adds `UnauthorizedAccessException` and `InvalidDataException`. | Fixed. The deserialized `JsonElement` needs no disposal. A non-object root, or `default` after a race, makes `TryGetProperty` throw `InvalidOperationException`, which is already caught. The result is still null, so the behavior is unchanged. Both clients (`<provider>-observed.json`). |
| Regression: snapshot-read catch (decision 3) | Diff inspection of `IdentityPresentationStore.Read` | `UnauthorizedAccessException` is added to the catch, as in `HookOutput.Title`. | Matches decision 3. Status line rendering for both clients falls back instead of failing. No regression. |
| Simplification leftovers | Inspection of the five files | The registration reader is gone. The only remaining size guards are the caller-specific 4 KiB checks, which keep their previous results as task 1.3 requires. | Nothing left to remove in the target. |
| Build / tests / format | `dotnet build -c Release --no-restore`; `dotnet test -c Release --no-build --no-restore --filter "FullyQualifiedName~StorageTests\|FullyQualifiedName~VsCodeWindowNavigationTests\|FullyQualifiedName~Confirmation\|FullyQualifiedName~CaptureHealth\|FullyQualifiedName~IdentityPresentation"`; `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <8 target files>` | 0 warnings, 0 errors; 86 of 86 passed; format exit 0 | Passed. The full suite was not run here because QA owns it. |

## Findings

**No findings.** This recheck raises no new findings and uses none of the reserved IDs ANALYSIS-020 to ANALYSIS-029.

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-001 | `head=a80b157 baseline=a80b157 files=8 diff=d705655ee12f untracked=0` | `ReadRegistration` removed, no references left in the code. `ReadFresh` uses `AtomicFile.Read`, and its catch and null handling cover every outcome. The test now targets `AtomicFile.Read` and guards reader-side sharing. Targeted tests passed. | verified |
| ANALYSIS-002 | same | `ConfirmationEvidence.Read` and `CaptureHealthReporter.Lag` both read through `AtomicFile.Read`. Their 4 KiB guards stay. Their catches now include `InvalidDataException`, and the lag reader's also includes `UnauthorizedAccessException`. The JSON options are the same. Targeted tests passed. | verified |

## Assessment and limitations

- Task 1.3 is implemented as design decision 3 describes. Both findings are resolved with the smallest change, and the new edits cause no regression. Every path checked is provider-neutral, so the checks cover Claude Code and Codex equally.
- Not performed: running the coexistence test against a reverted `File.ReadAllText` reader (the developer reports it fails), the full suite (QA scope), and the installed check (task 2.2).
- No writes other than this report.
