# Proposal

## Why

0.2.1 was published on 2026-12-02. Since then, two product fixes have been merged into `main`, and neither has reached installed users:

- `share-state-file-reads` stops the tray's unhandled-exception dialog ("Access to the path is denied"). The dialog appeared when a Claude Code or Codex status line read a session's presentation snapshot while the tray replaced it. The user hit it on dev 0.2.9003.
- `reassert-session-background` writes a session's background color again about every 2 minutes, so a color reset by something else comes back. Give-backs by the tray are logged as `title-restored`.

Both are merged and validated in CI. Each still has one open task: its installed check, which is a field observation. The user chose to do those checks on the released build instead of on another dev build (user decision, 2026-12-20). This release is numbered **0.2.2**, a patch release.

## What Changes

- **Scope.** Everything on `main` after `v0.2.1`:
  - `share-state-file-reads` (in progress; only installed check 2.2 is open)
  - `reassert-session-background` (in progress; only installed check 3.2 is open, partly observed on dev 0.2.9003)
  - `fix-intermittent-ci-tests` (archived)
  - the .NET SDK 10.0.116 pin

  The last two need no note entry: the CI fix changes tests and adds a test-only budget parameter with the same 3 s default, and the pin changes only the build toolchain. Including two changes that are not archived departs from the 0.2.1 rule ("SHALL NOT include changes still in progress"). Their code is already on `main` and cannot be left out without reverting it. The release notes describe only behavior those changes verified, and anything still unobserved appears as a known limitation.
- **Version.** `Directory.Build.props` and `vscode/package.json` go from 0.2.1 to 0.2.2. The example versions in both `install-dev-build` skill copies and in the `use` command help move from 0.2.1 to 0.2.2 where they mean "the current stable". Dev builds stay in the 0.2.9000+ range.
- **Release notes.** A new `docs/release-notes-0.2.2.md` in the 0.2.1 layout, with entries for Claude Code and Codex:
  - The tray no longer shows an error dialog when a status line or hook reads a session file while the tray rewrites it.
  - A session's background color comes back within about 2 minutes after something resets it.
  - Known limitations:
    - Windows Terminal's settings-reload effect on colors is unverified.
    - A manual color reset comes back while presentation is on.
    - A symlinked state or settings file now makes the write fail.
    - The installed checks are pending at publication.
- **Release docs.** Point `docs/releases.md` checklist step 5 at the 0.2.2 notes.
- **Publication.** With the user's authorization at each step:
  - Push `main` and get a green Validate run. Its packaged update acceptance uses the published 0.2.1 package as the baseline.
  - Push tag `v0.2.2`.
  - Replace the generated release body with the notes.
  - Verify the four published assets independently.
- **Installed checks on the release.** After the user updates to 0.2.2, the installed checks of `share-state-file-reads` (2.2) and `reassert-session-background` (3.2) are done on that build. They are recorded in those changes, which are then archived. This release change does not wait for them.
- No upgrade-window probe: no hook command, ingress path or setup step changes.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `release-readiness`: "Complete 0.2.1 release scope" is replaced by a 0.2.2 scope requirement. It covers everything merged after the `v0.2.1` tag, including merged changes whose only open task is an installed check, with 0.2.1 as the signed baseline.

## Impact

- **Version declarations:** `Directory.Build.props`, `vscode/package.json`, the example version in `.claude/skills/install-dev-build/SKILL.md` and `.agents/skills/install-dev-build/SKILL.md`, and `src/BellTower/Cli/UseCommand.cs`.
- **Docs:** new `docs/release-notes-0.2.2.md`, `docs/releases.md`, and the capability matrix rows in `docs/compatibility.md` if the notes' limitations need matching wording.
- **Code:** no product code changes are planned.
- **Outward actions:** pushing `main`, pushing the `v0.2.2` tag and replacing the GitHub release body. Each needs the user's explicit authorization when it is taken.
