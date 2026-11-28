# Implementation 002 (developer, DEV-002 fix round)

Same baseline `a9c5556`, tree uncommitted. Target identity: `head=a9c5556 baseline=a9c5556 files=75 diff=37a57d26887c untracked=6/f6c8185b1978` (paths: src tests tools scripts docs .claude/skills .agents/skills vscode .github README.md).

## Changed decision: ANALYSIS-004

Automatic cleanup is the only payload removal. `UpdateTransaction.Cleanup` keeps the selected version, the newest installed stable release (no dev marker, not in the dev range), the original and target of the pending transaction, and leased versions; it removes every other payload and every update folder that is not the pending one. `Retire`, `TryRemovePayload`'s dev-marker branch, `RetainedVersions`, `update --retire`, the script's Retire action, the skill's Retire section and their tests are gone. The skill now returns to the stable release with `Use`. `git grep -n -i retire -- src scripts .claude/skills/install-dev-build .agents/skills/install-dev-build` finds only an unrelated comment in `ChangeOrigin.cs`. Tests: `PayloadRetentionTests` (the spec scenario: 0.1.9042 selected, 0.1.9041, 0.1.10, 0.1.11 installed, plus one leased; the original and target of a running transaction; stale update folders).

## Findings

| ID | What changed |
| --- | --- |
| QA-001 | `StableIngress.DeleteLegacyImagesWhenUnused` deletes `provider-ingress/1` only when no owned settings file of either provider still names a per-hash path (reads `integration.json`, then each owned settings file). `SetupPlan.Apply` calls it after the writes. Theory `StableIngressSetupTests` (both orders over the provider) runs two `SetupPlan.Apply` calls: the folder stays after the first client, goes after the second, unrelated hooks stay. |
| QA-002 | `SwitchProcessTests.AddPayload` no longer opens the copied payload: file hashes come from one cached hash of the immutable build output (plus the two small generated files), so nothing that scans or locks a fresh copy can fail it. No retry added. |
| QA-003 | Fixed `docs/releases.md` (acceptance paragraph), `docs/attachment-health.md`, `docs/compatibility.md` (rows and line 7), `docs/hook-ingress.md` (lines 65 and 85), `CapabilityMatrix.cs` (same sentences), `README.md` (legacy import, rollback), plus the retire and previous wording in `docs/development.md`, `docs/releases.md`, `docs/release-notes-next.md`. |
| QA-004 / ANALYSIS-002 | Deleted `ProcessEnvironmentSwap`, `Instance.WithProcessEnvironment`, the three `ThrowIfForeign` calls, `LaunchKind.HooksLostAcrossUpgrade` and `HooksLostAcrossRollback`, `ConversationSurfaces.RequireCandidate` (and the unused `candidateVersion` parameter), and the now unused `ProcessEnvironmentCollection` with its two test attributes. `docs/development.md` updated. |
| ANALYSIS-001 | Removed the `capture-protocol.json` write, its test assertion and doc sentence; removed the presence-capture refusal in `IngressProvision.Apply`; `Installation.VerifyFiles` and `IngressProvision.Plan` require the ingress unconditionally (fixtures now list one); deleted the smoke's `HasFastIngress`; fixed the `StableIngress.Replace` comment. `capture = 1`, `attachmentHealth = 1` and `TrayHost`'s `Capture: 1` stay. |
| ANALYSIS-003 | `UpdateTransaction.WaitForOutcome(installation, planId, timeout)`: done when `pending.json` no longer holds the plan or its owner is dead; returns the plan's outcome. `update --from` and `use` wait for it (2 minutes), print the outcome and exit non-zero unless `activated` or `monitoring-restored`; the download `update` stays asynchronous. `Wait-Outcome` is gone from the script; the smoke uses `WaitForOutcome` for its in-process updates and the blocking CLI for the second package. The script runs the command with its output redirected to files, because a pipe would stay open until the restarted tray exits (checked with a running tray). |
| ANALYSIS-005 | `Stage`, `StageUse` and `Apply` wait up to 5 s for the update gate and then refuse as busy; `EnsureNoCoordinator` is removed (Apply's id and token check rejects a superseded plan). The retry loop in `SwitchProcessTests` and the in-process busy test are removed. |
| ANALYSIS-006 | One `Begin` for the shared staging preamble (separate directories, gate, selection), same order and messages. |
| ANALYSIS-007 | `DistributionTests.StableResolutionPinsThePayloadToTheLauncher` keeps only the launcher-pin assertion. |

Also: `DevBuildTests.PreviousMayNameADevVersionAndCleanupRetainsIt` removed (previous is no longer retained); the revert test now targets `9.9.9` (the newest stable release, which the tray's own cleanup keeps) instead of a "previous" version.

## Line counts (before DEV-001 -> after DEV-001 -> now)

| Path | Baseline | DEV-001 | Now |
| --- | --- | --- | --- |
| `src` | 21,766 | 21,609 | 21,636 |
| `tests` | 35,197 | 32,189 | 32,128 |
| `tools` | 6,899 | 5,204 | 5,085 |
| `scripts` | 2,298 | 752 | 741 |

## Checks

| Check | Result |
| --- | --- |
| `dotnet build -c Release --no-restore` (also `--no-incremental`) | passed, 0 warnings, 0 errors |
| `dotnet test -c Release --no-build --no-restore` | one full run: 2151 passed, 5 failed (`BoundedStateTests`, `CaptureTests` codex, `AudioQueueTests`, `CodexSharedRuntimeServiceTests`, `CodexTransportTests`, all load-sensitive); those five classes rerun together: 172 of 172 passed. None touches this change |
| `node --test vscode/service.test.js vscode/focus.test.js` | passed (39) |
| `dotnet format ... --verify-no-changes --include <changed .cs files>` | passed |
| `openspec validate simplify-a-install-and-switching --strict` | passed |
| `install-dev.ps1 -Action Switch` then `-Action Use` on a disposable installation with a running disposable tray | passed: `monitoring-restored: 0.1.9051`, then `monitoring-restored: 0.1.9050`, both exit 0 |
| `./scripts/update-acceptance.ps1` | passed (`PACKAGED UPDATE PASSED: old 0.1.7 -> new 0.1.11 -> 0.1.12 ...`) |
| Full field-acceptance harness run | not run |
