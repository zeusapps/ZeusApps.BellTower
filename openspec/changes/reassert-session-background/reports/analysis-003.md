# Analysis report: reassert-session-background / ANALYSIS-3 (SDK pin bump 10.0.116, light config-only review)

## Review target

- Reviewer / role: code-analyzer (ANALYSIS-3) / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code (version not exposed to the agent) / subagent, light config-only review / claude-sonnet-5-5
- Date: 2026-12-19 (UTC date; time not recorded)
- Change root / assignment: openspec/changes/reassert-session-background (report location only); the target is an unrelated worktree branch, `bump-dotnet-sdk-10.0.116`, in the sibling worktree `ZeusApps.BellTower-sdk`
- Task and requirement references: none (maintenance pin bump); precedent commit f4dfa4e "Pin .NET SDK 10.0.115"
- Scope and relevant neighboring paths: `global.json`, `docs/compatibility.md`, all `packages.lock.json` files under `src`, `tests`, `tools`; neighbors checked for SDK pins: `.github/workflows/validate.yml`, `scripts/`, `tools/`, `README.md`, `docs/`, `Directory.Build.props`, project files
- Baseline commit: bb0fd68 (main)
- Implementation identity (before): `head=bb0fd68 baseline=bb0fd68 files=9 diff=75382a841c5e untracked=0/e3b0c44298fc` (tracked diff SHA-256 75382a841c5e2b0aef0043e88b9f9cc36b512f02eb5bbdf13445b10a17c1e2d2). Run with `pwsh` 7; Windows PowerShell 5.1 refuses the script (it requires PowerShell 7).
- Before/after identity: after the analysis the summary line is identical (`files=9 diff=75382a841c5e untracked=0/e3b0c44298fc`). No unexpected mutation. `dotnet restore --locked-mode` reported all projects up to date and changed no tracked file (status still 9 modified files).
- Prior reports / rechecked findings: none

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| global.json | `git diff` | `version` 10.0.115 -> 10.0.116; `rollForward: disable` unchanged; nothing else changed | Correct. `dotnet --version` in the worktree reports 10.0.116 and `dotnet --list-sdks` lists 10.0.116, so the exact pin resolves locally. |
| Lock file SDK floors | `git diff -U6` on the four affected locks | Ingress (PublishAot): `Microsoft.NET.ILLink.Tasks` and `Microsoft.DotNet.ILCompiler` Direct 10.0.15 -> 10.0.16 with new content hashes, the `runtime.win-x64.Microsoft.DotNet.ILCompiler` Transitive entry and its dependency edge 10.0.15 -> 10.0.16. Launcher, Protocol and BellTower: `Microsoft.NET.ILLink.Tasks` 10.0.15 -> 10.0.16 (requested range, resolved, hash). | Only SDK-implied floors changed. The four projects have the same change set as precedent f4dfa4e with 15 -> 16 substituted: Ingress 24 lines, the other three 6 lines each. The 10.0.16 hashes agree between Launcher, Protocol and BellTower, and the Ingress ILLink hash differs only because Ingress has a different ILLink dependency block (Direct entry with a dependency on the runtime ILCompiler). No third-party package (System.CommandLine 2.0.13, Tomlyn 2.10.1 and others) changed. |
| Projects covered | `git ls-files '*packages.lock.json'`, Distribution and FakeLauncher locks, csproj list | Distribution and FakeLauncher locks contain only empty framework sections (no packages) and were not touched by the precedent either. | No project that changed with the precedent was missed. The seven files comprise the four above plus three with project-reference version edits (next row). |
| Unrelated drift | `git diff -U0` on tests and tools locks | `tests/BellTower.Tests`, `tools/BellTower.FieldAcceptance`, `tools/BellTower.Smoke`: the only edits are project-reference versions `BellTower.Distribution`, `BellTower.Protocol`, `bell-tower` `[0.1.9, )` -> `[0.2.1, )`. | Not SDK-implied; see ANALYSIS-040. No package version drifted. |
| Other SDK references | `Grep` for `10.0.1xx`, `global-json`, `setup-dotnet`, `dotnet-version`, `global.json`, `sdk` over the worktree, excluding locks and archived changes | `.github/workflows/validate.yml` uses `actions/setup-dotnet` with `global-json-file: global.json` (no literal version). `README.md` line 7 says "the SDK in global.json". `docs/compatibility.md` line 17 is the only live version row (now 10.0.116). `docs/validation.md` line 3 "Validated on 2026-10-21 with .NET SDK 10.0.113" is a dated historical statement. Archived changes cite old SDKs as history. `scripts/`, `tools/` scripts, packaging and install scripts name no SDK version. | Nothing else pins or names the SDK in a way that disagrees. |
| Locked restore | `dotnet restore --locked-mode` in the worktree | "All projects are up-to-date for restore." | Passes, but it hit the existing restore cache and may not have revalidated the lock files. Not a build, per the assignment. CI's own clean `dotnet restore --locked-mode` is the real check. |

## Findings

### ANALYSIS-040: Test and tool lock files also carry project-reference version refreshes unrelated to the SDK

- Severity: suggestion
- Related task / requirement: none (maintenance)
- Locations: `tests/BellTower.Tests/packages.lock.json` lines 109-110 and 121; `tools/BellTower.FieldAcceptance/packages.lock.json` lines 18-19; `tools/BellTower.Smoke/packages.lock.json` lines 18-19 (at the reviewed identity)
- Observation: Three of the seven lock files change only the `BellTower.Distribution`, `BellTower.Protocol` and `bell-tower` project-reference ranges from `[0.1.9, )` to `[0.2.1, )`. `Directory.Build.props` sets `<Version>0.2.1</Version>`, so these locks were stale on main since the 0.2.x release, and the regenerating restore refreshed them. The precedent (f4dfa4e) did not touch them. They are not SDK-implied floors and not package drift. They do match the current project version, so the result is more accurate than main. Main's stale values evidently did not fail CI's `--locked-mode` restore.
- Proposed improvement and benefit: Either keep as is (the files now agree with `Directory.Build.props`, and a later restore would produce the same edit anyway), or move the three files into a separate commit or drop them to keep this bump strictly SDK-only. The commit message should mention them if kept. No code needed.
- Behavior-preservation risks: None for product behavior. Reverting them restores the stale-but-passing state. Keeping them changes only metadata that restore regenerates on every release bump.
- Evidence type: source observation
- Verification / measurement plan: CI `dotnet restore --locked-mode` on the pushed branch (the per-change CI practice already covers this).
- Relationship: none

## Re-verification

Not applicable (first report, no assigned IDs).

## Assessment and limitations

No correctness or safety defects found. The SDK pin and its lock consequences are consistent: `global.json` is 10.0.116 with `rollForward: disable`, the four SDK-driven lock files mirror the precedent with 10.0.15 replaced by 10.0.16 (ILLink and ILCompiler floors, including the runtime ILCompiler transitive entry in Ingress), no third-party dependency changed, and nothing else in the repository names the SDK version in a conflicting way (CI reads `global.json`; `docs/compatibility.md` is updated; `docs/validation.md` is a dated historical note).

Not performed: no build or tests (per assignment). CI availability of SDK 10.0.116 through `actions/setup-dotnet` on `windows-latest` could not be checked statically. With `rollForward: disable`, a not-yet-published SDK fails the Validate job, so the pushed-branch Validate run is the confirmation. 10.0.116 is installed locally. The `docs/compatibility.md` row says "build and tests executed" for 10.0.116; whether that matches what was actually run on this branch is for the orchestrator to confirm.

No writes were made other than this report. Triage and ledger status belong to the orchestrator.
