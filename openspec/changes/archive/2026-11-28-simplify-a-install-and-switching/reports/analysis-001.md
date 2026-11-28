> **Saved by the orchestrator (fallback).** Reviewer: code-analyzer subagent for assignment ANALYSIS-001. Client: Claude Code 2.1.332, subagent of the orchestrator session, auto mode. Model: `claude-opus-5-5` (role default). The client refused the reviewer's own write of this file with: "Subagents should return findings as text". The report below is the reviewer's returned text, saved verbatim (only the harness's two-space indentation was removed).

# Analysis report: simplify-a-install-and-switching / ANALYSIS-001

## Review target

- Reviewer / role: code-analyzer subagent (assignment ANALYSIS-001) / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.332, subagent of the orchestrator session, auto mode / `claude-opus-5-5` (role default)
- Date: 2026-11-28T15:07Z
- Change root / assignment: `openspec/changes/simplify-a-install-and-switching` / ANALYSIS-001
- Task and requirement references: tasks 1.1 to 7.1 ([tasks.md](../tasks.md)); [design.md](../design.md) decisions 1 to 8; delta specs under [specs/](../specs/); [evidence/codex-trust-probe.md](../evidence/codex-trust-probe.md); [evidence/implementation-001.md](../evidence/implementation-001.md)
- Scope and relevant neighboring paths: `src/BellTower/Updates/UpdateTransaction.cs`, `src/BellTower/Cli/UpdateCommand.cs`, `src/BellTower/Cli/UseCommand.cs`, `src/BellTower/Setup/StableIngress.cs`, `src/BellTower/Setup/IngressProvision.cs`, `src/BellTower/Setup/SetupPlan.cs`, `src/BellTower/Diagnostics/HookIngressImageReporter.cs`, `src/BellTower/Diagnostics/HookStartReporter.cs`, `src/BellTower.Distribution/*`, `src/BellTower.Launcher/Program.cs`, `src/BellTower/Program.cs`, `scripts/install-dev.ps1`, `scripts/update-acceptance.ps1`, `scripts/field-acceptance.ps1`, `tools/BellTower.Smoke/Program.cs`, `tools/BellTower.FieldAcceptance/**`, both `install-dev-build` skill copies, the new and changed tests. Neighbors read: `src/BellTower/Updates/UpdateDiscovery.cs`, `src/BellTower/Updates/ReleasePackage.cs`, `src/BellTower/Tray/TrayHost.cs`, `src/BellTower.Distribution/InstallationGate.cs`, `docs/development.md`, the `simplify-b` and `simplify-d` task lists.
- Baseline commit: `a9c5556` (branch `simplify-a-install-and-switching`), with the uncommitted implementation
- Implementation identity (before): `./scripts/review-identity.ps1 -Baseline a9c5556 -Paths src tests tools scripts docs .claude/skills .agents/skills vscode .github` printed HEAD `a9c5556cdaa2ce5232efe1de601767cacfad03c9`, a 65-entry manifest (7 untracked, 18 deleted, 40 modified), tracked diff SHA-256 `e4baf60290197ddffbf0558b0f8631337817f036fe9aace331a54541fccefecd`, and summary `head=a9c5556 baseline=a9c5556 files=65 diff=e4baf6029019 untracked=7/811d66e92cc9`. This matches the assignment.
- Before/after identity: after the analysis the same command printed `head=a9c5556 baseline=a9c5556 files=65 diff=e4baf6029019 untracked=7/811d66e92cc9`. It is identical. No file was written: the client refused the report write, and this text was returned inline.
- Prior reports / rechecked findings: none

Source references below point to the reviewed target: `a9c5556` plus the uncommitted tree with diff `e4baf6029019`.

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Leftovers of the removed compatibility gates | Inspection; `Grep` for `Capture`, `AttachmentHealth`, `capture-protocol`, `CaptureProtocol` over `src`, `tools`, `tests`; checked the `simplify-b` and `simplify-d` tasks for scheduled removal | `capture-protocol.json` is still written, but its only reader (`CaptureCompatibility`) was deleted. Capture-v1 checks remain in setup, the contract, the package probe and the smoke. Neither later change schedules their removal. | ANALYSIS-001 |
| Leftovers of rollback, upgrade and mixed versions in the harness | `Grep` for `WithProcessEnvironment`, `HooksLostAcross`, `RequireCandidate`; `git grep` at `a9c5556` for their former callers | Every former caller was in the deleted `FaultGroupRun` and `UpgradeWithoutSetupScenario`. | ANALYSIS-002 |
| Duplication of the "transaction finished" predicate | Inspection of `install-dev.ps1`, `Smoke`, `SwitchProcessTests`; `Grep` for `pending.json` | Three copies read the private `updates/pending.json` path. | ANALYSIS-003 |
| Retention and Retire | Inspection of `Apply`, `Cleanup`, `Retire`, `UpdateDiscovery.RunAsync`; DEV-001 check 5.1 | Automatic cleanup runs at the end of every switch, at tray start and every 15 min, under the same rule as Retire. | ANALYSIS-004 (decision needed) |
| Busy and concurrency mechanisms | Inspection of the gate usage (`InstallationGate` timeout 0) against `EnsureNoCoordinator` and the `Publish` owner | The update gate already excludes a running `Apply`. The pending owner is the short-lived CLI process. | ANALYSIS-005 |
| Staging duplication; performance of the repeated hash | Inspection of `Stage`/`StageUse`; measured the full-payload hash time with `Get-FileHash` over the 28-file, 173 MB payload `artifacts/update-acceptance/run-e22a…/installation/versions/0.1.12` (a disposable smoke artifact) | 3 passes: 218 ms, 143 ms, 148 ms, warm cache | ANALYSIS-006 (the measured cost is small) |
| Tests rules ("Tests" in project facts) | Inspection of the new and changed tests: `SwitchTests`, `SwitchProcessTests`, `PayloadRetentionTests`, `StableIngressSetupTests`, `HookIngressImageReporterTests`, `DistributionTests`, `InstallDevScriptTests` | Provider parity uses theories. One lease-retention duplicate remains. The wall-clock retry loop is covered by ANALYSIS-005. | ANALYSIS-007 |
| New code simplicity: `StableIngress`, `UseCommand`, `UpdateCommand --from/--retire`, `install-dev.ps1`, skill | Inspection; `wc -l`; `diff` of the two skill copies | `StableIngress` is 71 lines, `UseCommand` 22 lines and `install-dev.ps1` 77 lines (target 50 to 100). The skill copies are identical (72 lines). `UseCommand` reuses `UpdateCommand.Launch`. | No further findings beyond ANALYSIS-003 to 006. The remaining duplication is trivial: `IngressProvision.cs:54` creates the directory that `StableIngress.Place` creates again. Not raised. |
| Smoke rewrite | Inspection of `tools/BellTower.Smoke/Program.cs` and `scripts/update-acceptance.ps1`; `validate.yml` baseline step | The injected readiness failure and the fixed windows are gone. Waits are on outcome and presence. Trays are stopped by their exact `--data-dir`. Both providers alternate in `CaptureBurst`. The second package is needed because the CI baseline (the previous public release) has no `update --from`. | `HasFastIngress` is included in ANALYSIS-001 and `WaitForOutcome` in ANALYSIS-003. The extra package build is a CI-time hypothesis only (see the assessment). |
| Claude Code and Codex parity | Inspection | One switching transaction with no provider branch. `HookCommandBuilder` is unchanged for both providers. `HookIngressImageReporter.Evaluate` is one policy parameterized by provider. `StableIngressSetupTests` and `HookIngressImageReporterTests` are theories over the provider. The field-acceptance null-process check loops over `models`. The Codex trust model is grounded in the probe evidence. | No duplicated per-provider policy and no unexplained parity gap found. Covers both clients. |
| Architecture against `docs/development.md` | Inspection of layer use | `StableIngress` sits in `Setup` and is used by `Updates` and `Diagnostics`. `Updates` already depended on `Setup` (`IntegrationRefresh`) at the baseline. | No drift. `docs/development.md:62` is stale; see ANALYSIS-002. |
| Format, build, test | Not run | DEV-001 recorded a passing build, suite (two known load-sensitive failures that pass alone), format verification and `openspec validate`. This analysis is inspection-based and changes no code. | Not run (not needed for an inspection-only analysis; QA-001 owns functional checks) |

## Findings

### ANALYSIS-001: Capture-v1 handshake left behind after the compatibility gates were removed

- Severity: suggestion
- Related task / requirement: 2.4; application-distribution "Integration and data compatibility" ("Activation SHALL NOT require a shared-state or protocol compatibility contract between installed versions")
- Locations:
  - `src/BellTower/Setup/IngressProvision.cs:90` writes `capture-protocol.json`. Its only reader, `CaptureCompatibility.Ensure`, is deleted in this change. `tests/BellTower.Tests/Setup/FastHookSetupTests.cs:109` still asserts on the file, and `docs/hook-ingress.md:65` still describes it.
  - `src/BellTower/Setup/IngressProvision.cs:41-47` refuses setup under a running tray whose presence lacks `Capture == 1`. Every tray writes `Capture: 1` (`src/BellTower/Tray/TrayHost.cs:22`), so this check cannot fire for any installed version.
  - Capture-0 handling, which exists only for producers older than every installed version:
    - `src/BellTower/Setup/IngressProvision.cs:22`;
    - `src/BellTower.Distribution/Installation.cs:88` (requires an ingress only `if Capture == 1`);
    - `src/BellTower.Distribution/ReleaseContract.cs:42` (accepts `Capture` and `AttachmentHealth` 0);
    - `src/BellTower/Updates/ReleasePackage.cs:69`;
    - `tools/BellTower.Smoke/Program.cs:55,223-228` (`HasFastIngress`, which is always true for the 0.1.7 fixture baseline and the published baseline alike).
  - The doc comment at `src/BellTower/Setup/StableIngress.cs:34` says `Replace` "does nothing when … the version ships no ingress". In fact `Installation.Hash(source)` throws for a missing source. The comment describes the capture-0 case.
- Observation: The change removed `CaptureCompatibility` and `AttachmentHealthCompatibility` because "every installed version is capture-v1 and health-v1" (design decision 2). The writes and checks above make up the rest of that handshake and still distinguish capture-0 producers. The developer's limitation 5 defers `capture-protocol.json` to `simplify-b` or `simplify-d`. Neither change's `tasks.md` mentions it, so the deferral is not scheduled anywhere.
- Proposed improvement and benefit:
  - Minimum, in this change: delete the `capture-protocol.json` write, the assertion on it and the doc sentence. The write became dead in this change.
  - Optional, here or as an explicit `simplify-b` task:
    - drop the presence-capture refusal in setup;
    - make `VerifyFiles` and `IngressProvision.Plan` require the ingress unconditionally;
    - delete the smoke's `HasFastIngress`;
    - correct the `StableIngress.Replace` comment.

  The benefit is one fewer data file and no capture-0 branches left after the gate removal.
- Behavior-preservation risks:
  - Keep the writes that older installed versions read. Version 0.1.11 still runs `CaptureCompatibility.Ensure(offer.Contract.Capture, …)` when it stages a package, and its setup reads `TrayPresence.Capture`.
  - So `scripts/package.ps1` must keep `capture = 1; attachmentHealth = 1` in `release.json`, and `TrayHost` should keep writing `Capture: 1`. Remove only the reads and the orphaned file.
  - A missing `capture-protocol.json` is the permissive case for the old `Ensure`, so deleting the file is safe in both directions.
- Evidence type: source observation
- Verification / measurement plan: after removal, `git grep -n "capture-protocol" -- src tests tools` finds only the production-isolation watch list (`tools/BellTower.FieldAcceptance/Isolation/ProductionLocations.cs:28`, which may stay). The build and the setup tests pass.
- Relationship: none (new)

### ANALYSIS-002: Field-acceptance code and docs that served only the deleted upgrade and rollback scenarios

- Severity: suggestion
- Related task / requirement: 6.1; release-readiness "Installed-package acceptance" ("SHALL NOT require an upgrade without a setup rerun from an older baseline, or rollback fault injection")
- Locations:
  - `tools/BellTower.FieldAcceptance/Harness/ProcessEnvironmentSwap.cs` (66 lines) and `Instance.WithProcessEnvironment` (`tools/BellTower.FieldAcceptance/Harness/Instance.cs:187-193`). There are no callers left; at `a9c5556` the only callers were `FaultGroupRun.cs:287` and `UpgradeWithoutSetupScenario.cs:105`. The `ThrowIfForeign()` guards at `Instance.cs:51,111` and `AgentSession.cs:55` can no longer fire.
  - `LaunchKind.HooksLostAcrossUpgrade` and `HooksLostAcrossRollback`, with their documentation, in `tools/BellTower.FieldAcceptance/Harness/ProviderModel.cs:13-17,54-57,228-229`. They are set but never read; the only reader was `FaultGroupRun`.
  - Optional: `ConversationSurfaces.RequireCandidate` (`tools/BellTower.FieldAcceptance/Harness/ConversationSurfaces.cs:87-100`) guards against reading a non-candidate installation, and no remaining scenario creates one.
  - `docs/development.md:62` still describes:
    - "a published baseline";
    - `Instance.WithProcessEnvironment`;
    - reading "0.1.9 state … only through 0.1.9's own commands".
- Observation: The developer's limitation 7 says `ProcessEnvironmentSwap` "stays in use by `Instance` and `AgentSession`". Only its guard calls remain there, and without a caller of `Run` they are dead checks.
- Proposed improvement and benefit:
  - Delete `ProcessEnvironmentSwap.cs`, `WithProcessEnvironment` and the three guard calls.
  - Delete the two `LaunchKind` flags and their documentation.
  - Optionally drop `RequireCandidate`.
  - Update `docs/development.md:62` to the candidate-only harness.

  About 90 lines of harness code go, and the harness description matches what it does.
- Behavior-preservation risks: none for the remaining scenarios. `tests/BellTower.Tests/Testing/ProcessEnvironmentCollection.cs` is used by `PlaceholderAdoptionTests` and `PlaceholderClassificationTests` and must stay.
- Evidence type: source observation
- Verification / measurement plan: the harness builds, `--list` is unchanged, and `git grep -n "WithProcessEnvironment\|HooksLostAcross" -- tools docs` finds nothing.
- Relationship: none (new)

### ANALYSIS-003: The "transaction finished" rule is copied into three consumers that read a private file

- Severity: suggestion
- Related task / requirement: 2.1, 2.2, 5.1, 6.2; application-distribution "Explicit update controls and local status"
- Locations:
  - `scripts/install-dev.ps1:33-46` (`Wait-Outcome`)
  - `tools/BellTower.Smoke/Program.cs:260-272` (`WaitForOutcome`)
  - `tests/BellTower.Tests/Updates/SwitchProcessTests.cs:193-207` (`WaitForOutcome`)
  - `src/BellTower/Updates/UpdateTransaction.cs:15` (private `PendingPath`) and `UpdateTransaction.cs:209-210`
- Observation:
  - Each consumer encodes "the outcome is not `staged` and `updates/pending.json` is absent". Each carries the same explanatory comment: "`activated` alone can still be followed by the tray restart". Each builds the path itself, because `PendingPath` is private.
  - The rule also misses one terminal case. When the revert itself fails, `Apply` writes `failed … Recovery needs attention` (`UpdateTransaction.cs:209-210`) and does not delete `pending.json`. The coordinator then exits, so all three consumers wait until their deadline (120 s in the script) for a transaction that has already ended.
- Proposed improvement and benefit: Give the product one owner for this rule.
  - Preferred: `update --from` and `use` wait for their own plan's terminal outcome. The CLI that staged the plan knows its id. The rule is "`pending.json` no longer holds this plan, or its recorded owner is dead". The CLI then prints the outcome and returns non-zero for `failed` or `rolled-back`.
  - Expose the same rule as `UpdateTransaction.WaitForOutcome(installation, planId, timeout)` for the smoke and the process tests.
  - `install-dev.ps1` then loses `Wait-Outcome`.

  This removes three copies of the rule and the private path, and fixes the stuck wait.
- Behavior-preservation risks:
  - The tray's Install update action and `update` (download) keep their asynchronous behavior unless the same wait is wanted there.
  - Do not move the rule into `update --status` output. During a `use` of an older version, the launcher runs the newly selected older CLI for `--status`, and that CLI does not know a new status line. The waiting CLI is always the version that staged the plan, so the wait works across versions.
  - The spec wording "update --status for the last local outcome" is unaffected.
- Evidence type: source observation
- Verification / measurement plan: one test that a plan whose owner has ended counts as finished. The existing process tests then call the shared wait instead of their own loop.
- Relationship: none (new)

### ANALYSIS-004: Two payload-removal policies, and automatic cleanup works against R1 and R4

- Severity: warning (decision needed, not blocking the implementation as specified)
- Related task / requirement:
  - tasks 2.3, 2.4, 5.1 and 5.2;
  - application-distribution "Safe cleanup and legacy migration";
  - development-builds "Retiring dev payloads";
  - proposal R1 ("several versions are installed side by side, to troubleshoot and to match other machines") and R4.
- Locations:
  - `src/BellTower/Updates/UpdateTransaction.cs:173-175` (`Apply` runs `Cleanup` after every successful switch)
  - `src/BellTower/Updates/UpdateDiscovery.cs:60-67` (the tray runs `Cleanup` at start and every 15 minutes)
  - `UpdateTransaction.cs:217-270` (`Cleanup`, `Retire`, and `TryRemovePayload(…, requireDevMarker)`)
  - `src/BellTower/Cli/UpdateCommand.cs` (`--retire`)
  - `scripts/install-dev.ps1:73-76`
  - `.claude/skills/install-dev-build/SKILL.md` and `.agents/skills/install-dev-build/SKILL.md`, section 5
  - `tests/BellTower.Tests/Updates/PayloadRetentionTests.cs:41-57`
- Observation:
  - Automatic cleanup removes every payload that is not selected, not previous and not leased. It runs at the end of each successful switch and again in the tray.
  - Retire applies the same rule, restricted to dev payloads. So right after any switch the only payloads left are exactly the ones Retire must refuse. Retire finds a candidate only in a short window, after a lease ended and before the next cleanup pass, or on an installation with no tray that has not switched since.
  - The implementation record shows this: DEV-001 check 5.1 says "Retire of the previous version refused with its reason". `SwitchProcessTests.cs:82` notes that "the tray's own cleanup removes versions that are neither selected nor previous".
  - The same rule means a stable payload kept "to match other machines" (R1) disappears after two dev switches unless a running process leases it. Then `use <it>` (R4) is no longer possible without a new `update --from`.
  - This retention rule predates the change. What the change adds is the `update --retire` command, the script action and the skill section that rely on it.
- Proposed improvement and benefit: Keep one removal policy. The user or orchestrator picks one:
  - **A. Keep automatic cleanup and remove Retire.** This deletes:
    - `Retire`;
    - the `requireDevMarker` branch;
    - `update --retire`;
    - the script's `Retire` action;
    - skill section 5;
    - the Retire test;
    - the "Retiring dev payloads" requirement.

    R1 then means "selected, previous and leased".
  - **B. Make Retire the only removal path.** `Cleanup` keeps only its sweep of the `updates\<id>` folders and stops removing payloads. Retire keeps its selected, previous and leased refusals, and drops the dev-marker rule so stable payloads can be retired too. This honors R1 and R4 as written; disk use is then the user's choice.

  Either option removes a duplicated rule and its tests. Option A removes more code; option B matches the stated requirements.
- Behavior-preservation risks:
  - A: dev payloads are reclaimed only by automatic cleanup, as stable ones already are.
  - B: payloads accumulate until retired. `Retire` must still take the lease, and the dev-marker message and the spec scenario "Refuse an unmarked payload" change.
- Evidence type: source observation, plus DEV-001's recorded check 5.1
- Verification / measurement plan:
  - A: `git grep -n "retire" -- src scripts .claude .agents` is empty, and the retention test stays.
  - B: the retention test asserts that cleanup keeps every payload, and the Retire test covers a stable payload.
- Relationship: none (new)

### ANALYSIS-005: Two "busy" mechanisms; the gate's zero timeout turns a cleanup pass into a spurious refusal

- Severity: suggestion
- Related task / requirement: 2.4 ("simplify `EnsureNoCoordinator`"); application-distribution "Concurrent or stale updater"; development-builds "Pending update during dev operation"
- Locations:
  - `src/BellTower/Updates/UpdateTransaction.cs:51,84`: `Stage` and `StageUse` take the update gate with timeout 0.
  - `UpdateTransaction.cs:129`: `Apply` holds the update gate for the whole activation, including the 20 s tray wait and the final `Cleanup`.
  - `UpdateTransaction.cs:97-101`: `Publish` records the CLI process as the owner of `pending.json`.
  - `UpdateTransaction.cs:310-321`: `EnsureNoCoordinator`.
  - `tests/BellTower.Tests/Updates/SwitchProcessTests.cs:181-191`: the CLI call is retried up to 20 times with `Thread.Sleep(250)`.
  - `tests/BellTower.Tests/Updates/SwitchTests.cs:56-77`.
- Observation:
  - While `Apply` runs, a second `update --from` or `use` fails at the gate ("Another installation operation is busy; retry later.") before `EnsureNoCoordinator` runs.
  - Between `Publish` and the moment the helper's `Apply` takes the gate, the recorded owner is the CLI, which exits right after `Launch`. So `EnsureNoCoordinator` treats the record as stale and deletes it.
  - Its live-owner refusal is therefore reachable only in-process (the test calls `StageUse` twice from the test process) or within milliseconds.
  - The gate's zero timeout also makes the tray's periodic `Cleanup` (`UpdateDiscovery.cs:66`) and `Apply`'s final `Cleanup` refuse a user's command outright. `Apply`'s final `Cleanup` runs after `pending.json` is deleted, which is when `install-dev.ps1` already reports success. The process tests work around this with a wall-clock retry loop, which the project's "Tests" rules exclude.
- Proposed improvement and benefit:
  - Let the update gate be the one "a transaction is running" signal.
  - Have `Stage` and `StageUse` wait a short bounded time for it, for example the gate's default, so a cleanup pass delays them instead of refusing.
  - Reduce `EnsureNoCoordinator` to nothing: `Publish` overwrites `pending.json`, and `Apply`'s existing id and token check (`UpdateTransaction.cs:130-132`) still rejects a superseded plan.
  - Delete the retry loop in `SwitchProcessTests` and the in-process busy test. `DistributionTests.MutationAndLaunchGatesCoordinateAcrossThreads` already covers gate exclusion.

  The result is one mechanism, about 12 fewer product lines, and no spurious busy refusal right after a switch.
- Behavior-preservation risks:
  - A command that arrives during `Apply` waits up to the bound and then refuses with the gate's message, instead of refusing at once.
  - The `Publish`-to-`Apply` window stays unprotected, as it is today.
  - Older payloads' `Apply` reads only the plan and `pending.json` by id and token, so it is unaffected.
  - The spec scenario "reports busy without changing the selection" still holds.
- Evidence type: source observation. The spurious refusal is shown by the test's own retry loop and its comment; it was not reproduced separately.
- Verification / measurement plan: `SwitchProcessTests` passes with a single CLI call per step, run once.
- Relationship: interacts with ANALYSIS-003. A wait-for-own-plan rule does not depend on `EnsureNoCoordinator`.

### ANALYSIS-006: `Stage` and `StageUse` repeat the same safety preamble

- Severity: suggestion
- Related task / requirement: 2.1, 2.2
- Locations: `src/BellTower/Updates/UpdateTransaction.cs:48-53` and `80-86`
- Observation:
  - Both entry points repeat the same steps:
    - the reparse check of the data path;
    - the check that the installation and data directories are kept apart;
    - the update gate;
    - `EnsureNoCoordinator`;
    - `Selection()`.

    Both then end in `Publish`. A future change to one safety check has to be made twice.
  - `StageUse` also hashes the whole payload (`:92`), and `Apply` hashes it again (`:139`). This was measured on a disposable 173 MB, 28-file payload: 143 to 218 ms per pass with a warm cache. The repeat is cheap, and task 2.2 asks for the synchronous check, so it should stay.
- Proposed improvement and benefit: Move the preamble into one private helper that returns the gate and the selected version, or fold `StageUse` into the private `Stage` with no archive. About 8 lines go, and the safety checks live in one place.
- Behavior-preservation risks: the order of the checks and their messages must stay the same; the gate must still be held through `Publish`.
- Evidence type: source observation; the hash time is a measured result (warm cache only)
- Verification / measurement plan: the existing `SwitchTests` and `DistributionTests` pass unchanged.
- Relationship: none (new)

### ANALYSIS-007: The lease-retention rule is tested twice

- Severity: suggestion
- Related task / requirement: 2.4 (the "Tests" rules in project facts)
- Locations: `tests/BellTower.Tests/Updates/DistributionTests.cs:33-51` (`StableResolutionPinsPayloadAndLeasesBlockCleanup`) and `tests/BellTower.Tests/Updates/PayloadRetentionTests.cs:14-27`
- Observation: The new `CleanupKeepsSelectedPreviousAndLeasedVersionsAndRemovesTheRest` covers "a leased version survives cleanup, and an unreferenced one is removed". The second half of the older test asserts the same policy again. Its own subject is that `StableExecutable` pins to the launcher.
- Proposed improvement and benefit: keep the `StableExecutable` assertion in `DistributionTests` and drop its lease and cleanup lines. This gives one test per behavior.
- Behavior-preservation risks: none
- Evidence type: source observation
- Verification / measurement plan: the suite passes, and the retention behavior is still asserted once.
- Relationship: none (new)

## Re-verification

None. This is the first analysis round.

## Assessment and limitations

**Against the simplification goal.** The change meets its goal.

- The rollback, finalize, snapshot, coordination-record and interrupted-recovery machinery is gone from the product, the script and the tests: scripts went from 2,298 to 752 lines and tools from 6,899 to 5,204.
- No new code for monitoring-state preservation or mixed-version state sharing was added.
- `StableIngress`, `UseCommand` and the 77-line `install-dev.ps1` are close to minimal.

What is left over:

- the capture-v1 handshake around the removed gates (ANALYSIS-001);
- harness pieces that only the deleted scenarios used (ANALYSIS-002);
- two overlapping mechanisms each for "busy" (ANALYSIS-005) and for payload removal (ANALYSIS-004);
- the "transaction finished" rule copied three times (ANALYSIS-003).

None of them blocks the change as specified.

**Parity.** Claude Code and Codex share one switching path, one hook command builder, one stable path and one doctor policy, all parameterized by provider. The tests are theories. I found no per-provider policy and no unexplained gap. The Codex trust branch is grounded in the probe evidence.

**Decision needed (ANALYSIS-004).** The automatic retention rule (selected, previous, leased) and Retire overlap, and together they limit R1 and R4 to two versions plus leased ones. Choose option A (remove Retire) or option B (remove automatic payload cleanup and make Retire the only removal path).

**Hypotheses, not measured:**

- `scripts/update-acceptance.ps1` now builds a third package (`package.ps1 -FixtureVersion <next patch>`), which adds one full package build to the CI update smoke. It is needed because the CI baseline (the previous public release) has no `update --from`. Measurement plan: compare the step durations in `validate.yml` before and after on one CI run.
- `HookIngressImageReporter.Provider` hashes the 3.6 MB stable file and re-reads the selected contract once per provider on each doctor call. Its cost is expected to be negligible, so it is not raised.

**Notes for other roles (not findings):**

- Rows of `src/BellTower/Diagnostics/CapabilityMatrix.cs` still name the deleted `faults-and-rollback` scenario as their historical installed-harness evidence. The replacement null-process check in `five-conversations` has not run yet (DEV-001 limitation 9). Wording to update when task 8.3 runs.
- The smoke applies setup with the candidate's code before the first update, not after it as the release-readiness scenario's wording orders the steps. QA-001 may want to judge whether that matches the spec.

**Not performed:** build, test and format runs (inspection-only analysis; DEV-001 recorded them, and QA-001 owns functional checks); full field-acceptance and installed checks (task 8.3). Nothing touched the real installation, the default data directory, `~/.claude`, `~/.codex`, the tray or any session. The only measurement read a disposable smoke artifact under `artifacts/`.

**Unexpected writes:** none. The client refused the write of `reports/analysis-001.md`, so this report is returned inline for the orchestrator to save verbatim. The review identity is identical before and after.
