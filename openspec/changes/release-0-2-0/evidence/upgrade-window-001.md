# Upgrade window probe 001

Question: after 0.2.0 is installed over 0.1.11 and before the user reruns setup, do hooks that still run the 0.1.11 ingress reach the 0.2.0 tray, for Claude Code and for Codex?

Script: `evidence/upgrade-window-probe.ps1` (attempt 2 version).

## Result (attempt 2)

| Client | 0.1.11 ingress exit and stdout | Wait in the 0.2.0 tray |
|---|---|---|
| Claude Code | exit 0, stdout `{}` | **Arrived.** Session `claude:probe-claude` live (`verified-live`), one `Permission` wait (operation `permission`), not ended |
| Codex | exit 0, stdout `{}` | **Arrived.** Session `codex:probe-codex` live (`verified-live`), one `Permission` wait (operation `permission`), not ended |

Neither client lost attention. Both waits have confirmation `Provisional`. The 0.2.0 ingress records the same wait with the same confirmation for the same Claude payload (`reason=Permission confirmation=Provisional`), so the old ingress is no worse than the new one here.

Absent until the setup rerun:

- Claude Code native titles. The old ingress prints `{}` for `SessionStart` and `UserPromptSubmit`. The 0.2.0 ingress, with the same payload and a session that has a manual name, prints `hookSpecificOutput.sessionTitle` (value `probe-title | worktree: <name>`) for both events. So a Claude Code session whose hooks still run the old ingress gets no native title.
- Codex: the old ingress output was `{}`, as for any Codex hook. Codex native names are written through its runtime, not through hook output. That was not part of this probe.
- `doctor` reports `hookStart.ingressImage` as `unknown` for both clients in this sandbox, because no setup ran and no hook command exists to inspect. The `per-hash (run setup once)` state was therefore not observed.

## Packages (exact bytes)

| Package | SHA-256 |
|---|---|
| `bell-tower-0.1.11-win-x64.zip` (published, `gh release download v0.1.11`) | `e2fec496ff35ee2f2b5382255dfc5b6bbc746d9849011403e39cd8aff4a137e9`, equal to its `.sha256` |
| `bell-tower-0.2.0-win-x64.zip` (candidate from `scripts/package.ps1`, stable, release worktree; its docs are not final) | `c8a4bbe655adf29884207ce1cd2211c07e162d0539abf0e714902d5ac054275b` |
| 0.1.11 `bell-tower-ingress.exe` (from `versions/0.1.11/` in the ZIP) | `e8bd39deb45b0eaa8427040c5de8fec2354b6a1586e214d1e510eb4b75a8caea` |
| 0.2.0 `bell-tower-ingress.exe` (comparison) | `5d95fb41851e106ad8567038868416753da37f26aee3ee5dce71827f2f9377fa` |

## Method

1. The candidate ZIP was extracted into a sandbox installation. Two sandbox data directories (`data-new`, `data-compare`) each got `config.json` `{"muted":true,"updates":{"enabled":false}}` (key names checked against `AppConfig` and `Json.Options`, the Web profile: camelCase).
2. `bell-tower start --silent --data-dir <sandbox>` started a 0.2.0 tray. The probe waited for its presence file `updates/tray.json`.
3. The 0.1.11 ingress was copied to `<sandbox>/integrations/provider-ingress/1/<hash>/bell-tower-ingress.exe`, the per-hash layout of 0.1.11 hooks. It ran directly, as `--provider claude --data-dir <sandbox>` and `--provider codex --data-dir <sandbox>`, with a `PermissionRequest` payload on stdin (distinct session ids `probe-claude`, `probe-codex`, `tool_use_id` `permission`, `BELLTOWER_ATTACHMENT` set). Each ran under a process named `claude.exe` or `codex.exe` (a copy of `cmd.exe`) that stayed alive, as in `tools/BellTower.Smoke`.
4. `bell-tower list`, `state.json` and `doctor --data-dir` were read. For the title comparison, a second data directory got a Claude session with a manual name, and the same `SessionStart` and `UserPromptSubmit` payloads ran through the old and the 0.2.0 ingress.
5. Cleanup stopped only processes whose command line names a sandbox data directory (`exit` first). No audio played, and the default data directory and user settings were not used.

Limits of this probe (design decision 1): it runs the ingress executable directly. It does not run the provider's hook shell (Git Bash for Claude Code, PowerShell for Codex), and those are unchanged from 0.1.11. It did not run a 0.1.11 setup and did not perform the update itself; the sandbox holds a fresh 0.2.0 installation.

Checks
- Real provider settings (`.claude/settings.json`, `.codex/hooks.json`, `.codex/config.toml` in the user profile): unchanged, by hash before and after the run.
- No scheduled task was created (query after the run shows none). No sandbox process remained.

## Attempt 1 (stopped)

The first approach ran the real 0.1.11 `setup --host-bridge --apply` in a sandbox. It stopped at the isolation precondition:

- The 0.1.11 setup plan registers a per-user Task Scheduler task (`HookStart`), which `--home`, `--data-dir` and environment variables do not redirect.
- With redirected app-data folders its Codex shell probe failed and it wrote nothing ("no settings were changed").
- No task was registered, and real settings files were unchanged. By user decision the 0.1.11 setup step was dropped, which is attempt 2.
