> **Saved by the orchestrator (fallback).** Reviewer: code-analyzer subagent for assignment ANALYSIS-002. Client: Claude Code 2.1.332, subagent of the orchestrator session, auto mode. Model: `claude-opus-5-5` (role default). The client refused the reviewer's own write of this file with: "Subagents should return findings as text". The report below is the reviewer's returned text, saved verbatim (only the harness's two-space indentation was removed).

# Analysis report: simplify-a-install-and-switching / ANALYSIS-002 (recheck)

## Review target

- Reviewer / role: code-analyzer subagent (assignment ANALYSIS-002) / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.332, subagent of the orchestrator session, auto mode / `claude-opus-5-5` (role default)
- Date: 2026-11-28T17:29Z
- Change root / assignment: `openspec/changes/simplify-a-install-and-switching` / ANALYSIS-002, a recheck of ANALYSIS-001 to ANALYSIS-007 plus regression
- Task and requirement references:
  - tasks 2.1 to 2.4, 3.3, 5.1, 5.2, 6.1 and 6.2 ([tasks.md](../tasks.md));
  - the ANALYSIS-004 user decision in [proposal.md](../proposal.md) (R1 and R4) and [design.md](../design.md) decision 2;
  - the `application-distribution` and `development-builds` deltas, "Safe cleanup and legacy migration";
  - the developer's notes in [evidence/implementation-002.md](../evidence/implementation-002.md).
- Scope and relevant neighboring paths:
  - `src/BellTower/Updates/UpdateTransaction.cs`, `src/BellTower/Cli/UpdateCommand.cs`, `src/BellTower/Cli/UseCommand.cs`;
  - `src/BellTower/Setup/StableIngress.cs`, `src/BellTower/Setup/IngressProvision.cs`, `src/BellTower/Setup/SetupPlan.cs`;
  - `src/BellTower.Distribution/Installation.cs`, `src/BellTower/IO/AtomicFile.cs`;
  - `scripts/install-dev.ps1`, `tools/BellTower.Smoke/Program.cs`, `tools/BellTower.FieldAcceptance/**`;
  - both `install-dev-build` skill copies, `docs/development.md`, `docs/releases.md`, `docs/installation.md`;
  - `tests/BellTower.Tests/Updates/{SwitchTests,SwitchProcessTests,PayloadRetentionTests,DistributionTests}.cs`.
- Baseline commit: `a9c5556` with the uncommitted DEV-002 tree
- Implementation identity (before): `./scripts/review-identity.ps1 -Baseline a9c5556 -Paths src tests tools scripts docs .claude/skills .agents/skills vscode .github README.md` printed HEAD `a9c5556cdaa2ce5232efe1de601767cacfad03c9` and tracked diff SHA-256 `37a57d26887cdb008b096493c25ac521d967738ad04bed5c1099384a4f9424fd`. Its 6 untracked files are `docs/release-notes-next.md`, `UseCommand.cs`, `StableIngress.cs`, `StableIngressSetupTests.cs`, `SwitchProcessTests.cs` and `SwitchTests.cs`. Summary: `head=a9c5556 baseline=a9c5556 files=75 diff=37a57d26887c untracked=6/f6c8185b1978`. This matches the assignment.
- Before/after identity: after the recheck the same command printed `head=a9c5556 baseline=a9c5556 files=75 diff=37a57d26887c untracked=6/f6c8185b1978`. It is identical, and nothing was written.
- Prior reports / rechecked findings: [analysis-001.md](analysis-001.md) (ANALYSIS-001 to ANALYSIS-007)

Source references below point to the reviewed target: `a9c5556` plus the uncommitted tree with diff `37a57d26887c`.

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Removal of the targeted symbols | `Grep` over `src tools tests scripts docs .claude/skills .agents/skills README.md` for `capture-protocol`, `presence.Capture`, `HasFastIngress`, `contract.Capture`, `EnsureNoCoordinator`, `Retire`, `--retire`, `ProcessEnvironmentSwap`, `WithProcessEnvironment`, `HooksLostAcross`, `RequireCandidate`, `ProcessEnvironmentCollection` | The only hits left are `ReleasePackage.cs:69` and `ReleaseContract.cs:42` (outside the minimum proposal and kept for installed older versions), the production-isolation watch entry `ProductionLocations.cs:28` (allowed to stay by ANALYSIS-001), and history lines in `docs/handoffs/post-0.1.11-handoff.md`. | Removals confirmed |
| Transaction, cleanup, wait | Read the whole `UpdateTransaction.cs`; traced `Begin`, `Apply` and its revert, `Cleanup`, `NewestStable`, `ReadPending`, `TryRemovePayload` and `WaitForOutcome` against the user decision and the spec scenario "Unreferenced version" | See the re-verification table | Resolved; one rare-path note under ANALYSIS-003 |
| CLI and script | Read `UpdateCommand.cs`, `UseCommand.cs`, `install-dev.ps1` | `--retire` and the Retire action are gone. `update --from` and `use` wait through `Launch(…, wait: true)`. The script has no polling and no `pending.json` knowledge. | Resolved |
| Tests | Read the retention, switch and distribution tests | There is no retry loop and no in-process busy test. The only `Thread.Sleep` is in the `WaitFor` helper. Retention tests follow the spec scenario. `DistributionTests` keeps only the launcher-pin assertion. | Resolved |
| Regression: legacy-image deletion | Read `StableIngress.DeleteLegacyImagesWhenUnused`, `SetupPlan.Apply` and `AtomicFile.Read` | Deletion happens only when no owned settings file names a per-hash path. An unreadable `integration.json` is not a realistic input, because the same `Apply` has just written the ownership record. | No regression found |
| Parity | Inspection | The cleanup, the wait and the gate are provider-neutral. The skill copies are identical (`diff`). | Covers both clients; no gap |
| Build, test, format | Not run | DEV-002 recorded build, test (5 load-sensitive failures that pass on rerun), VS Code tests, format and `openspec validate` | Not run (inspection-only recheck) |

## Findings

**No findings.** No new defect was found in the changed code. ANALYSIS-100 to ANALYSIS-199 are unused.

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-001 | `diff=37a57d26887c` | Grep finds no `capture-protocol.json` write, test assertion or doc sentence; the isolation watch entry stays, as allowed. The presence-capture refusal is removed from `IngressProvision.Apply`. `Installation.cs:87-88` and `IngressProvision.cs:20` require the ingress unconditionally. `HasFastIngress` is deleted. The `StableIngress.Replace` comment now reads "Does nothing when setup never created it". `capture = 1`, `attachmentHealth = 1` and the tray's `Capture: 1` are still written for installed older versions. | verified |
| ANALYSIS-002 | `diff=37a57d26887c` | No hits for `ProcessEnvironmentSwap`, `WithProcessEnvironment`, `HooksLostAcross`, `RequireCandidate` or `ProcessEnvironmentCollection`. `docs/development.md` no longer mentions a baseline, the environment swap or reading 0.1.9 state. | verified |
| ANALYSIS-003 | `diff=37a57d26887c` | Details below the table. | verified (residual note below) |
| ANALYSIS-004 | `diff=37a57d26887c` | Details below the table. | verified (resolved by the user decision) |
| ANALYSIS-005 | `diff=37a57d26887c` | Details below the table. | verified |
| ANALYSIS-006 | `diff=37a57d26887c` | One `Begin` (`UpdateTransaction.cs:86-98`) keeps the same order: the reparse check, directory separation, gate, selection. It disposes the gate if `Selection()` throws. `Stage` and `StageUse` both use it, and `StageUse` keeps its synchronous `VerifyFiles`. | verified |
| ANALYSIS-007 | `diff=37a57d26887c` | `DistributionTests.StableResolutionPinsThePayloadToTheLauncher` asserts only `StableExecutable`. The lease rule is asserted once, in `PayloadRetentionTests`. | verified |

**ANALYSIS-003 evidence:**

- `UpdateTransaction.WaitForOutcome(installation, planId, timeout)` is the one owner of the rule. The transaction is finished when `pending.json` is gone, holds another plan, or names a dead owner. It returns the outcome only when the outcome's id is this plan's.
- `UpdateCommand.Launch(…, wait: true)` uses it for `update --from` and `use`, and returns non-zero unless the outcome is `activated` or `monitoring-restored`.
- The smoke uses it (`Program.cs:128,169`) or the blocking CLI (`:187`). The script and the tests no longer read `pending.json`.
- The stuck wait after a failed revert is fixed: the dead helper ends the wait.

**ANALYSIS-004 evidence:**

- `Cleanup` (`UpdateTransaction.cs:221-245`) keeps:
  - the selected version;
  - `NewestStable`, meaning no dev marker and not in the dev range;
  - `pending.Original` and `pending.Target`;
  - leased versions, through the exclusive lease in `TryRemovePayload`.

  It removes everything else. This matches the spec scenario and is asserted by `PayloadRetentionTests`, which covers the scenario, the running transaction and stale update folders.
- `Retire`, the dev-marker branch, `--retire`, the script action and the skill section are gone.
- The revert target stays protected: the update gate is held across `Apply`, and `pending.json` names the original until the revert removes it.

**ANALYSIS-005 evidence:**

- `Begin` and `Apply` wait up to 5 s (`BusyWaitMilliseconds`) for the update gate.
- `EnsureNoCoordinator` is removed. A superseded plan still fails the id and token check (`:132-134`), and the waiting CLI reports "Another update or switch replaced this one".
- The retry loop in `SwitchProcessTests` and the in-process busy test are gone.

**Residual note on ANALYSIS-003 (rare path, not a finding):** The waiting CLI is itself the recorded owner of `pending.json` until the helper's `Apply` rewrites the record. If the helper fails before that point, it writes no outcome. Examples:

- it cannot get the update gate within 5 s;
- the plan has expired;
- it crashes at startup;
- it is an older payload's `Apply` (gate timeout 0) during `use` of a pre-change version while a cleanup pass holds the gate.

In these cases the CLI waits its full 2 minutes and then reports a timeout that points to `update --status`; the transaction itself left the selection unchanged. Under "Scope of robustness" this deserves at most a one-line known limitation.

**Also observed, harmless:** `Cleanup` keeps the original and target named by a stale `pending.json`, for example after a coordinator that could not start. The next transaction overwrites the record, so this is over-retention only.

## Assessment and limitations

- All seven items from [analysis-001.md](analysis-001.md) are resolved in the corrected target. The ANALYSIS-004 decision (automatic cleanup is the only removal) is implemented as specified, with no Retire path left.
- The changes are provider-neutral and keep Claude Code and Codex parity.
- No regression was found in the setup change for legacy-image deletion.
- As the recheck rules require, no new suggestions are raised. The residual timeout path above is noted for the orchestrator's limitation list only.
- **Not performed:** build, test and format runs (DEV-002 recorded them); field-acceptance and installed checks (task 8.3). Nothing touched the real installation, the default data directory, `~/.claude`, `~/.codex`, the tray or any session.
- **Unexpected writes:** none. The client refused the report write, so the text is returned inline. The identity is identical before and after.
