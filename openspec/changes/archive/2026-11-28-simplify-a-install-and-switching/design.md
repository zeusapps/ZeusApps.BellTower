# Design

## Context

See `proposal.md` for the motivation and requirements R1 to R4. The rules every role applies are in `.agents/roles/project-facts.md`, "Scope of robustness" and "Tests". The full inventory this change comes from is in `docs/handoffs/post-0.1.11-handoff.md`, section F (Area 1, item 5.5 and Area 6).

**Current state, at `main` `1c3c499`:**

- **The product update.**
  - `bell-tower update` runs `UpdateTransaction.Stage`: it downloads and verifies the package, moves it to `versions\<v>`, and writes `updates\<id>\plan.json` and `updates\pending.json`.
  - It then starts `versions\<target>\bell-tower.exe __apply-update <plan> <token>`, which runs `UpdateTransaction.Apply`.
  - `Apply` writes the restart marker `updates\restart.json` and stops the tray. It writes `current.json` under the launcher gate, runs `IntegrationRefresh`, and starts the tray with `BELLTOWER_UPDATE_ACTIVATION`. It waits up to 20 s for `updates\tray.json` presence to confirm readiness. On failure it points `current.json` back and restarts the old tray.
  - `TrayHost` refuses to start during the marker window unless the activation variable matches (`CanStartTray`). The hook-start path honors the marker too.
- **The dev install.**
  - `scripts/install-dev.ps1` (1,599 lines) does the same job in PowerShell, and adds snapshots of `state.json` and the identities, coordination record pairs, Rollback and Finalize, and not-ready forensics.
  - It loads product assemblies (for example `UpdateTransaction.Retire`).
  - Its tests are `tests/BellTower.Tests/Scripts/InstallDevScriptTests*.cs` and `InstallDevFunctionHarness.ps1`, about 2,400 lines.
- **Hooks.**
  - Setup (`IngressProvision`) copies the packaged `bell-tower-ingress.exe` to `<data>\integrations\provider-ingress\1\<sha256>\bell-tower-ingress.exe`. The provider hook commands name that path.
  - `IntegrationRefresh` (run by `Apply`) refreshes only the launcher record, the PowerShell module and the VS Code bridge. So after an update the hooks keep the old image until setup is rerun.
- **Packaging.** `scripts/package.ps1 -Dev` writes `<zip>`, `<zip>.sha256` and `<name>.release.json` (`{ contract, archiveHash }`), which is the same data a `ReleaseOffer` holds.

## Goals / Non-Goals

**Goals:**
- One transaction for installing a downloaded release, installing a local package and selecting an installed version.
- Hook commands that never change across versions.
- Removing everything that exists only for rollback transactions, interrupted-switch recovery, mixed-version state sharing or monitoring-state preservation.

**Non-Goals:**
- Changing the launcher, leases, the installation gate, the restart marker, the `__apply-update` helper or the revert-on-failure step. They serve R1 and R2 and stay as they are.
- Reducer, store and identity compatibility code. That belongs to `simplify-b` and `simplify-c`.
- Hook tray start and doctor wording. That belongs to `simplify-d`.

## Decisions

### 1. One transaction, three entry points

All three entry points end in the existing `Apply`, run by the target payload's `__apply-update` helper:

| Command | Staging | Version rule |
| --- | --- | --- |
| `update` | Download, then `Stage` as today | Only newer than the selected stable base version (unchanged) |
| `update --from <zip>` | `Stage` from the local archive. The `ReleaseOffer` is read from `<name>.release.json`, and the checksum from `<zip>.sha256`, both next to the zip. | Any version that is not installed yet. If it's already installed, the error names `use`. |
| `use <version>` | No staging. The plan is written for an installed payload whose contract and file hashes verify. | Any installed version other than the selected one |

The plan record keeps its shape (`Original`, `Target`, `HadTray`, `Owner`). The tray's "Install update" action is unchanged.

There is no retire command: automatic cleanup is the only payload removal (decision 2, user decision of 2026-11-28 on ANALYSIS-004), so the script no longer loads product assemblies. Alternative considered: keep `install-dev.ps1` as a separate engine with fewer steps. Rejected, because two engines drift apart, and the product path is already the one the user relies on for releases.

**Limitation:** `use` targeting a version built before this change runs that version's old `Apply`. That version doesn't replace the stable ingress, so the newer ingress stays in place. Both speak capture-v1, so hooks keep working. Doctor reports the mismatch (decision 5). The release notes give this as a one-line limitation.

### 2. Simplified transaction internals

| Item | Today | After |
| --- | --- | --- |
| Compatibility gates | `CaptureCompatibility.Ensure` in `Stage`, in `Apply`, in revert, in the launcher and in `Program.cs`. `AttachmentHealthCompatibility`. | Removed together with both classes. Every installed version is capture-v1 and health-v1. |
| `ValidateData` | Refuses activation unless `state.json` has `schemaVersion` 1 | Removed. A tray that can't read the state starts empty; the store's own read already handles that. |
| Retained payload contracts | `Stage` validates every payload's `release.json` | Removed |
| `RetainedVersions` | Selected, previous, plus versions named by unfinished update folders | Selected, the newest installed stable release (a payload without the dev marker), and leased (checked by `TryRemovePayload`). A running transaction protects its own original and target through the update gate, so "previous" is not needed. |
| `TryRemovePayload`, `Retire` | Ownership and hash checks, unowned-file refusal, dev-marker rule, test checkpoint; a separate dev-only Retire | Delete when the version is not retained and not leased. `Retire`, the dev-marker branch and the test checkpoint are removed. |
| `EnsureNoCoordinator` | Token, ten-minute expiry, superseded detection, "interrupted update needs inspection" | Refuse while a recorded owner of `pending.json` is alive; otherwise delete the stale `pending.json` and continue. The plan token stays, because it's cheap and stops a stray `__apply-update` invocation. |
| Outcomes | A per-plan `outcome.json` plus a global one ordered by time | One `updates\outcome.json`, written by the running transaction |
| Stale update folders | Kept as recovery material | `Cleanup` deletes `updates\<id>` folders whose plan isn't pending |

### 3. Stable ingress path

**Path.** `<data>\integrations\provider-ingress\bell-tower-ingress.exe`. Setup writes the hook commands for both providers with this path once. Setup's verification through the real provider hook shell is unchanged.

**Swap in `Apply`.** After `current.json` points at the target and before the tray starts:
1. Copy the target payload's `bell-tower-ingress.exe` to `bell-tower-ingress.exe.new` in the same folder.
2. Rename the current file to `bell-tower-ingress.exe.old-<id>`. Windows allows renaming a running image, so a hook running at that moment finishes on the old bytes.
3. Rename `.new` into place.
4. Best effort: delete earlier `.old-*` files. One that is in use is skipped and retried at the next swap.

The swap happens only when the stable file exists, which means setup was applied. A failed swap counts as an activation failure, so the existing revert runs, and the revert swaps the previous version's ingress back.

**Setup migration.** On its next apply, setup rewrites the owned hook entries from the per-hash form to the stable form. That counts as the existing owned-entry update, not as an edited-entry migration. Setup then deletes `<data>\integrations\provider-ingress\1\`. Sessions started before that rerun must be restarted once, and Codex asks once for the changed commands to be trusted. This is the one-time step in the release notes.

**Alternative considered:** keep the per-hash images and have `Apply` rewrite the hook commands. Rejected, because every update would then need re-trusting in Codex (A3).

### 4. The Codex trust probe comes first, with a fallback

The design depends on Codex trusting a hook by its command text and not by the bytes it runs. Task 1.1 settles this before anything else is built:
1. Read the Codex hook trust code at the CI-pinned version (`@openai/codex@0.172.0`, openai/codex sources).
2. Confirm with a probe in a disposable `CODEX_HOME`: apply setup, trust the hooks, swap the file for different bytes, then run a hook through Codex's real runner (the approach `ProviderHookProbe` already uses) and observe whether it runs or is reported untrusted.
3. Record the source reference and the probe result as evidence.

**If trust is keyed on the bytes:** hooks for both providers name the installation's stable launcher instead, with `bell-tower.exe __ingress`, and the launcher runs the selected payload's ingress with stdin and stdout passed through. The cost is one extra process start per hook. The packaged hook benchmark must still meet its target. The launcher is not NativeAOT today, so making it NativeAOT is then part of this change. Claude Code uses the same form, for parity.

### 5. Doctor

`HookIngressImageReporter` is replaced by one fact per provider:
- `current`: the stable ingress's hash equals the selected payload's ingress hash;
- `mismatch`, with the remedy `bell-tower use <selected>` or setup;
- `per-hash (run setup once)`: the hooks still name the old per-hash path.

### 6. Thin `install-dev.ps1`

The script takes these actions:

| Action | What it does |
| --- | --- |
| `Switch` (default) | Takes the newest package under `artifacts\dev-builds\`, or `-Package`. Keeps the existing stale-build refusal (the package commit must equal `HEAD`, and sources must not be newer). Runs `bell-tower update --from <zip>`, waits for a terminal outcome through `update --status`, and prints it. |
| `Use -Version <v>` | Runs `bell-tower use <v>` and waits the same way |

No snapshots, coordination records, test barriers or recovery actions. The target is about 50 to 100 lines.

The `install-dev-build` skill becomes Build, Switch, Verify and Use (returning to the stable release is `use <stable>`), with the safety rules from the spec. Its two copies (`.claude/skills/install-dev-build/SKILL.md` and `.agents/skills/install-dev-build/SKILL.md`) stay identical; the existing parity test checks that.

### 7. Harness and smoke

- **`tools/BellTower.FieldAcceptance`:**
  - Delete `UpgradeWithoutSetupScenario`, `FaultGroupRun` and `Harness/InstallSwitch.cs`, which only `FaultGroupRun` uses.
  - Delete the baseline download in `scripts/field-acceptance.ps1` (`-BaselineTag`, `artifacts/field-acceptance/baseline`) and `tests/BellTower.Tests/FieldAcceptance/FaultInjectionTests.cs`.
  - Move the null-process check into `five-conversations` as one conversation per provider whose first hook carries no agent process. It must reach one session with its waits, as `faults-and-rollback` required.
- **`tools/BellTower.Smoke`,** run by `scripts/update-acceptance.ps1` in CI:
  - Remove the injected readiness failure and its fixed windows. Wait on observable state (presence and outcome) instead.
  - Add the stable-ingress check from the release-readiness spec: previous public release → candidate → setup once → a second candidate package with a higher fixture version, installed with `update --from` and no setup → Claude Code and Codex hooks delivered through the stable ingress, with the settings files unchanged.
  - Stop the trays it started by their exact `--data-dir`. That fixes the teardown race of handoff item B2.

### 8. Tests

Apply the "Tests" rules in `project-facts.md`:
- Delete the tests of removed code: the install-dev script tests and their function harness, `AttachmentHealthCompatibilityTests`, and the parts of `PayloadRetentionTests`, `DistributionTests` and `DevBuildTests` that test removed rules.
- Delete `tests/BellTower.Tests.FakeLauncher` if nothing else uses it.
- New tests, one per behavior:
  - `update --from` stages and activates;
  - `use` selects an older version;
  - a failed readiness check reverts;
  - the swap replaces the stable ingress, and the revert swaps it back;
  - a busy transaction refuses;
  - retention keeps the selected version, the newest installed stable release and leased versions, and removes the rest, including older dev builds;
  - setup writes the stable form for Claude Code and Codex, as one theory over the provider.

## Risks / Trade-offs

- **[Risk] Codex keys trust on the bytes.** → Task 1.1 runs first, and decision 4's launcher fallback keeps the rest of the change valid.
- **[Risk] An antivirus or indexer briefly locks the new ingress file during the swap.** → The swap fails, the transaction reverts, and the outcome names the cause. Running the switch again succeeds. No retry loop is added.
- **[Risk] Switching to a version built before this change leaves the newer ingress at the stable path.** → Both are capture-v1. Doctor reports the mismatch. One-line limitation.
- **[Trade-off] Monitoring state may reset on a switch,** so an open wait may not show until the session's next event. The user accepted this on 2026-11-28.
- **[Trade-off] The one-time setup rerun, plus re-trusting in Codex, after this change ships.** → It's stated in the release notes and in doctor's `per-hash` fact.

## Migration Plan

1. Ship the change in a dev build first, with the user's authorization.
2. The user reruns `bell-tower setup --host-bridge --apply` once, trusts the hooks once in Codex `/hooks`, and restarts the sessions that were already running.
3. From then on, `install-dev.ps1`, `update`, `update --from` and `use` need no setup rerun.

To return to an earlier version, use `bell-tower use <version>`. With a version from before this change, the limitation in decision 1 applies.
