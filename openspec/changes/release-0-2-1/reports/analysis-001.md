<!--
Saved by the orchestrator verbatim from the reviewer's returned text.
Reviewer: code-analyzer subagent. Client: Claude Code 2.1.334 (subagent). Model: claude-sonnet-5-5 (cost-efficient override for a docs and configuration target).
Refusal: the client refused the analyzer's native write to reports/analysis-001.md ("Subagents should return findings as text"; known client restriction, see docs/agent-workflow.md#known-client-restrictions).
-->

# Analysis report: release-0-2-1 / analysis-001

## Review target

- Reviewer / role: code-analyzer subagent / code-analyzer (light review: docs and configuration target, correctness and safety only)
- Client / version / mode / model (resolved ID): Claude Code (2.1.334 per the orchestrator marker in findings.md, not independently observed) / subagent, read-only analysis / claude-sonnet-5-5. The cost-efficient model was chosen by the orchestrator's override because the target is docs and configuration only.
- Date: 2026-12-02 (UTC)
- Change root / assignment: openspec/changes/release-0-2-1 / analysis-001, tasks 1.1-1.3
- Task and requirement references: tasks 1.1, 1.2, 1.3 in [tasks.md](../tasks.md); spec delta "Complete 0.2.1 release scope" in [spec.md](../specs/release-readiness/spec.md); design decisions 1, 2 and 4 in [design.md](../design.md)
- Scope and relevant neighboring paths: `Directory.Build.props`, `vscode/package.json`, `.claude/skills/install-dev-build/SKILL.md`, `.agents/skills/install-dev-build/SKILL.md`, `src/BellTower/Cli/UseCommand.cs`, `docs/releases.md`, `docs/release-notes-0.2.1.md`. Neighbors read for contradiction checks: `src/BellTower.Protocol/HookOutput.cs`, `src/BellTower/Setup/ProviderHookProbe.cs`, `src/BellTower/Tray/TrayApplication.cs`, `src/BellTower/Diagnostics/CapabilityMatrix.cs`, `docs/session-identity.md`, `docs/release-notes-0.2.0.md`, `scripts/package.ps1`.
- Baseline commit: 933d355
- Implementation identity (before): HEAD 933d355cd47fb44735fa6aa3691a26712081b3bc; 7 files (M .agents/skills/install-dev-build/SKILL.md, M .claude/skills/install-dev-build/SKILL.md, M Directory.Build.props, M docs/releases.md, M src/BellTower/Cli/UseCommand.cs, M vscode/package.json, ? docs/release-notes-0.2.1.md); tracked diff SHA-256 7a94d3193230ec762cd821bfeed8f75bfd7b88b614bb1f611cbc4a766fe710e7; untracked docs/release-notes-0.2.1.md 6f45e5da57bd237c6650462d8de19a2460b4f5f2708f2ebe4dd3981b69dc95d5. Summary: `head=933d355 baseline=933d355 files=7 diff=7a94d3193230 untracked=1/df47b61de8b9`
- Before/after identity: after the analysis the summary line is identical (`head=933d355 baseline=933d355 files=7 diff=7a94d3193230 untracked=1/df47b61de8b9`; diff and untracked hashes unchanged). No mutation of the target.
- Prior reports / rechecked findings: none

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Version bump completeness | `git grep -n -F "0.2.0"` and `git grep -n -F "0.2.1"` over the checkout excluding `openspec/changes/archive`; `git ls-files` for lock and manifest files; grep of `scripts`, `.github`, `vscode` for version literals | Declarations: `Directory.Build.props:7` and `vscode/package.json:6` both 0.2.1. `scripts/package.ps1` reads the version from `Directory.Build.props` and compares it with `vscode/package.json` (line 109), so the two cannot drift silently in a stable package. No other place reads the version. The only version literals in `scripts` are fixture 0.1.7 and 0.1.11. The `packages.lock.json` files carry no product version. `vscode` has no lock file. | Consistent and complete. |
| Remaining 0.2.0 references | Each remaining hit classified | Intentional: `docs/compatibility.md:95` and `CapabilityMatrix.cs:78` (signing shipped in 0.2.0); `docs/follow-ups.md` (resolved in 0.2.0); `docs/handoffs/post-0.2.0-handoff.md` (history); `docs/release-notes-0.2.0.md` (immutable notes); `docs/releases.md:63` (0.2.0 first signed release, still true); `openspec/specs/release-readiness/spec.md` (the main-spec requirement the change replaces at archive, not at apply). Test fixtures `SettingsViewModelTests.cs:176-182` and `TrayMenuTests.cs:20-23` use "0.2.0" as an opaque offered-version string. The production version comes from the assembly informational version (`ApplicationInfo.cs:10`, `CliTests.cs:126`), so they do not depend on `Directory.Build.props`. | Nothing that should have moved, apart from the timing note in ANALYSIS-001. |
| Dev range base | `./scripts/package.ps1 -Dev -PlanOnly -TargetInstallation <nonexistent temp path>` (read-only, no build, default installation not read). A first call without `-TargetInstallation` and with an out-of-range `-OutputDirectory` was rejected by the script's own guard and did nothing. | Output: `version 0.2.9003`, `informationalVersion 0.2.9003-dev+933d355.dirty`, `build.baseVersion 0.2.1`, output folder `artifacts/dev-builds`. 0.2.9003 follows the existing 0.2.9001 and 0.2.9002 folders there. | Passed: a 0.2.9xxx number with base 0.2.1, as task 1.1 asks. A real run could pick a higher number if the default installation holds more 0.2.9xxx versions. |
| Example versions, design decision 4 | Read both skill copies, `UseCommand.cs` and the surrounding sentences | `UseCommand.cs:11` ("for example 0.2.1") names an installed version generically. The skill copies (line 55, `Use -Version 0.2.1`) sit under "Return to the stable release", so the current stable is meant. The two skill copies have the identical diff (same blob e8d202f). | Consistent with decision 4; see ANALYSIS-001 for timing. |
| Notes vs code: one-second wait | Read `HookOutput.cs` (`ClearWait` = 1 s, `ClearPoll` = 100 ms, only for `SessionStart` source `clear`, provider `claude`) and `TrayApplication.cs` (`nextOverview = now` for a newly seen session) | Notes: "within about a second"; "A busy tray, a stopped tray or paused native-name sync can miss the one-second window. The title then lands at your next prompt." Code returns the neutral output after the bounded wait, and the title is delivered at the next prompt. Matches `docs/session-identity.md`. The wait is Claude-only and the notes say so. | No contradiction. |
| Notes vs code: branch-name fallback | Notes bullet against `docs/session-identity.md` lines 79-80 and `CapabilityMatrix.cs` | Notes: the carried-over name is replaced by the new conversation's name, or by "the branch name (or the other fallback), written once". The docs say a directory, branch or ticket fallback is never written, except the single fallback that replaces a carried-over name. | No contradiction. |
| Notes vs code: Codex-only hook probe | Read the `ProviderHookProbe.cs` diff and structure | The added catches (`ObjectDisposedException`, `IOException`) are in the listener teardown of the Codex verification path (`VerifyCodex`). The Claude path verifies through Bash (lines 101-117) and has no local endpoint. Notes: "For Codex (the probe is Codex-only)" and "Claude Code setup is not affected". | No contradiction. |
| Notes vs code and archive: other claims | Read the archived `fix-clear-inherited-title` findings and the capability matrix | "Live acceptance on a development build passed" matches the ledger (Claude passed on the second round, after task 3.4 added the bounded wait). The Codex carry-over limitation matches the `Unverified` Codex row in `CapabilityMatrix.cs`. "Use Bell Tower name" exists (`NativeNamePolicy.cs:114`, matrix rows). "Changes no contract, hook command, ingress path or setup step" holds: the `src` diff since `v0.2.0` touches no setup or hook-command builder, only the ingress output (`HookOutput`), delivered by the stable ingress swap. `ci-hygiene` has no entry, and design decision 1 records why. | No contradiction. The notes mention no in-progress change (`reassert-session-background` is absent), as the spec requires. |
| Links and verify section | Read `docs/releases.md:95` and the notes | `release-notes-0.2.1.md` sits next to `releases.md`, so the relative link resolves. The notes use absolute GitHub links at `v0.2.1`, valid after the tag is pushed. The key fingerprint equals the one in the 0.2.0 notes. Asset names use 0.2.1. All four sections exist. | Passed. The `v0.2.1` tag links only resolve after publication. |
| Safety and hygiene | Read the new notes for secrets or personal data | Only the placeholder `%LOCALAPPDATA%` and public repository URLs. No user names, machine names or home paths. The only code change in the target is one description string. | Passed. |
| Simplification | Checked the target for duplicates and leftovers | The two skill copies are intentional parity copies. Nothing to remove. | No findings. |
| Not performed | n/a | No build, test, format or package creation (assignment: no build in the main checkout; light scope). Live claims in the notes rest on the archived ledger and were not rerun. The stable-package version check at `package.ps1:109` runs only in a real build. | Not performed by design. |

## Findings

### ANALYSIS-001: The skill example names a version that is not installed until the release is published

- Severity: suggestion
- Related task / requirement: task 1.1, design decision 4
- Locations: `.claude/skills/install-dev-build/SKILL.md:55` and `.agents/skills/install-dev-build/SKILL.md:55` (`./scripts/install-dev.ps1 -Action Use -Version 0.2.1`), reviewed at 933d355 plus the working-tree change
- Observation: Under "Return to the stable release", the command now names 0.2.1. Until `v0.2.1` is published and installed, the installed stable release is 0.2.0, so the command copied literally would fail on a machine that has only 0.2.0. The sentence means "the current stable", so decision 4 requires 0.2.1 once the release exists. Step 3 of the skill already says to note the installed stable with `update --status` and use that as the version to return to, so the example is only illustrative.
- Proposed improvement and benefit: None required. This is a timing note: the text is right at publication, and merging to `main` before the tag is pushed leaves it briefly ahead of the installed state. Accept as is.
- Behavior-preservation risks: none; changing it would diverge from the proposal's own rule.
- Evidence type: source observation
- Verification / measurement plan: none
- Relationship: none

No other findings. There are no critical or warning findings.

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| none | n/a | n/a | n/a |

## Assessment and limitations

The version bump is complete and consistent: both declarations read 0.2.1, no other file reads the version, and every remaining 0.2.0 is intentional. The dev package plan reports base 0.2.1 and a 0.2.9xxx number (0.2.9003 with an isolated target installation). The notes agree with the code on the one-second wait (Claude only, bounded, falls back to the next prompt), the fallback-name rule and the Codex-only hook probe. Links resolve, except the `v0.2.1` tag links that only work after publication, as planned. Target identity before and after the analysis is identical. No writes were made other than the attempted report; no build, test, install, profile or data-directory access was done. `-PlanOnly` ran with a nonexistent installation path, so the default installation was not read. Live behavior claims in the notes rest on the archived ledger and were not rechecked. The orchestrator owns triage and the ledger.
