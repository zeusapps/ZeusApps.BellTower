# Implementation 001 (developer, DEV-001)

Baseline `a9c5556`, branch `simplify-a-install-and-switching`, working tree uncommitted. Tasks 1.1, 2.1 to 2.4, 3.1 to 3.4, 4.1, 5.1, 5.2, 6.1, 6.2, 7.1 and the checks of 8.1.

## Decision 4: which branch task 1.1 chose

**Stable ingress file** (Codex keys hook trust on the command text). Evidence: `evidence/codex-trust-probe.md` (source reading of `rust-v0.172.0` `hooks/src/engine/discovery.rs` plus a probe against Codex 0.172.0 in a disposable `CODEX_HOME`: after trusting the hook, replacing the executable at the same path left it `trusted` with an unchanged hash and Codex's real runner ran the new bytes; changing one character of the command text made it `modified`). The launcher fallback was not built.

## What changed per task

| Task | Result |
| --- | --- |
| 1.1 | Probe done, evidence written. |
| 2.1 | `update --from <zip>` (`UpdateCommand`, `UpdateTransaction.StageLocal`): reads `<name>.release.json`, uses `<zip>.sha256` next to it, any version not installed yet, error for an installed one names `bell-tower use <v>`. |
| 2.2 | `bell-tower use <version>` (`UseCommand`, `UpdateTransaction.StageUse`): installed payload whose contract and file hashes verify, any version but the selected one, runs the target's `__apply-update`. |
| 2.3 | `update --retire <version>` calls `UpdateTransaction.Retire`. |
| 2.4 | `CaptureCompatibility` and `AttachmentHealthCompatibility` deleted with every call (`UpdateTransaction`, `BellTower.Launcher/Program.cs`, `BellTower/Program.cs`); `ValidateData`, retained-contract validation, `RetainedVersions`, `PayloadRemovalTestCheckpoint`, the per-plan outcome file and the old coordinator logic removed. `TryRemovePayload(installation, version, requireDevMarker)` keeps selected, previous and leased, and the dev-marker rule for Retire. `EnsureNoCoordinator` refuses while the owner of `pending.json` is alive and deletes a stale record. `Cleanup` also deletes `updates\<id>` folders other than the pending one. One `updates\outcome.json`. |
| 3.1 | `StableIngress` (new): `integrations/provider-ingress/bell-tower-ingress.exe`. `IngressProvision` targets it (`Place`), `HookCommandBuilder` is unchanged and writes whatever ingress path it is given. Setup's real-shell verification (`ProviderHookProbe.Verify`) is unchanged. |
| 3.2 | `Apply` swaps the stable file after selection and before the tray starts (`File.Replace` with a `.new` copy and an `.old-<guid>` backup; earlier `.old-*` are deleted best effort). A failed swap is an activation failure; the revert selects the original and swaps its ingress back. A target that does not exist (setup never applied) or a version without an ingress leaves things as they are. |
| 3.3 | The existing owned-entry replacement rewrites per-hash commands (the ownership record holds them); `SetupPlan.Apply` then calls `StableIngress.DeleteLegacyImages` (the `1\` folder; an image still in use is left). |
| 3.4 | `HookIngressImageReporter` now reports `current`, `mismatch` (advice: `bell-tower use <selected version>` or setup) and `per-hash (run setup once)` per provider; `HookStartReporter.availability` reads `needs attention: ...` for the last two. |
| 4.1 | `LegacyImport`, `ImportCommand`, their tests and the storage test removed; `import` is gone from `--help`; the capability row and docs lost the badge import. |
| 5.1 | `scripts/install-dev.ps1` is 76 lines: `Switch` (default, stale-build refusal kept), `Use -Version`, `Retire -Version`; no product assemblies loaded. `InstallDevScriptTests*.cs` and `InstallDevFunctionHarness.ps1` deleted; one script test (stale refusal) added. `tests/BellTower.Tests.FakeLauncher` is **kept**: `HookTrayStartTests` and `BuiltApplication` use it. |
| 5.2 | `install-dev-build` rewritten (Build, Switch, Verify, Use, Retire); both copies identical; `InstallDevBuildSkillTests` updated to the new procedure. |
| 6.1 | Deleted `UpgradeWithoutSetupScenario`, `FaultGroupRun`, `FaultsAndRollbackScenario`, `InstallSwitch`, `IngressImage`, `LossPredicates`, `SpoolInjection` (the last three only served the removed scenarios), the baseline download and options in `scripts/field-acceptance.ps1` and `Program.cs`, `BaselineProvenance`, and `FaultInjectionTests` (its `ProcessEnvironment` collection definition moved to `tests/BellTower.Tests/Testing/ProcessEnvironmentCollection.cs`). `five-conversations` gained one null-process conversation per provider (`null-process-conversation/<provider>`): a plain launch whose hooks find no agent process, asserting one placeholder attachment, no process identity, no provider image in its ancestry and one wait. Default scenario is `five-conversations`; `--list` shows `five-conversations` and `packaged-hook-benchmark`. |
| 6.2 | `tools/BellTower.Smoke` rewritten around the spec: baseline, candidate, setup once, second package (`update-acceptance.ps1` builds this source with the next patch as a fixture version) through `update --from` with no setup rerun, hooks of both providers delivered through the stable ingress, provider settings byte-identical, selected version and stable file equal to the second package. The injected readiness failure (`VerifyRollback`) and its fixed windows, the legacy-launcher hook branches and the tolerate-switch-failures option are gone; waits are on the outcome file and presence; trays are stopped by their exact `--data-dir` and the exit request is repeated until the tray is gone (the B2 teardown race), after waiting for presence. |
| 7.1 | Docs updated: `installation.md`, `releases.md`, `development.md`, `hook-ingress.md`, `distribution-validation.md`, `compatibility.md` (row now "Hook image after an update or a switch"), `follow-ups.md`, `session-identity.md`; new `docs/release-notes-next.md` with the one-time step and the decision 1 limitation. `.github/workflows/validate.yml`: dropped the per-plan outcome artifact glob. |

## Tests

Deleted: the install-dev script tests and harness, `AttachmentHealthCompatibilityTests`, `LegacyImportTests`, `HookMaintenanceTests` (its slow-hash checkpoint no longer exists), `FaultInjectionTests`, the rollback and compatibility cases in `DistributionTests`, `FastHookSetupTests` and `ConversationLifecycleTests`, the old `PayloadRetentionTests` and `HookIngressImageReporterTests` cases.

Added (one per behavior): `SwitchTests` (update --from names `use`; use refuses uninstalled and selected, as a theory; use verifies hashes; busy and stale pending; stable ingress swap and swap back), `SwitchProcessTests` with the real launcher, payloads and coordinator (update --from activates and swaps; use selects an older version and swaps back; a failed swap selects the previous version again and restarts its tray), `PayloadRetentionTests` (cleanup keeps selected, previous and leased; cleanup removes stale update folders; retire), `StableIngressSetupTests` (a theory over the provider: stable form, per-hash replaced, unrelated hook kept, folder gone), `HookIngressImageReporterTests` (a theory over provider and the three states), `InstallDevScriptTests` (stale refusal).

## Line counts (`*.cs`, `*.ps1`, `*.psm1`, `*.psd1`, `*.csproj`, excluding `bin` and `obj`)

| Path | Before | After |
| --- | --- | --- |
| `src` | 21,766 | 21,609 |
| `tests` | 35,197 | 32,189 |
| `tools` | 6,899 | 5,204 |
| `scripts` | 2,298 | 752 |

## Checks

| Check | Result |
| --- | --- |
| `dotnet build -c Release --no-restore` | passed (0 warnings, 0 errors; also with `--no-incremental`) |
| `dotnet test -c Release --no-build --no-restore` | final full run: 2156 passed, 2 failed (`AudioQueueTests.NativeProbeExceptionReturnsUnknownInsteadOfEscapingDoctor`, `CodexTransportTests.RemovedSocketFailsTheNextOpenAsMissing`); both pass when their classes run alone (71 of 71). Earlier full runs failed other `Codex*` websocket and audio tests the same way (the B1 timing tests of the handoff), and 4 tests of mine that I fixed. None of these paths is touched by this change |
| `node --test vscode/service.test.js vscode/focus.test.js` | passed (39) |
| `dotnet format ... --verify-no-changes --include <changed .cs files>` | passed |
| `openspec validate simplify-a-install-and-switching --strict` | passed |
| Native hook probe (`BELLTOWER_RUN_NATIVE_HOOK_PROBES=1`, packaged ingress) | passed (Claude Code through Git Bash, Codex 0.172.0 through its native runner; disposable data and `CODEX_HOME`) |
| 5.1 `install-dev.ps1 -Action Switch` against a disposable installation and data | passed: dev package 0.1.9041 installed next to 0.1.9040, outcome `activated`; `Use` back to 0.1.9040 passed; `Retire` of the previous version refused with its reason |
| 6.2 `./scripts/update-acceptance.ps1` | passed: `PACKAGED UPDATE PASSED: old 0.1.7 -> new 0.1.11 -> 0.1.12 ...` (fixture 0.1.7 baseline, candidate, second fixture package through `update --from`, Claude Code and Codex captures through the stable ingress, settings unchanged). On a machine with a desktop shell, hooks start a tray, so the smoke records the user stop for the installation that must have no tray. |
| 6.1 full field-acceptance harness run | not run (task 6.1 does not require it; 8.3) |

## Limitations and decisions needed

1. **Bootstrap.** `install-dev.ps1` runs the selected installed version's own `bell-tower update --from`. An installation whose selected version predates this change (for example the maintainer's current dev build) has no such command, so task 8.3 step 1 cannot start with the script. Needs a decision: a one-time manual first install of this change's package (extract the package payload into `versions\` and select it), or accept installing through the older script from the baseline commit once.
2. Stable ingress and `use` of a version built before this change: documented in the release notes and compat row (doctor `mismatch`).
3. The readiness-timeout path itself (tray never confirms within 20 s) has no test, because it would need a wall-clock wait. The revert it triggers is the one exercised by `AFailedSwitchSelectsThePreviousVersionAgainAndRestartsItsTray`, which fails the activation through the stable-ingress swap.
4. `README.md` (line 40) still mentions "legacy import" and line 64 "rollback"; the root README is outside my paths.
5. `capture-protocol.json` is still written by setup and read by nothing now. Left for `simplify-b` or `simplify-d`.
6. Removed `ANALYSIS-002` and `ANALYSIS-240` from `docs/follow-ups.md` (both about a manual rollback to an older version, which this change redefines as `use`). Say so if they should stay.
7. Removing `FaultInjectionTests` also removed the unit tests of `ProcessEnvironmentSwap` (ANALYSIS-171), which stays in use by `Instance` and `AgentSession`.
8. A leaked tray from the existing suite (started from the build output with a `unit-tests` data directory) held the build output once; I stopped that one process only. Not caused by the new tests, which run installation copies.
9. The null-process conversation in `five-conversations` compiles and the harness `--list` runs, but the scenario itself was not run.
