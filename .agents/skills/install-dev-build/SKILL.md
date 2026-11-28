---
name: install-dev-build
description: Build, install, verify and switch between local Bell Tower development builds on the maintainer's versioned installation. Use when the user asks to install, try, test, go back from the current dev build, or says "install-dev-build". Installing needs the user's explicit authorization.
---

# Install a Bell Tower development build

Maintainer operations for trying an unreleased build on the real versioned installation, with a way back. This skill is operations guidance only. It does not replace the repository's delegated OpenSpec workflow: code changes still go through that workflow. It works the same from Claude Code and from Codex.

Run everything from the repository root in PowerShell 7. The defaults are the per-user installation (`%LOCALAPPDATA%\Programs\ZeusApps.BellTower`) and data directory (`%LOCALAPPDATA%\ZeusApps.BellTower`).

A dev build is installed by the product's own update commands, so it goes through the same transaction as a release: the package is verified, placed next to the existing versions, selected, and the tray is restarted on it. If the new tray does not become ready, the transaction selects the previous version again by itself. There is no separate rollback or finalize step.

## Rules that always apply

1. **Explicit authorization.** Build is safe whenever asked. Switch and Use change the maintainer's installation, so run them only after the user clearly says so for this operation. Earlier approval for a different build or action does not carry over.
2. **Never stop agent sessions.** The transaction stops only the Bell Tower tray and starts it again from the stable launcher. Do not stop terminals, Claude Code or Codex processes, VS Code or provider runtimes, and do not stop the tray any other way.
3. **No integration changes.** Never edit `~/.claude` or `~/.codex`. Run `bell-tower setup ... --apply` only when the user asks for it separately. A `setup --desktop` preview without `--apply` is fine.
4. **No hand edits.** Do not edit files under `versions\`, the launcher or the stable ingress by hand. Pass `-AllowStaleBuild` only when the user asks for it.
5. **Report honestly.** State what ran, which version is selected now, whether the tray restarted, and which stable release to return to with `Use`. Say plainly if a step failed or was skipped, and do not call a failed switch done.

## 1. Build

```powershell
dotnet build -c Release
./scripts/package.ps1 -Dev
```

`package.ps1 -Dev` picks the next free dev number (`MAJOR.MINOR.9001` and up), finds the build tools itself, and writes `artifacts\dev-builds\bell-tower-<version>-win-x64.zip` with its `.sha256` and `.release.json`. It prints `Packaged <path>`. If a tool is missing, the message names it; install it rather than looking for a fallback.

## 2. Switch (needs authorization)

Note the stable release that is installed: `& $launcher update --status`. That is the version to return to.

```powershell
./scripts/install-dev.ps1 -Action Switch
```

It uses the newest package under `artifacts\dev-builds\` (or `-Package <zip>`), refuses a build whose commit is not `HEAD` or whose sources are newer than the package, runs `bell-tower update --from <zip>`, which waits for the transaction and prints its outcome. `monitoring-restored` (tray was running) or `activated` (no tray) means success. `failed` or `rolled-back` means the previous version is selected again; report the message.

## 3. Verify

```powershell
$launcher = "$env:LOCALAPPDATA\Programs\ZeusApps.BellTower\bell-tower.exe"
& $launcher --version          # 0.1.9001 dev b74a12b (2026-10-24 21:30 UTC)
& $launcher update --status    # Running ... dev ...; selected ... dev ...
& $launcher doctor             # the hooks report `current` for Claude Code and for Codex
```

The tray tooltip and the Sessions window title show the same dev label. Hooks of Claude Code and Codex sessions that were already running use the new version's ingress from their next event; monitoring state may start empty and refill from the next hooks. A stable release is still offered: `& $launcher update --check`.

## 4. Return to the stable release or select another version (needs authorization)

```powershell
./scripts/install-dev.ps1 -Action Use -Version 0.1.11
```

Selects any installed version, newer or older, through the same transaction. This is how to go back to the stable release after trying a dev build. The tray's automatic cleanup is the only thing that removes payloads: it keeps the selected version, the newest installed stable release and versions a running process uses, so older dev builds disappear by themselves and the stable release stays available for `Use`. Your configuration, manual names, pinned colors and setup ownership are kept in both directions.

## Where things are

- Packages: `artifacts\dev-builds\`.
- Procedure details: `docs/development.md` ("Development builds") and `docs/releases.md`.
- Claude Code (`.claude/skills/`) and Codex (`.agents/skills/`) carry this identical file.
