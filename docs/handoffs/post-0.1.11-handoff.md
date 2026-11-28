# Handoff after the 0.1.11 release

Written 2026-11-27, after 0.1.11 was published and installed. Updated the evening of 2026-11-27: start the next session at "Resume here".

## Resume here (end of 2026-11-27)

### Current work: `fix-null-process-hook-identity` (A1 + A2)

- **Branch:** `fix-null-process-hook-identity`, created from `main`. Not pushed.
  - Committed: the planning (`b187a3f`) and the orchestrator's docs (`6033dac`).
  - **Uncommitted:** the implementation (`src/`, `tests/`, `tools/`, `docs/`) plus the change's reports, evidence, `tasks.md`, design and spec edits, and this handoff edit.
  - The implementation target identity is `./scripts/review-identity.ps1 -Baseline 6033dac -Paths src tests tools docs`, giving `head=6033dac baseline=6033dac files=25 diff=fd20a9bcedde untracked=5/73a7800ea745`. This handoff edit adds one more modified file under `docs/`.
- **Change folder:** `openspec/changes/fix-null-process-hook-identity/`. The ledger, `reports/findings.md`, has the full history and a completion assessment.
- **What it does:**
  - A hook capture that cannot find the agent process becomes a stable per-session placeholder (`<provider>-session-<hash>`), for both providers. It replaces the random GUID or the fail-closed shared identifier.
  - The session reducer upgrades a placeholder-bound session to the later verified direct attachment and keeps its state. That includes a resume whose resume hook misses the process.
  - A Bell Tower Claude Code launch with no visible process keeps its launch identity, as before.
  - A Bell Tower Codex launch gets its launch name, change and palette once, at the upgrade.
- **Status:** 10 of 11 tasks done.
  - Reviews: QA-001/002 and ANALYSIS-001/002, all on the current target. The findings are verified or resolved: ANALYSIS-001 to -003 verified, ANALYSIS-100 resolved by an artifact edit.
  - Deferred suggestions: ANALYSIS-004 to -006 and -101.
  - Build, full suite and format pass. The `faults-and-rollback` harness passed 177/177 on implementation 002, before the one-condition resume fix, which is covered by unit tests and probes.
- **User decisions, recorded in the ledger:**
  - Not tied to a release.
  - A5 (ANALYSIS-100 of the 0.1.11 change: provider home for a hook-started tray) moved out as its own change.
  - Manual-rollback replay (ANALYSIS-002) and the nested-Claude case (ANALYSIS-003) are documented limitations only.
  - Task 6.3 checks the normal path only.

### Next steps, in order

1. **Optional, by the user: rerun setup** so the hooks use the new ingress image. Doctor shows both ingress images `stale`. The fix works without the rerun, because placeholder detection runs in the tray. Restart sessions afterwards, and in Codex re-trust the hooks via `/hooks`.
   `& "$env:LOCALAPPDATA\Programs\ZeusApps.BellTower\bell-tower.exe" setup --host-bridge --apply`
2. **Task 6.3, the installed check (user).** Dev build `0.1.9033 dev 6033dac dirty` is installed and its tray is running. Codex sends no hook at launch, so give each session a first prompt.

   | # | Start | Do | Expect |
   | --- | --- | --- | --- |
   | 1 | `Start-Codex -Name test-codex` | a prompt needing a permission, then answer it | name and launch color shown; wait appears and clears; click-through works |
   | 2 | plain `codex --no-daemon` | same | own color, no launch name; wait appears and clears; click-through works |
   | 3 | plain `codex` (shared daemon) | same | alerts work; no click-through or title/color (existing scope decision) |
   | 4 | exit 1 or 2, then `codex resume` | prompt plus permission | same session continues; the new wait appears and clears (the resume fix) |
   | 5 | plain `claude` alongside | one permission prompt | independent color and wait; no name taken from another session |

   Afterwards, `bell-tower doctor` should show no live session still labeled `placeholder: agent process not yet identified`. Record the result, or "Not performed", in task 6.3 and the ledger.
3. **Close out (orchestrator).**
   - Commit the implementation and the change artifacts on the branch, after a hygiene re-check of anything written after QA-002.
   - Add ANALYSIS-004 to -006 and -101 to `docs/follow-ups.md`.
   - Then archive with the user's authorization, and merge or open a PR as the user decides.
4. **Then F**, the simplification review of the whole codebase (section F below), as its own change.

### Dev build

- **Roll back to 0.1.11** if needed:
  `./scripts/install-dev.ps1 -Action Rollback -OperationManifest artifacts\dev-builds\operations\bell-tower-dev-3a1c3f7180e1473992db5c9f6bb691d1\operation.json`
- `artifacts/` was recreated by the dev package build; it is ignored.

### New process rules (2026-11-27)

- `.agents/roles/project-facts.md`, section "Scope of robustness" (committed in `6033dac`), applies to every role. One user, who restarts sessions after every update and never rolls back. No code for update or rollback survival, old hook images or old record formats; rare paths get a one-line limitation; prefer the simplest fix.
- The Claude Code client still refuses the code analyzer's report writes. The orchestrator saves them verbatim under the fallback header (analysis-001.md, analysis-002.md).
- A weekly usage limit interrupted the reviewers once. They were resumed in their existing agents with the same assignments.

### No background work

No agents or test and harness processes are running. The only Bell Tower process is the installed dev tray.

## Where things stood after the release

- **Released:** [v0.1.11](https://github.com/zeusapps/ZeusApps.BellTower/releases/tag/v0.1.11), published 2026-11-27 11:20 UTC from `main` at `9f05051`.
  - The Release workflow passed its own validation, including update acceptance from the real 0.1.9 package.
  - The ZIP, `.sha256` and `.release.json` are published. The GitHub release body is `docs/release-notes-0.1.11.md`, without its draft title and status line.
- **Independent check of the published files** (separate folder, isolated data):
  - The ZIP's SHA-256 matches the `.sha256` file and the hash in `release.json`.
  - `--version` prints 0.1.11, and `--distribution-info` reports `isDev: false`.
  - `update --check` reports no newer release.
  - The "latest release" API returns v0.1.11.
- **Installed locally:** `bell-tower update` moved the installation from dev 0.1.9032 to 0.1.11 (`current.json`: version 0.1.11, previous 0.1.9032). Monitoring recovered and agent sessions were preserved.
- **Setup rerun:** `setup --host-bridge --apply` was rerun after the upgrade, as the release notes require.
  - Every owned Claude Code and Codex hook now points at the 0.1.11 ingress image `e8bd39de…`, and the Codex shell is PowerShell.
  - Doctor reports both hook images `current` and delivery `delivered`.
- **Git:** on `main`, clean. The release branch `validate-next-release-field-acceptance` is deleted locally and on GitHub. The OpenSpec change is archived at `openspec/changes/archive/2026-11-27-validate-next-release-field-acceptance/`.
- **CI fixes made during the release** (both reviewed by QA and the code analyzer):
  - `44e72b6`: Validate installs a pinned `@openai/codex@0.172.0` for setup's Codex shell-selection check, and runs on pushes to every branch. The probe reports a missing Codex CLI by name.
  - `9f05051`: `scripts/test-with-retry.ps1` re-runs only the failed .NET test methods once, and annotates each flake.
    - It fails without retrying when more than 10 methods fail, when results can't be parsed, or when a run aborted or timed out.
    - It counts a retried test as passed only when the retry actually ran it.
    - Review history: QA-510 and ANALYSIS-510 to -512, then QA-520 and ANALYSIS-520, all verified.

## Still to do by hand (user)

1. Restart open Claude Code and Codex agents so they pick up the new hooks. In Codex, review hook trust with `/hooks`.
2. Reload open VS Code windows to load the refreshed focus bridge, and open new shells to load the refreshed functions.
3. **Delete `artifacts/` (about 11 GB).** It is git-ignored with no tracked files. It holds generated packages, harness runs, dev builds 0.1.9031 and 0.1.9032 with their operation record, the 0.1.9 baseline and logs. All of it is superseded now that 0.1.11 is published and installed. The agent's delete was blocked by the client's safety check, so run `Remove-Item -Recurse -Force D:\Code\ZeusApps.BellTower\artifacts` yourself, or tell the agent to do it.
4. Leave `versions\0.1.9032` in the installation. It is the recorded rollback target, and the tray's automatic cleanup removes it once it is no longer previous.

## Findings and plan

The order is by user impact and by how much each item unblocks later work. Each item names its source and a proposed vehicle. Product changes go through the delegated OpenSpec workflow, with Claude Code and Codex parity by default.

### A. Patch release 0.1.12: product bugs shipped in 0.1.11

| # | Finding | Impact | Plan |
| --- | --- | --- | --- |
| A1 | **ANALYSIS-265**: a Bell Tower-launched Codex conversation whose first hook can't identify the Codex process loses its later events. This is a regression new in 0.1.11. | Codex sessions can silently stop updating. Workaround: restart the conversation. | **Highest priority.** New change, e.g. `fix-null-process-hook-identity`. Reproduce with the field harness `candidate/null-process-ancestry` scenario, fix the identity fallback in the shared resolver, and cover Claude Code and Codex plus a mixed run. Fold in A2, since it's the same area. |
| A2 | **ANALYSIS-242**: a plain Claude Code session whose hooks find no agent process gets a fresh id per hook. Pre-existing since 0.1.9. | Duplicate or flickering sessions. | Same change as A1. One shared rule for a hook with no process identity, for both providers. |
| A3 | **ANALYSIS-5800(b)**: no automatic ingress re-provision on update. After an update the hooks stay on the old image until setup is rerun, which had to be done by hand today. | Every upgrade needs a manual `setup --host-bridge --apply`, and Codex hooks fail under PowerShell until it's rerun. | **Needs a user decision first:** changed Codex hook commands may need trusting again. Options: (a) re-provision automatically on update and tell the user to re-trust; (b) keep manual setup, but have the tray show a clear one-click "finish update" notice. Either way, A4 belongs in the same change. |
| A4 | **ANALYSIS-240**: Codex owned-runtime hooks are lost after a manual rollback following a 0.1.11 setup. | Rare; manual rollback only. Recovery: rerun the older version's setup. | Same change as A3: rollback must restore or keep a compatible hook image. |
| A5 | **ANALYSIS-100**: pass `CODEX_HOME` and `CLAUDE_CONFIG_DIR` to a hook-started tray. | Wrong provider home for users with custom config directories. | Small; fold into A3 or A1, whichever lands first. |

### B. CI and test reliability (no product behavior change; do before or alongside A)

| # | Finding | Plan |
| --- | --- | --- |
| B1 | **Load-sensitive .NET tests.** The CI retry is a stopgap. Seen failing on windows-latest today (each passes alone):<br>• `AudioQueueTests.NativeProbeExceptionReturnsUnknownInsteadOfEscapingDoctor`: the probe's time budget elapses before the fixture throws.<br>• `AudioQueueTests.ResolvedReminderDuringAggregateToneCancelsAggregateSpeech`<br>• `AudioQueueTests.DelayedInactiveScanIsRejectedAsStaleThenFreshScanRecovers`<br>• `AudioQueueTests.NormalAndReminderLikeMixedProviderAggregatesUseSharedPolicy`<br>• `WindowsUserIdleSourceTests.SourceRejectsFutureAndStaleObservationsAndAllowsOnlyOneInFlightProbe`<br>• `CliTests.GeneratedPowerShellHookCommandPreservesUnicodeAndFinishesWithinItsTimeout`<br>• `CodexTransportTests.ASupersedingListenerIsSeenByTheNextOpenAndTheVerifiedConnectionKeepsItsBackend` | Change, e.g. `deterministic-timing-tests`: inject a clock or time-budget seam instead of wall-clock budgets, starting with the AudioQueue group. Done when the suite passes 3 CI runs in a row with no retry annotations, then consider removing the retry. |
| B2 | **Update smoke harness timing**, `tools/BellTower.Smoke/Program.cs`: "Could not inject candidate-readiness failure" (`TimeoutException`, release-branch run 45986087042), and the `RequestExit`-right-after-`start --silent` teardown race at `:210`, which also leaves acceptance trays running. | One change for both. Wait on the observable readiness state instead of a fixed window. Same scope cap as before: one run per check. |
| B3 | **Test trays outliving their workspace** (ANALYSIS-6000, QA-6501, QA-182): four tests start a detached tray and don't reliably stop it. | Shared `TestWorkspace.StopTray` helper that matches only the workspace's exact `--data-dir`, as described in `docs/follow-ups.md`. Today no orphan trays were running. |
| B4 | **CI workflow suggestions** from today's review:<br>• ANALYSIS-501: duplicate push and pull-request runs.<br>• ANALYSIS-502: move the Codex install to just before update acceptance, and consider `--ignore-scripts`.<br>• ANALYSIS-513: add the retried tests to `$GITHUB_STEP_SUMMARY`.<br>• ANALYSIS-514: dead dot-source guard; use per-run results directories.<br>• ANALYSIS-500: `RequireCodex` naming.<br>• Missing-CLI coverage: `SelectCodexShell` has no test seam for a missing CLI, so only the helper is tested. | One small CI-hygiene pass. For ANALYSIS-501, a `concurrency` group must not cancel the tag release's `workflow_call` validation. Test a key that includes the event name, or narrow `push` to `main` plus release branches. |
| B5 | `docs/follow-ups.md` lacks B2's new timeout, the three tests B1 adds (both `AudioQueueTests` scan and mixed-provider ones, `CodexTransportTests`), and B4. | Developer docs edit, light review; can ride with B4. |

### C. Evidence still unverified: keep honest in the capability matrix

These carry forward without action unless a change needs them. Don't count them as passed.

- Live checks 4.1, 4.2 and 6.1 to 6.3 were closed on the maintainer's manual testing with no recorded evidence, and are `unverified` in the matrix.
- Tasks 2.5 to 2.7, 3.1 and 3.2 were descoped from 0.1.11 by the 2026-11-26 release-essentials decision. Pick them up when a change touches title refresh, the bridge or foreground, native adoption, notifications or microphone.
- ANALYSIS-300, fork-time identity parity, is an open, unverified gap.
- The Codex explicit native-name provenance gap.
- Distinct colors: managed sessions and the VS Code host were not exercised.
- The harness's known limitations are in the archived change's `evidence/implementation-012.md`.

### D. Later-release changes already open

| Change | State | Note |
| --- | --- | --- |
| `verify-signed-releases-and-update-policy` | planned, 0 of 15 tasks | Publisher signing, deferred 2026-11-22. 0.1.11 notes say updates are SHA-256-verified only. Natural home for update trust if A3 picks automatic re-provision. |
| `verify-codex-repository-subagents` | planned, 0 of 6 tasks | Native Codex role checks and mixed-client hand-off. |
| `sync-native-session-titles` | research README only, no proposal | Native title writes for both providers. Claude needs the Agent SDK and a bundled Node runtime. |

### E. Older deferred suggestions

These live in `docs/follow-ups.md` under `bound-ended-session-state`, `recover-unready-dev-operation`, `adopt-native-sessions-from-hooks` and `distinct-session-colors`. Leave them as they are, and reconsider each one only when a change touches that code.

### F. Simplification review of the whole codebase (separate change)

The user asked for this on 2026-11-27. It applies the new "Scope of robustness" rule in `.agents/roles/project-facts.md`: one user, who restarts agent sessions after every update, never rolls back, and wants the simplest fix.

1. **Inventory.** A code-analyzer pass over the whole codebase (`src/`, `tests/`, `tools/`, `scripts/`, `vscode/`). It lists code that exists only for:
   - open sessions surviving an update or rollback;
   - old hook or ingress images, and older producer or consumer protocol versions;
   - older record formats and migrations;
   - edge cases the user never hits.

   For each candidate it gives what the code does, its size, and what would break if it were removed.

   Expected hotspots, a hypothesis to check rather than a finding:
   - the identity and adoption path (`NativeAdoption`, `AttachmentStore.Adopt`, evidence merging);
   - the protocol and adapter revision checks for older producers;
   - rollback-related setup and update code;
   - the field-acceptance harness's upgrade and rollback phases.
2. **Decision.** The user picks what to remove from the inventory.
3. **Removal.** One or more OpenSpec changes, reviewed as usual and keeping Claude Code and Codex parity.

Start it after `fix-null-process-hook-identity` is done. Its inventory may also shrink A3 and A4 below. Under the new rule, a setup rerun after an update, with sessions restarted, may be enough, and A3/A4 may only need a one-line limitation.

## Housekeeping found while reviewing

- `docs/handoffs/next-release-plan.md` is stale. It still describes 0.1.11 as the next release. Mark it historical, or rewrite it for 0.1.12 from section A.
- The archived ledger's summary table is out of date in places. For example, ANALYSIS-241 to -244 and -260 to -266 still read "open; fix cycle", while its history records them verified, fixed or decided. History is authoritative; the archive is immutable, so note this rather than editing it.

## Decisions needed

1. A3: automatic hook re-provision on update (re-trust needed) or a guided manual step.
2. Whether 0.1.12 is A1, A2 and A5 only (fast patch) or also A3 and A4.
3. B4/ANALYSIS-501: concurrency group, or narrow the push trigger back to `main` plus release branches.
4. Whether to commit this handoff (it is untracked now).

## Suggested order

1. B5 and B4 (small, keep CI honest).
2. A1 + A2 as `fix-null-process-hook-identity`. In progress since 2026-11-27, not tied to a release. A5 was moved out as a separate change about the provider home of each session.
3. F, the simplification review of the whole codebase, as its own change.
4. B1, then B2 and B3.
5. The A3/A4 decision, revisited after F under the new rule.
6. D, as scheduled.
