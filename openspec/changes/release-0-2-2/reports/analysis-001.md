# Analysis report: release-0-2-2 / analysis-001

## Review target

- Reviewer / role: ANALYSIS-1 / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code (version not exposed to the subagent) / light docs and config review, read-only / claude-sonnet-5-5 (cost-efficient override allowed by the workflow's model-selection rule)
- Date: 2026-12-20T09:36Z
- Change root / assignment: `openspec/changes/release-0-2-2/` / ANALYSIS-1
- Task and requirement references: tasks 1.1, 1.2, 1.3; design decisions 1, 2, 4; spec delta "Complete 0.2.2 release scope" (`specs/release-readiness/spec.md`)
- Scope and relevant neighboring paths: `Directory.Build.props`, `vscode/package.json`, `.claude/skills/install-dev-build/SKILL.md`, `.agents/skills/install-dev-build/SKILL.md`, `src/BellTower/Cli/UseCommand.cs`, `docs/releases.md`, `docs/compatibility.md`, untracked `docs/release-notes-0.2.2.md`; neighbors `docs/release-notes-0.2.1.md`, `docs/session-identity.md`, `openspec/changes/reassert-session-background/` and `share-state-file-reads/` records
- Baseline commit: e898601 (worktree `D:/Code/ZeusApps.BellTower-release`, branch release-0-2-2)
- Implementation identity (before): `head=e898601 baseline=e898601 files=8 diff=1acac4fa1312 untracked=1/7e05807373aa` (untracked `docs/release-notes-0.2.2.md` SHA-256 `1a3fd693...67e5`)
- Before/after identity: after = `head=e898601 baseline=e898601 files=8 diff=1acac4fa1312 untracked=1/7e05807373aa`. Identical; no mutation.
- Prior reports / rechecked findings: none

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Version declarations (Claude Code and Codex alike; version is client-independent) | `git diff`; `git grep -n "0\.2\.1"` excluding change records, 0.2.1 notes, lock files and specs | `Directory.Build.props:7` and `vscode/package.json:6` read 0.2.2. The only remaining 0.2.1 in tracked non-archive content is a historical sentence in `docs/handoffs/post-0.2.0-handoff.md:23`. | Consistent. Not run: the dev package dry run (assigned to QA-1). |
| Example versions (design decision 4) | Read each changed sentence | Both skill copies, section 4 "Return to the stable release": `-Version 0.2.2` is "current stable", so it moves. `UseCommand.cs:11` "An installed version, for example 0.2.2" is a neutral example. The skill output example `0.1.9001 dev` is a dev-build sample and was rightly left. The two skill copies still match each other (same one-line change). | Consistent with decision 4. |
| Lock files | `git grep` of `[0.2.1, )` | Test and tool `packages.lock.json` project-reference floors still say `[0.2.1, )` (they were already stale at 0.1.9 before 0.2.1, see `reassert-session-background` ANALYSIS-040). | Not a defect: DEV-1 reports locked restore passed, and the locks are not in the declared 1.1 grep scope. No action. |
| Duplication or contradiction with `docs/compatibility.md` / `docs/session-identity.md` | Compared notes entries with the compat row and `session-identity.md:73` | Interval (about 2 minutes), the manual-reset rule, the opt-out (setting or `-NoBackground`), `title-restored` and its managed-launch exception, and the Windows Terminal settings-reload "unverified" all match. The one compat edit (observed on dev 0.2.9003 only for Claude Code in Windows Terminal; Codex and VS Code not yet checked) matches the installed-check record (`reassert-session-background/reports/findings.md`, "Installed check"). The symlink and "dialog not seen live" limitations are notes-only, as design decision 1 says; they do not contradict the docs. | See ANALYSIS-001 for one overstatement. |
| Structure against 0.2.1 notes | Section-by-section comparison | Same four sections, same Upgrading text with 0.2.1 replaced by 0.2.1 as the source version, same Verify the download steps and fingerprint (matches `docs/releases.md:45`), links point at `v0.2.2`. Length 49 lines against 0.2.1's similar size. Each entry and limitation names its client(s). | Fits. |
| Clarity and brevity | Read | Known limitations bullet 3 repeats a rule already stated in What is new (see ANALYSIS-002). | Minor. |
| Performance, architecture, code complexity | Not applicable | Docs and version-string diff only; no product logic changed. | Not performed. |

## Findings

### ANALYSIS-001: Notes imply `title-restored` on exit was observed for Claude Code

- Severity: warning
- Related task / requirement: 1.2 ("No unobserved case is described as shipped"); spec scenario "Behavior awaiting its installed check"
- Locations: `docs/release-notes-0.2.2.md`, Known limitations, first bullet
- Observation: The bullet says reassertion "has not been observed" for Codex and VS Code, "and neither has the `title-restored` log entry on exit". "Neither" reads as if both were observed for Claude Code in Windows Terminal. The installed-check record shows only the OSC 111 reassertion passed. "Exit giving `title-restored`" is still listed as to do for every client and host (`openspec/changes/reassert-session-background/reports/findings.md`, "Installed check": "Still to do: a Codex session, exit giving `title-restored`, ...").
- Proposed improvement and benefit: Split the claim. Say reassertion was observed only for Claude Code in Windows Terminal, and that the `title-restored` entry on exit has not been observed on any client or host (Claude Code and Codex). This keeps the notes honest, and the matrix still agrees because the compat row does not claim it.
- Behavior-preservation risks: none; wording only.
- Evidence type: source observation
- Verification / measurement plan: re-read the bullet against the findings record.
- Relationship: none

### ANALYSIS-002: Limitation bullet repeats the manual-reset rule

- Severity: suggestion
- Related task / requirement: 1.2
- Locations: `docs/release-notes-0.2.2.md`, Known limitations, third bullet ("A manual color reset comes back") against What is new, second bullet
- Observation: The same rule and the same opt-out (setting off, or `-NoBackground`) appear twice. The limitation entry describes intended behavior, not a limitation.
- Proposed improvement and benefit: Delete the third limitation bullet (about 3 lines). This removes one copy of one rule. It would break nothing: the rule stays in What is new, and `docs/session-identity.md:73` and the compat row carry it.
- Behavior-preservation risks: none. A reader skimming only the limitations loses the reminder; the What is new bullet remains.
- Evidence type: source observation
- Verification / measurement plan: none needed.
- Relationship: none

## Re-verification

None (first report).

## Assessment and limitations

Version declarations, example versions and the `releases.md` step 5 pointer are consistent and match design decision 4. The notes follow the 0.2.1 layout and agree with `docs/compatibility.md` and `docs/session-identity.md`, with one wording overstatement (ANALYSIS-001, recommended before commit) and one optional trim (ANALYSIS-002). Not performed: the dev package dry run, the local release checks and link resolution beyond static reading (QA-1 owns them), and any product-code analysis (none changed). No unexpected writes. The orchestrator owns triage.
