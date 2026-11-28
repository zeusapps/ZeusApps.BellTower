# Tasks

Read first: `proposal.md`, `design.md`, the delta specs, and `.agents/roles/project-facts.md` ("Scope of robustness" and "Tests"). Background, if needed: `docs/handoffs/post-0.1.11-handoff.md`, section F. This is change 1 of 4; `simplify-b` to `simplify-d` build on it.

## 1. Codex trust probe (decides decision 4)

- [ ] 1.1 Find out how Codex `@openai/codex@0.172.0` keys hook trust: from the openai/codex sources at that version, and with a probe in a disposable `CODEX_HOME` and disposable data. Apply setup, trust the hooks, replace the ingress file at the same path with different bytes, then run a hook through Codex's real hook runner, the way `ProviderHookProbe` does. Record the source reference and the observed result in `evidence/codex-trust-probe.md`. Verify: the evidence states either "keyed on the command text: stable file path" or "keyed on the bytes: launcher fallback", and the remaining tasks use that branch.

## 2. One switching transaction

- [ ] 2.1 Add `bell-tower update --from <zip>`. It reads the `ReleaseOffer` from `<name>.release.json` and the checksum from `<zip>.sha256` next to the zip, refuses a version that is already installed (the error names `use`), and stages and activates through the existing `Stage` and `Apply`. Verify with a test that a fixture package is installed, selected and reported as `monitoring-restored` (with a tray) or `activated` (without one).
- [ ] 2.2 Add `bell-tower use <version>`. It writes a plan for an installed payload whose contract and file hashes verify, and runs `Apply` through the target's `__apply-update` helper. Verify with tests that it selects an older and a newer installed version and refuses an uninstalled or already selected one.
- [ ] 2.3 Add `bell-tower update --retire <version>`, which calls the existing retire rule. Verify with a test that a dev payload that is not selected, not previous and not leased is removed, and that the other cases are refused with their reasons.
- [ ] 2.4 Simplify the transaction internals as in design decision 2:
  - remove `CaptureCompatibility`, `AttachmentHealthCompatibility` and every call to them (`UpdateTransaction`, `src/BellTower.Launcher/Program.cs`, `src/BellTower/Program.cs`);
  - remove `ValidateData` and the validation of retained payload contracts;
  - narrow `RetainedVersions` and `TryRemovePayload`, and remove `PayloadRemovalTestCheckpoint`;
  - simplify `EnsureNoCoordinator`;
  - keep one `outcome.json`;
  - have `Cleanup` delete stale `updates\<id>` folders.

  Verify with tests:
  - a failed readiness check selects the prior version again and restarts its tray;
  - a second transaction refuses while one runs, and continues after a stale `pending.json`;
  - retention keeps the selected, previous and leased versions and removes the rest.

## 3. Stable ingress path

- [ ] 3.1 Apply the branch chosen in 1.1.
  - **Stable file:** `IngressProvision` targets `<data>\integrations\provider-ingress\bell-tower-ingress.exe`, and the hook command builder writes that path for Claude Code and Codex.
  - **Launcher fallback:** the hooks name the stable launcher with `__ingress`, and the launcher dispatches to the selected payload's ingress with stdin and stdout passed through. Make it NativeAOT if needed to meet the hook benchmark.

  Setup's real-shell verification is unchanged. Verify with a theory over the provider that setup writes the stable form and that its verification delivers a capture.
- [ ] 3.2 Stable-file branch only: in `Apply`, swap the stable ingress after selection and before the tray starts (design decision 3). A failed swap triggers the existing revert, and the revert swaps back. Best-effort cleanup of `.old-*` files. Verify with tests that the file afterwards equals the target payload's ingress, that the revert restores the prior one, and that a swap failure reverts the selection.
- [ ] 3.3 Setup migration: rewriting owned per-hash hook entries to the stable form counts as an owned-entry update, and setup then deletes `<data>\integrations\provider-ingress\1\`. Verify with a test, matched for Claude Code and Codex, that per-hash entries become stable entries, that unrelated hooks are unchanged, and that the folder is gone.
- [ ] 3.4 Replace `HookIngressImageReporter` with the facts of design decision 5 (`current`, `mismatch`, `per-hash (run setup once)`), for each provider. Verify with one theory over the provider and the three states.

## 4. Remove the legacy badge import

- [ ] 4.1 Remove `src/BellTower/Setup/LegacyImport.cs`, `src/BellTower/Cli/ImportCommand.cs`, their registration and their tests. Verify that the build passes and that `bell-tower --help` no longer lists `import`.

## 5. Thin dev install and skill

- [ ] 5.1 Rewrite `scripts/install-dev.ps1` as in design decision 6: `Switch` (default), `Use -Version` and `Retire -Version`, the stale-build refusal kept, and no product-assembly loading. Delete `tests/BellTower.Tests/Scripts/InstallDevScriptTests*.cs` and `InstallDevFunctionHarness.ps1`. Delete `tests/BellTower.Tests.FakeLauncher` if nothing else references it. Add at most one script test, for the stale-build refusal. Verify by running `./scripts/install-dev.ps1 -Action Switch` against a disposable installation and data directory, which installs the package and prints the outcome.
- [ ] 5.2 Rewrite the `install-dev-build` skill in `.claude/skills/install-dev-build/SKILL.md` and `.agents/skills/install-dev-build/SKILL.md` (identical content) around Build, Switch, Verify, Use and Retire, with the safety rules from the `development-builds` spec. Verify with the existing skill-parity test (`InstallDevBuildSkillTests`), updated to the new procedure.

## 6. Harness and smoke

- [ ] 6.1 Field acceptance, as in design decision 7: delete `UpgradeWithoutSetupScenario`, `FaultGroupRun`, `Harness/InstallSwitch.cs`, the baseline download in `scripts/field-acceptance.ps1` and `FaultInjectionTests`. Add the null-process conversation to `five-conversations` for both providers. Verify that `--list` no longer shows the removed scenarios and that the harness unit tests pass. A full harness run is not required in this task (see 8.3).
- [ ] 6.2 `tools/BellTower.Smoke`: remove the injected readiness failure and its fixed windows, add the stable-ingress check from the `release-readiness` spec, and stop started trays by their exact `--data-dir`. Verify with one local run of `./scripts/update-acceptance.ps1` that passes.

## 7. Docs

- [ ] 7.1 Update the docs:
  - `docs/installation.md` and `docs/releases.md`: `update --from`, `use`, the stable ingress, and the one-time setup rerun with Codex re-trust;
  - `docs/development.md`: the dev install;
  - `docs/hook-ingress.md`: the stable path and the swap;
  - `docs/distribution-validation.md`: remove the upgrade and rollback scenarios;
  - `docs/compatibility.md`: the "Hook image after an upgrade or a manual rollback" row;
  - `docs/follow-ups.md`: delete the `recover-unready-dev-operation` entries and the entries for removed scenarios.

  Add a pending release-notes entry with the one-time step and the decision 1 limitation. Verify that the docs name both providers and no longer describe rollback, finalize or per-hash images as current.

## 8. Acceptance

- [ ] 8.1 Run the Release build, the full .NET suite, the VS Code tests, format verification and `openspec validate simplify-a-install-and-switching --strict`, and record the results.
- [ ] 8.2 One QA review and one code-analyzer review of the stable implementation target. Fix blocking findings, and record suggestions as deferred.
- [ ] 8.3 Installed check on the maintainer's machine, with the user's explicit authorization. Record the result, or "Not performed".
  1. Build a dev package and run `./scripts/install-dev.ps1` from a Claude Code session while a Codex session runs.
  2. Run setup once and trust the hooks in Codex.
  3. Install a second dev build with no setup rerun.
  4. Confirm that a permission wait appears and clears in both sessions after the second switch, that the hook settings did not change, and that Codex did not ask for re-trust.
  5. Run `bell-tower use <first dev build>` and confirm that monitoring continues.
