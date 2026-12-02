# Proposal

## Why

0.2.0 was published on 2026-12-02. Since then, `fix-clear-inherited-title` has been archived. It fixes a visible annoyance: after `/clear`, a session kept the previous conversation's title, and that title outranked all later work. It also fixes an intermittent setup failure: the Codex hook probe could crash when its endpoint stopped while a response was still being written (VALIDATE-001). Neither fix has reached users. The only other change since the tag, `ci-hygiene`, changes CI and review process only.

The release is numbered **0.2.1**, a patch release. It changes no contract, layout, hook command or setup step. `reassert-session-background` is still in progress in another session and is not part of this release (user decision, 2026-12-02). It goes into a later release.

## What Changes

- **Version.** `Directory.Build.props` and `vscode/package.json` go from 0.2.0 to 0.2.1. The example version in the `install-dev-build` skill copies and in the `use` command help stays 0.2.0 only where it names a version to return to that is still valid. It names 0.2.1 where it means "the current stable". Dev builds stay in the 0.2.9000+ range.
- **Release notes.** A new `docs/release-notes-0.2.1.md`, in the 0.2.0 layout (What is new, Upgrading, Known limitations, Verify the download), with entries for Claude Code and Codex:
  - Cleared conversations no longer keep the old title as a user rename. The name follows new work, and the stale title is replaced right after `/clear`, by the branch name when there is no work yet.
  - **Use Bell Tower name** frees sessions that got stuck under 0.2.0.
  - Setup no longer fails intermittently in the Codex hook probe.
  - Known limitations: renaming a cleared conversation to exactly the old title is ignored; a busy tray can miss the one-second window, and the title then lands at the next prompt; Codex carry-over on `/clear` or `/new` is unverified.
- **Release docs.** `docs/releases.md` checklist step 5 points to the 0.2.1 notes.
- **Publication.** With the user's authorization at each step: push `main` and get a green Validate run, whose packaged update acceptance uses the published 0.2.0 package as baseline. Then push tag `v0.2.1`, replace the generated release body with the notes, and verify the four published assets independently.
- No upgrade-window probe is needed. Unlike 0.2.0, this release changes no hook command, ingress path or setup step, so an update from 0.2.0 needs no setup rerun.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `release-readiness`: the "Complete 0.2.0 release scope" requirement is replaced by a 0.2.1 scope requirement. The 0.2.1 requirement is the same rule applied to the changes archived after the `v0.2.0` tag, with 0.2.0 as the signed baseline.

## Impact

- Version declarations: `Directory.Build.props`, `vscode/package.json`; the example version in `.claude/skills/install-dev-build/SKILL.md`, `.agents/skills/install-dev-build/SKILL.md` and `src/BellTower/Cli/UseCommand.cs` where it names the current stable.
- Docs: new `docs/release-notes-0.2.1.md`, and `docs/releases.md`.
- No product code changes are planned.
- Outward actions: the push of `main`, the `v0.2.1` tag and the GitHub release body. Each needs the user's explicit authorization when it is taken.
