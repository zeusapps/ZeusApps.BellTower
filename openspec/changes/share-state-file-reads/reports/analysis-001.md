# Analysis report: share-state-file-reads / ANALYSIS-1 (round 1)

## Review target

- Reviewer / role: Claude Code subagent / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code (version not independently observed by the subagent; the orchestrator ledger records 2.1.353) / spawned subagent, auto mode / claude-opus-5-5
- Date: 2026-12-20T08:52Z
- Change root / assignment: `openspec/changes/share-state-file-reads/` in worktree branch `share-state-file-reads` / ANALYSIS-1
- Task and requirement references: tasks 1.1 and 1.2 ([tasks.md](../tasks.md)); design decisions 1, 1a and 2 ([design.md](../design.md)); requirement "Local state survives concurrent readers" ([specs/session-tracking/spec.md](../specs/session-tracking/spec.md))
- Scope and relevant neighboring paths: `src/BellTower/IO/AtomicFile.cs`, `src/BellTower/Tray/TrayApplication.cs` (`RefreshOverview` catch), `tests/BellTower.Tests/IO/StorageTests.cs`. Neighbors read: `src/BellTower.Protocol/HookOutput.cs`, `src/BellTower.Protocol/CaptureSpool.cs`, `src/BellTower.Protocol/HookTrayStart.cs`, `src/BellTower.Distribution/DistributionJson.cs`, `src/BellTower.Distribution/Installation.cs`, `src/BellTower.Launcher/Program.cs`, `src/BellTower/Updates/UpdateTransaction.cs`, `src/BellTower/IO/IdentityPresentationStore.cs`, `src/BellTower/IO/ConfirmationEvidence.cs`, `src/BellTower/IO/ToneLibrary.cs`, `src/BellTower/IO/StateStore.cs`, `src/BellTower/Providers/CaptureConsumer.cs`, `src/BellTower/Diagnostics/CaptureHealthReporter.cs`, `src/BellTower/Hosts/VsCodeNavigator.cs`, `tests/BellTower.Tests/Hosts/VsCodeWindowNavigationTests.cs`, `vscode/service.js`
- Baseline commit: a80b157
- Implementation identity (before): `./scripts/review-identity.ps1 -Baseline a80b157 -Paths src/BellTower/IO/AtomicFile.cs src/BellTower/Tray/TrayApplication.cs tests/BellTower.Tests/IO/StorageTests.cs` -> HEAD a80b1577953570688256cdf38458b7cfb5e9db48; manifest `M` for all three paths; tracked diff SHA-256 b53f4eb613c712cae3ff775e6b84ec74296da923f496a9c20c949da6d767b990; no untracked files; `head=a80b157 baseline=a80b157 files=3 diff=b53f4eb613c7 untracked=0/e3b0c44298fc`
- Before/after identity: after the analysis the same command printed `head=a80b157 baseline=a80b157 files=3 diff=b53f4eb613c7 untracked=0/e3b0c44298fc`. Identical; no unexpected mutation.
- Prior reports / rechecked findings: none

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Simplicity of the writer (decision 1a) | Inspection of `AtomicFile.Write` | `File.Exists(path)` then `File.Replace(temporary, path, null, ignoreMetadataErrors: true)`, else `File.Move(temporary, path, true)` | Simplest correct form. `File.Replace` requires an existing target, so the split cannot collapse to one call; a try-`Replace`-catch-`FileNotFoundException` fallback is no simpler. The existence race is covered by callers' existing catches, as the design states. The `finally` temp cleanup still covers a failed replace. No finding. Both clients (shared writer). |
| Simplicity of the reader (decision 1) | Inspection of `AtomicFile.Read` against `File.ReadAllText` | `FileStream(..., FileShare.ReadWrite | FileShare.Delete)` + `StreamReader(UTF8, detect BOM)` | Same decoding as `File.ReadAllText`; limit and missing-file result kept. No finding. Both clients (status line uses it for Claude Code and Codex). |
| Duplication: hook ingress reader | Inspection of `HookOutput.Title` | Already opens the snapshot with `ReadWrite | Delete` | Separate copy is justified: `BellTower.Protocol` is the slim ingress library and cannot reference `BellTower.IO`. Share modes now agree. No finding. Both clients (shared hook ingress). |
| Parity gap: other overwrite-by-move writers of concurrently read files | `grep` for `File.Move`, `File.Replace`, `File.ReadAll*`, `FileShare.` under `src/`; inspection of each writer and its concurrent readers | `CaptureSpool.Write` moves to a unique new name without overwrite; `CaptureSpool.RecordRejection` and `HookTrayStart.WriteRecord` overwrite by move but catch all I/O failures, and `HookTrayStart` records are only written while no tray runs (a lost claim means another hook starts the tray); `DistributionJson.Write` of `current.json` and the launcher's read both run under the `launch` `InstallationGate`, so they never overlap; `tray.json` presence is written once from `Tick`, whose catch handles `UnauthorizedAccessException` and retries next tick (`ready` stays false); `ToneLibrary` writes content-addressed files only when absent | No writer of a concurrently read file still has an unhandled overwrite-by-move failure that reaches a dialog or breaks a supported flow. No finding. Covers both clients (all paths are provider-neutral). |
| Duplication: other shared-read copies made obsolete | Inspection of `VsCodeNavigator.ReadRegistration` and its test | Comment and test premise say `AtomicFile.Read` does not share | See ANALYSIS-001. |
| Direct `File.ReadAllText` readers of files `AtomicFile.Write` replaces | Inspection of readers listed by the grep | `ConfirmationEvidence.Read`, `CaptureHealthReporter.Lag` (doctor only) read files the tray rewrites per capture | See ANALYSIS-002. |
| Other async-void or event paths in the tray | Inspection of every `async void` and event handler in `TrayApplication` | `Navigate` -> `MarkViewed` and `NavigationNotice.RunAsync` catch `UnauthorizedAccessException`; `Tick` catches it; `PositionChanged` -> `AtomicFile.Write(paths.Position)` is uncaught, but no Bell Tower process reads the position file concurrently (only the tray at startup) | No other path lets this race escape to the WinForms dialog. The position write has no concurrent Bell Tower reader, and `File.Replace` fails in fewer cases than the earlier move, so it is not a regression. No finding. Both clients. |
| Architecture fit | Comparison with `docs/development.md` layer rules (IO owns file access; Tray is glue) | Changes stay in `IO/AtomicFile` and one Tray catch filter | Fits. No finding. |
| Performance of the 2 s refresh | Inspection of `IdentityPresentationStore.Save` and `RefreshOverview` | `Save` reads every refresh but writes only on change or the 15 s heartbeat; the read path costs the same as `File.ReadAllText` | Hypothesis, not measured: `ReplaceFileW` costs more than `MoveFileExW` (it also merges attributes and security) plus one extra existence check, but writes are rare (per changed session or per 15 s), so the refresh cost change is negligible. No measurement warranted; if wanted, time 1000 `AtomicFile.Write` calls on an existing file before and after in a disposable directory. No finding. |
| Test | Inspection; scoped test run | New test holds the target with `AtomicFile.Read`'s share mode and checks `Write` then `Read` | One test, one behavior; it guards decision 1a. It does not guard the read side (decision 1): reverting `Read` to `File.ReadAllText` would keep it green. ANALYSIS-001 proposes reusing an existing test for that instead of adding one. |
| Build / tests / format | `dotnet build -c Release --no-restore`; `dotnet test -c Release --no-build --no-restore --filter "FullyQualifiedName~StorageTests|FullyQualifiedName~RegistrationReaderCoexists"`; `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <3 target files>` | 0 errors; 20 of 20 passed; format exit 0 | Passed. Full suite not run (QA owns it). |

## Findings

### ANALYSIS-001: `VsCodeNavigator.ReadRegistration` duplicates the now-shared `AtomicFile.Read`, and its comment and test premise are now false

- Severity: suggestion
- Related task / requirement: 1.1, design decision 1
- Locations: `src/BellTower/Hosts/VsCodeNavigator.cs:208` and `:224-236` at a80b157 plus working diff; `tests/BellTower.Tests/Hosts/VsCodeWindowNavigationTests.cs:439-447`
- Observation: `ReadRegistration` exists only because `AtomicFile.Read` did not share delete. Its doc comment says "Scoped to registrations; AtomicFile.Read is unchanged", and the test `RegistrationReaderCoexistsWithAWriterThatHoldsTheFile` says "File.ReadAllText (the shared AtomicFile.Read) cannot open a file a writer holds". After task 1.1 both statements are false: `AtomicFile.Read` opens with the same `ReadWrite | Delete` share. That leaves two mechanisms for one job in the same assembly, and the comment contradicts the code.
- Proposed improvement and benefit: Remove `ReadRegistration` (about 12 lines) and call `AtomicFile.Read<HostRegistration>(file)` in `ReadFresh`. The caller's catch already handles `IOException`, `JsonException` and `InvalidDataException`, and a null result is already skipped. Retarget the existing registration test to `AtomicFile.Read` (writer holds the file with `FileAccess.Write`, `ReadWrite | Delete`; the read succeeds) and drop its `File.ReadAllText` assertion. That keeps one test, removes a copy of the read rule, and makes the test guard decision 1's read side, which the new `StorageTests` test does not. Minimum alternative: correct the comment and the test comment only.
- Behavior-preservation risks: the registration size limit grows from 64 KiB to the shared 16 MiB (still bounded; registrations come from Bell Tower's own VS Code extension). The length check moves from the open stream to `FileInfo` before opening, which matters only if a registration grows between the check and the read. Focus behavior for Claude Code and Codex sessions in VS Code terminals is unchanged.
- Evidence type: source observation
- Verification / measurement plan: build; run `VsCodeWindowNavigationTests`; `node --test vscode/service.test.js vscode/focus.test.js` is unaffected (no JS change).
- Relationship: none

### ANALYSIS-002: Two doctor readers of tray-rewritten files still read with `File.ReadAllText`, so a doctor run can fail the tray's capture write

- Severity: suggestion
- Related task / requirement: 1.1, design decisions 1 and 1a, design non-goal "Changing the other direct `File.ReadAllText` users"
- Locations: `src/BellTower/IO/ConfirmationEvidence.cs:35`; `src/BellTower/Diagnostics/CaptureHealthReporter.cs:83`; writers `src/BellTower/Providers/CaptureConsumer.cs:78` (`<provider>-observed.json`, every applied capture) and `src/BellTower/IO/ConfirmationEvidence.cs:27` (every human prompt)
- Observation: The design's non-goal says the remaining `File.ReadAllText` users read files Bell Tower does not rewrite often. These two readers are diagnostics, but the files they read are rewritten by the tray at hook cadence through `AtomicFile.Write`. Per the DEV-1 probe, `File.Replace` fails with a sharing violation while the target is open with `FileShare.Read` only. The `observed.json` write is not caught inside `CaptureConsumer.Prepare`, so a collision fails that `Drain`: `Tick` catches it, records a refresh failure and shows "Local state could not be refreshed" for one tick, then the capture replays idempotently. Not a regression (the earlier move failed with any open handle), and it needs a manual `doctor` run at the instant of a write, so the effect is small.
- Proposed improvement and benefit: Read both through `AtomicFile.Read<T>` (keeping each caller's existing catch and size intent). That is two one-line changes, removes two more copies of the read rule, and closes the last Bell Tower reader-versus-writer collision on these files for both clients. If the orchestrator prefers no code, record a one-line known limitation instead.
- Behavior-preservation risks: `ConfirmationEvidence.Read` deserializes with `Json.Options` through `JsonSerializer`; `AtomicFile.Read` uses `Json.Decode`, which should use the same options (verify). Size guards change from 4 KiB to 16 MiB; both remain bounded. `CaptureHealthReporter.Lag` parses a `JsonDocument`; it can read `AtomicFile.Read<JsonElement>` or keep its own parse over a shared-read stream.
- Evidence type: source observation (failure mode inferred from the DEV-1 probe recorded in design.md; not reproduced here)
- Verification / measurement plan: build; existing doctor/diagnostics tests. No new test needed.
- Relationship: none

## Re-verification

None: first round.

## Assessment and limitations


- The implementation of tasks 1.1 and 1.2 is minimal and fits the architecture. The `File.Exists` + `File.Replace` / `File.Move` split is the simplest correct writer, the reader matches `File.ReadAllText` decoding, and the `RefreshOverview` filter is the only tray path where this race could reach the WinForms dialog. All checks cover Claude Code and Codex equally: the writer, the status line reader, the hook ingress reader and the tray refresh are provider-neutral.
- No remaining writer in `BellTower.Protocol`, `BellTower.Distribution` or the main executable has an unhandled overwrite-by-move failure against a concurrent Bell Tower reader in a supported flow (details in the analysis table).
- Both findings are optional simplifications; neither blocks the change.
- Not performed: full test suite (QA scope), the installed check (task 2.2), and any timing measurement of `File.Replace` (judged unnecessary). Not analyzed: whether a new open of the target during `ReplaceFileW` can briefly see a delete-pending name; that is a correctness question for QA. `HookOutput.Title` returns null on `IOException` and `UnauthorizedAccessException`; `IdentityPresentationStore.Read` returns null on `IOException` but not on `UnauthorizedAccessException`, so QA may want to confirm which exception a reader sees in that window.
- No writes other than this report.
