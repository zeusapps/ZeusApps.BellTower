<!--
Saved by the orchestrator from the reviewer's returned text (write fallback).
Reviewer: code-analyzer subagent; client: Claude Code 2.1.334; mode: delegated subagent; model: claude-opus-5-5.
Refusal message: "Subagents should return findings as text" (native write of reports/analysis-001.md refused).
-->

# Analysis report: release-0-2-0 / ANALYSIS-R1

## Review target

- Reviewer / role: code-analyzer subagent / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.334 / delegated subagent, light docs-and-config review / claude-opus-5-5
- Date: 2026-12-02T10:41Z
- Change root / assignment: `openspec/changes/release-0-2-0` (worktree on branch `release-0-2-0`) / ANALYSIS-R1
- Task and requirement references: task 3.1 (light review per [design decision 5](../design.md)); [spec delta](../specs/release-readiness/spec.md) "Complete 0.2.0 release scope" and "Upgrade window before the one-time setup rerun"; tasks 1.1-1.5, 2.1-2.3 as implemented
- Scope and relevant neighboring paths: `docs/release-notes-0.2.0.md`, `docs/releases.md`, `docs/compatibility.md`, `docs/follow-ups.md`, `Directory.Build.props`, `vscode/package.json`, both `install-dev-build/SKILL.md` copies, `src/BellTower/Cli/UseCommand.cs`, [evidence/upgrade-window-probe.ps1](../evidence/upgrade-window-probe.ps1), [evidence/upgrade-window-001.md](../evidence/upgrade-window-001.md). Neighbors read for derivation and safety: `.github/workflows/validate.yml`, `.github/workflows/release.yml`, `scripts/package.ps1`, `scripts/update-acceptance.ps1`, `src/BellTower.Distribution/ReleaseContract.cs`, `src/BellTower/Tray/TrayController.cs`, `src/BellTower/Cli/ExitCommand.cs`, `src/BellTower/Setup/StableIngress.cs`, `src/BellTower/IO/ProviderTitleState.cs`, `src/BellTower.Protocol/HookTrayStart.cs` at `v0.1.11`, `src/BellTower/Tray/TrayApplication.cs` at `v0.1.11`
- Baseline commit: `b23d199`
- Implementation identity (before): `./scripts/review-identity.ps1 -Baseline b23d199 -Paths Directory.Build.props vscode/package.json docs .claude/skills/install-dev-build .agents/skills/install-dev-build src/BellTower/Cli/UseCommand.cs openspec/changes/release-0-2-0/evidence`
  - HEAD `b23d199f0d4603bc1b5f8891e46b2f9ed076ee28`; manifest: `?` evidence/upgrade-window-001.md, `?` evidence/upgrade-window-probe.ps1, `A` docs/release-notes-0.2.0.md, `D` docs/release-notes-next.md, `M` both SKILL.md copies, Directory.Build.props, docs/follow-ups.md, docs/releases.md, src/BellTower/Cli/UseCommand.cs, vscode/package.json
  - Tracked diff SHA-256 `04b938031a13479190547f1b2deac3d105dce551fbc3baf5317323f051f8ef15`; untracked `6f6612fe…` (upgrade-window-001.md), `98edc82b…` (upgrade-window-probe.ps1)
  - `Summary: head=b23d199 baseline=b23d199 files=11 diff=04b938031a13 untracked=2/f1306295ae70`
- Before/after identity: after the analysis the same command printed `Summary: head=b23d199 baseline=b23d199 files=11 diff=04b938031a13 untracked=2/f1306295ae70`. Identical; no unexpected mutation.
- Prior reports / rechecked findings: none

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Notes structure | Read `docs/release-notes-0.2.0.md` against design decision 2 and `docs/release-notes-0.1.11.md` | Sections What is new, Upgrading, Known limitations, Verify the download are present; no draft or pending line | Matches the layout |
| Notes internal consistency | Cross-read each section, and the notes against `docs/releases.md` and `docs/compatibility.md`; checked tray items at `v0.1.11` (`git grep` in `src/BellTower/Tray/TrayApplication.cs`) | Line 39 contradicts later sections; table rows 30 and 33 name items 0.1.11 never had; `releases.md:22` names a tray item that no longer exists | ANALYSIS-002, ANALYSIS-003 |
| Notes as a release body | `gh release view v0.1.11 --json body` (read-only); `gh api markdown` render of a relative link | The published 0.1.11 body already carries a relative link; GitHub renders `href="release-signing-key.pub.pem"` unchanged, so on the release page it resolves under `/releases/tag/` | ANALYSIS-001 |
| Upgrade steps for 0.1.11 users, both clients | Followed steps 1-4 literally; listed the candidate ZIP's top-level entries (read-only); read `StableIngress.DeleteLegacyImagesWhenUnused` | Verify step 3 extracts a ZIP that carries `current.json` and `installation.json`; setup deletes the per-hash folder once no owned hook names it | ANALYSIS-004, ANALYSIS-005 |
| Doctor claim in Upgrading step 2 | `git grep "run setup once"` | `src/BellTower/Diagnostics/HookIngressImageReporter.cs:16` defines `per-hash (run setup once)`; the probe could not observe it (stated in the evidence) | Source-backed; no finding |
| Duplication / bloat | Inspection | Short cross-references only ("See Simpler monitoring state") | No concrete defect; not reported |
| Probe safety: writes | Read the script; `git check-ignore` | All writes go under `artifacts/upgrade-probe/` (ignored; `Join-Path` normalizes separators in PowerShell 7.6, checked). Provider settings are only hashed | Safe |
| Probe safety: processes | Read `TrayController.Start` (tray command line carries `--data-dir <root>`), `ExitCommand` ("for this data directory"), `HookTrayStart.MutexName` (per data root) | `exit` and the fallback kill target only sandbox data dirs. The kill matches command lines containing a sandbox data path. Orphaned `ping` children (at most 90 s) are not killed, which is harmless | Safe |
| Probe safety: audio, Task Scheduler, real tray | `start --silent` selects `SilentAudioSink` (`TrayApplication.cs:104`); config `muted`. The 0.1.11 `HookTrayStart.TryStart` returns `TrayRunning` or `NoLauncher` in the sandbox, and its task fallback needs a task recorded in that data root | No audio, no scheduled-task run or registration, no reach to the user's tray | Safe |
| Probe conclusions | Compared each evidence claim with the script lines that produced it | Arrival by `list` (lines 96-97), wait details from `state.json` (line 127), title comparison (lines 113-119) only for Claude; the evidence says Codex titles were not probed | Conclusions follow, with one unstated scope limit (ANALYSIS-006) |
| Version bump derivation | Read `validate.yml` tag step, `release.yml` contract check, `package.ps1` (extension check, dev range), `update-acceptance.ps1`, `ReleaseContract.Effective`; `git grep 0.1.11` outside archives | Tag check, the vscode equality check (`package.ps1:109`), the 0.2.1 second fixture and the 0.2.9001+ dev range all derive from `Directory.Build.props`. The latest-release baseline 0.1.11 < 0.2.0 is downloaded. Remaining `0.1.11` hits are fixtures, history, or post-publication items (`compatibility.md:94`, `releases.md:47`) deferred by design decision 4. No `release-notes-next` reference remains | Nothing missed; no finding |
| Parity | Each note entry and probe step checked for a client statement | Every What-is-new section names both clients or the one affected; the probe runs both clients | No unexplained gap in scope |
| Format / build / tests | Not run | Docs and config target; QA runs builds (assignment) | Not performed by design |

## Findings

### ANALYSIS-001: Relative links break when the notes become the GitHub release body

- Severity: warning
- Related task / requirement: 4.3, 1.2; "Complete 0.2.0 release scope" (first signed publication)
- Locations: `docs/release-notes-0.2.0.md:109` (`compatibility.md`), `:151` (`compatibility.md`), `:158` (`release-signing-key.pub.pem`), `:166` (`releases.md`)
- Observation: task 4.3 replaces the release body with this file. GitHub renders relative links in a release body as-is: `gh api markdown` with the repository context returns `href="release-signing-key.pub.pem"`. On the release page this resolves under `/releases/tag/`, not to the repository file. The public key that Verify step 2 needs, and the fingerprint reference on line 166, are therefore unreachable from the release page. The key is not one of the four release assets. The published 0.1.11 body has the same pattern (its `compatibility.md#…` link), but there the link was not part of a required step.
- Proposed improvement and benefit: use absolute links pinned to the tag, for example `https://github.com/zeusapps/ZeusApps.BellTower/blob/v0.2.0/docs/release-signing-key.pub.pem` (or the raw URL for the key). Optionally, print the fingerprint inline next to the key link. Then the openssl check can be done from the release page alone.
- Behavior-preservation risks: none. The links still work when the file is read in the repository.
- Evidence type: measured result (render API output) plus source observation.
- Verification / measurement plan: after 4.3, open the release page and follow each link once.
- Relationship: none

### ANALYSIS-002: The window section makes statements that are wrong for a 0.1.11 user and contradict later sections

- Severity: warning
- Related task / requirement: 1.2, 1.3; "Complete 0.2.0 release scope"
- Locations: `docs/release-notes-0.2.0.md:39`, `:30`, `:33`; contradicted by `:49`, `:86-88`, `:115-117`, `:123-125`
- Observation: this entry was written against interim `main`, before the other changes existed.
  - Line 39, "Configuration keys, the CLI and stored data are unchanged", now sits in a notes file that adds config keys (`StripOrientation`, the volume level), adds and removes CLI commands (`volume`, `update --from`, `use`; `import` and `event` removed), and resets stored monitoring state.
  - The table's "Former tray menu item" rows list "Check for updates automatically" (line 30) and "Notification volume" (line 33). The 0.1.11 tray had neither (`v0.1.11:src/BellTower/Tray/TrayApplication.cs:83-176` adds Check for updates, Install update, Sessions, Mute, Voice, Title and color native sessions, Suppress voice…, Attention reminders, Notification tone, Test sound and Exit). Both are new in 0.2.0, as lines 13 and 86 say.
- Proposed improvement and benefit: scope line 39 to the move ("Moving these items changes no configuration key, CLI command or stored data"). Drop "Check for updates automatically" from row 30 and drop row 33. The notes then agree with themselves and with what a 0.1.11 user actually had.
- Behavior-preservation risks: none (docs only).
- Evidence type: source observation.
- Verification / measurement plan: reread the section against `v0.1.11` `TrayApplication.cs` menu construction.
- Relationship: none

### ANALYSIS-003: `docs/releases.md` still places the automatic-check control in the tray menu

- Severity: suggestion
- Related task / requirement: 1.5
- Locations: `docs/releases.md:22` ("Turn automatic checks off with the tray item \"Check for updates automatically\""); compare `docs/release-notes-0.2.0.md:13` and `src/BellTower/Tray/Shell/AppWindow.xaml:152`
- Observation: the control is a checkbox on the Updates page. The tray menu has only Open Bell Tower, Update X available, Mute, Test sound and Exit. The line predates this change (it is unchanged from `b23d199`), but the 0.2.0 notes now contradict it.
- Proposed improvement and benefit: change "the tray item" to "the **Check for updates automatically** checkbox on the Updates page". It is one line and could ride with ANALYSIS-002.
- Behavior-preservation risks: none.
- Evidence type: source observation.
- Verification / measurement plan: inspection.
- Relationship: none

### ANALYSIS-004: Upgrading step 1 sends tray updaters through a manual-install extraction

- Severity: suggestion
- Related task / requirement: 1.2; migration plan in [design](../design.md)
- Locations: `docs/release-notes-0.2.0.md:130` (step 1: "Verify the download (see …). Then let the installed tray update"), `:164` (Verify step 3: extract the whole ZIP into, for example, `%LOCALAPPDATA%\Programs\ZeusApps.BellTower`)
- Observation: the candidate ZIP's root holds `bell-tower.exe`, `installation.json` and `current.json`. A tray or `bell-tower update` user who follows step 1 literally extracts the ZIP into the documented example directory, which is likely their live installation. That overwrites the launcher selection outside the update transaction, and then they also run the tray update. The phrasing is inherited from the 0.1.11 notes. It matters more now because Verify is a numbered procedure whose last step is an install.
- Proposed improvement and benefit: in step 1 say "check the hash and signature (Verify the download, steps 1 and 2)". Mark Verify step 3 as "manual install only: into a new or empty directory". Tray updaters then get a non-destructive order.
- Behavior-preservation risks: none.
- Evidence type: source observation (ZIP listing, read-only).
- Verification / measurement plan: inspection.
- Relationship: none

### ANALYSIS-005: The notes do not say that sessions started before the rerun stop alerting after it

- Severity: suggestion
- Related task / requirement: 2.3; "Upgrade window before the one-time setup rerun"
- Locations: `docs/release-notes-0.2.0.md:131-135`; `src/BellTower/Setup/StableIngress.cs:63-78`; `docs/releases.md:7` and `docs/hook-ingress.md` ("sessions started before that rerun need a restart")
- Observation: the rerun deletes `integrations/provider-ingress/1/` once no owned hook names an image. Per the repository docs, sessions started before the rerun keep their old hook commands. Their hooks then run a deleted image, so those sessions are silent until restarted, for Claude Code and Codex alike. The notes say to restart them (step 4) and also "Do the rerun soon after updating", but give no reason. The probe shows the old ingress keeps alerting, so the actual risk sits after the rerun, not before it.
- Proposed improvement and benefit: add to step 4 "their hooks still name the removed per-hash image, so they stay silent until restarted". Replace "Do the rerun soon after updating" with "Rerun when you can restart open sessions; until then the old hooks keep alerting." The user can then pick a moment that loses no attention.
- Behavior-preservation risks: none (docs only).
- Evidence type: source observation plus repository-documented provider behavior. The post-rerun silence was not measured.
- Verification / measurement plan: none required. If wanted, one manual check: after a rerun, an already-running session's next permission request does not appear until restart.
- Relationship: none

### ANALYSIS-006: The probe exercised only the Bell Tower-launched hook shape

- Severity: suggestion
- Related task / requirement: 2.1, 2.2, 2.3
- Locations: [evidence/upgrade-window-probe.ps1](../evidence/upgrade-window-probe.ps1) line 66 (`BELLTOWER_ATTACHMENT` set for every hook); [evidence/upgrade-window-001.md](../evidence/upgrade-window-001.md) Method step 3; `docs/release-notes-0.2.0.md:135`
- Observation: both probe hooks carry `BELLTOWER_ATTACHMENT=fixture-<session>`, which is the smoke's shape (`tools/BellTower.Smoke/Program.cs:234`). A plain `claude` or `codex` session has no such variable, and in 0.1.11 that produces a different capture (a random per-hook identifier, ANALYSIS-242). The delivery conclusion ("the old ingress reaches the tray") does not depend on this. Tray-side handling of 0.1.11-shaped plain captures is covered by `PlaceholderClassificationTests`/`PlaceholderAdoptionTests`. However, neither the evidence nor the notes state that the observed waits come from the launched shape only.
- Proposed improvement and benefit: add one sentence to the evidence's limits naming the shape and the unit tests that cover the plain shape. No rerun is needed. The claim then states exactly what was measured.
- Behavior-preservation risks: none.
- Evidence type: source observation.
- Verification / measurement plan: none. A rerun without the variable is optional and not requested.
- Relationship: none

## Re-verification

None (first round).

## Assessment and limitations

Scope: the light correctness-and-safety review requested in the assignment. Archive cross-checks, builds and tests are QA's and were not duplicated.

- Version bump: complete. Every derived consumer reads `Directory.Build.props`: the validate tag check, the release contract/tag check, the packaging check of `vscode/package.json`, the update-acceptance 0.2.1 fixture, and the dev range. After the bump, dev builds become 0.2.9001+, and `ReleaseContract.Effective` keeps the installed 0.1.906x dev build offered 0.2.0. The leftover `0.1.11` strings are fixtures, history, the field-harness default the orchestrator kept, or post-publication items (design decision 4). The `install-dev-build` example output `0.1.9001 dev …` (SKILL.md:45) is illustrative only.
- Probe safety: it writes only under ignored `artifacts/upgrade-probe/`. It touches only sandbox trays and agent stand-ins, matched by data dir, uses a silent sink plus muted config, performs no setup, and does not register or run a Task Scheduler task. The 0.1.11 ingress's hook-start path cannot reach the user's task or tray from the sandbox root. Its conclusions follow from what it measures, apart from the scope note in ANALYSIS-006. There are minor leftovers in the one-off script (the unused `Quiet` function on line 74 and `$state` on line 102), not reported as findings.
- Two warnings (ANALYSIS-001, ANALYSIS-002) are user-facing correctness defects in the notes with one-line fixes. ANALYSIS-001 should be fixed before task 4.3. Four suggestions are recorded per the severity gate.
- No product code was assessed beyond reading. No measurements beyond the read-only GitHub render and release-body queries. No unexpected writes: the client refused the report write, so nothing was written.
