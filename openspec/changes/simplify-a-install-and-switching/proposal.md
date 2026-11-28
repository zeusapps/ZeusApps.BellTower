# Proposal

## Why

Bell Tower has one user. Installing and switching versions was built for many users and for surviving every interruption, so it exists twice: once in the product (`bell-tower update`, `UpdateTransaction`) and once in a 1,599-line PowerShell engine (`scripts/install-dev.ps1`) with rollback transactions, monitoring snapshots, coordination records and interrupted-switch recovery. Separately, every release changes the hook command text (it names a per-hash ingress copy), so after each update the hooks stay on the old ingress until setup is rerun by hand, and Codex then asks for the hooks to be trusted again (handoff items A3 and A4). Both are costly to maintain and test, and the user does not need most of it.

This is the first of four ordered simplification changes (`simplify-a` to `simplify-d`). It goes first because the stable ingress path makes the later deletions of old-producer compatibility safe. The user decisions behind it were made on 2026-11-28 and are recorded in `docs/handoffs/post-0.1.11-handoff.md`, section F, and in `.agents/roles/project-facts.md`, "Scope of robustness".

## What Changes

The user's requirements that set the boundary:

- **R1.** Several versions are installed side by side, to troubleshoot and to match other machines.
- **R2.** The user installs or switches versions from inside a running Claude Code session (the `install-dev-build` skill) while other Claude Code and Codex sessions keep running.
- **R3.** Sessions started before a switch keep alerting.
- **R4.** The user can switch to an older installed version.

Monitoring state may reset on a switch. The user's own data (configuration, manual names, pinned colors, setup ownership) must survive a switch in either direction.

The changes:

- **One switching path in the product.**
  - `bell-tower update --from <zip>` installs a local package, such as a dev build.
  - `bell-tower use <version>` selects any installed version, newer or older.
  - Both use the existing update transaction: stop the tray, point the selection at the version, refresh integrations, start the tray, wait until it's ready, and point back if that fails.
- **BREAKING (maintainer tooling): `scripts/install-dev.ps1` becomes a thin wrapper.** It builds or locates the dev package, then calls `update --from`. Its Preflight, Rollback and Finalize actions, monitoring snapshots, coordination records, interrupted-transition recovery, not-ready diagnostics and test barriers are removed. Rollback becomes `use <previous version>`.
- **Stable ingress path.**
  - Setup writes provider hooks that name one fixed ingress file in the data directory.
  - `update` and `use` replace that file with the selected version's ingress.
  - The hook command text never changes, so after an update no setup rerun is needed, nothing in Codex needs re-trusting, and every session, including those started before the switch, uses the current ingress from its next hook.
  - The first task is a probe that confirms Codex keys hook trust on the command text. If it doesn't, the design's fallback applies.
- **Simpler update internals.**
  - Remove the capture-v1 and health-v1 compatibility gates and the `schemaVersion` activation gate.
  - Remove the validation of every retained payload's contract.
  - Retention becomes: the selected version, the previous version, and leased versions.
  - Payload removal no longer checks file ownership or hashes.
  - The coordinator check becomes "an update is already running".
  - One outcome file.
- **BREAKING: remove the legacy badge import** (`bell-tower import`, `LegacyImport`).
- **Harness:**
  - Remove the field-acceptance scenarios `upgrade-without-setup` and `faults-and-rollback`, and the published-baseline download. Their null-process check moves into `five-conversations`.
  - Simplify the CI update smoke (`tools/BellTower.Smoke`). It drops the injected readiness failure and its fixed timing windows, and checks hook delivery through the stable ingress after the switch.
- **The `install-dev-build` skill** (both client copies) is rewritten around Build, Switch, Verify, Use and Retire.
- **Tests:** delete the tests of removed code, and apply the "Tests" rules in `.agents/roles/project-facts.md` to the tests that remain in this area.

Out of scope, for the later changes:
- old-producer and state-format compatibility in the reducer and stores (`simplify-b`);
- identity simplification (`simplify-c`);
- hook tray start, doctor wording, `tools/BellTower.Ingress.Bench`, `ProductionSnapshot` and `RunControl` (`simplify-d`).

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `development-builds`: the dev install uses the product's update path. Rollback, finalize and monitoring snapshots are removed. Retire and the skill are simplified.
- `application-distribution`: adds `update --from` and `use`; version switching in both directions; retention and cleanup rules; no mixed-version state contract; monitoring state may reset on a switch while the user's data is kept.
- `standalone-setup`: provider hooks name a stable ingress path; the legacy badge import is removed.
- `release-readiness`: installed acceptance no longer runs the baseline 0.1.9 upgrade and rollback.

## Impact

- **Code:**
  - `src/BellTower/Updates/*`, `src/BellTower/Cli/UpdateCommand.cs`, a new `use` command, and `src/BellTower.Distribution/*` (the compatibility gates are removed);
  - `src/BellTower.Launcher/Program.cs` and `src/BellTower/Program.cs` (their gate calls);
  - `src/BellTower/Setup/IngressProvision.cs`, `IntegrationRefresh.cs` and the hook command builder;
  - `src/BellTower/Diagnostics/HookIngressImageReporter.cs`;
  - `src/BellTower/Setup/LegacyImport.cs` and `src/BellTower/Cli/ImportCommand.cs`.
- **Scripts and skills:** `scripts/install-dev.ps1`, `scripts/update-acceptance.ps1`, `scripts/field-acceptance.ps1`, `.claude/skills/install-dev-build/SKILL.md` and `.agents/skills/install-dev-build/SKILL.md`.
- **Tools:** `tools/BellTower.Smoke`, plus `tools/BellTower.FieldAcceptance` (scenarios, baseline handling, `InstallSwitch`).
- **Tests:** the install-dev script tests and their function harness, probably `tests/BellTower.Tests.FakeLauncher`, the distribution, retention and compatibility tests, and the field-acceptance fault-injection tests.
- **Docs:** `docs/installation.md`, `docs/releases.md`, `docs/development.md`, `docs/hook-ingress.md`, `docs/distribution-validation.md`, `docs/compatibility.md` and `docs/follow-ups.md` (the `recover-unready-dev-operation` entries are deleted).
- **One-time step for the user after this change ships:**
  - Rerun `setup --host-bridge --apply` once to move the hooks to the stable path, and trust them once in Codex `/hooks`.
  - Restart the sessions that were started before that rerun.
  - The release notes must say this.
- **Both clients:** the switching path is provider-neutral. The stable ingress path applies to Claude Code and Codex hooks alike.
