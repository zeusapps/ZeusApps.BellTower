# Proposal

## Why

Fifteen changes have been archived since 0.1.11 was published on 2026-11-27. They include a new application window, a rebuilt attention strip, signed releases, native titles for Claude Code and a fix for the 0.1.11 Codex regression ANALYSIS-265. None of this has reached users. The local `main` is 73 commits ahead of `origin/main`, so CI has not run on any of it. CI has also not run since `fix-test-tray-leaks-and-timing` removed the test retry. The pending release notes cover only four of the user-visible changes, and `docs/releases.md` still describes 0.1.11 as the current release.

The release is numbered **0.2.0** (user decision, 2026-12-02), not 0.1.12. The reasons are the restructured tray menu, a breaking change to Codex native names, a required one-time setup step and the first publisher-signed release.

## What Changes

- **Version.** `Directory.Build.props` and `vscode/package.json` go from 0.1.11 to 0.2.0. After the bump, dev builds use the 0.2.9000+ range. The `0.1.11` example version in the `install-dev-build` skill and in the `use` command help is updated where it names "the current stable".
- **Release notes.** `docs/release-notes-next.md` becomes `docs/release-notes-0.2.0.md` with a "What is new since 0.1.11" summary, an upgrade section, known limitations and download verification, following the 0.1.11 notes. These changes have no entry yet and get one, for Claude Code and Codex alike:
  - Signed releases: the first signed release, verifying the `.sig` with openssl, 0.1.11 installing it by hash only, and the new "Check for updates automatically" control.
  - Native session titles: Claude Code titles are written natively and on by default. **BREAKING:** Codex sessions with no change association no longer get the project-directory name.
  - Seen waits stop reminding.
  - OpenSpec change progress on cards and in the strip.
  - Worktree shown before branch.
  - Notification volume level, including `bell-tower volume`.
  - The repair of ANALYSIS-265 and of the plain Claude Code variant ANALYSIS-242.
  - Forks treated as new conversations, and "newest strong work evidence wins" after a branch switch.
  - Removal of the scheduled-task route that started the tray from a hook, and the new doctor capability states.
- **Upgrade window probe.** A user who updates from the 0.1.11 tray keeps hooks that name the 0.1.11 per-hash ingress until they rerun setup. CI's update acceptance always runs the candidate's setup first, so it does not cover this window. A one-time installed probe records whether alerts from both clients still reach the 0.2.0 tray in that window. The upgrade section of the release notes states the result honestly.
- **Release docs.** `docs/releases.md` checklist step 5 points to the 0.2.0 notes. Once 0.2.0 is published, the known limitation "until the first signed release" and the compatibility matrix row for publisher-signed updates move from unverified to verified.
- **Publication.** With the user's authorization, push `main`, get a green Validate run (the first since the retry was removed, using the real 0.1.11 package as the baseline), push tag `v0.2.0`, replace the generated release body with the notes, and verify the published assets independently.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `release-readiness`: The 0.1.11 release scope requirement, where signing was deferred and notes had to say "hash-verified only", is removed and replaced by a 0.2.0 scope requirement. Here signing is in scope and the published signature must be verified. A requirement is added to record and state the behavior between a 0.1.11 tray update and the one-time setup rerun.

## Impact

- Version declarations: `Directory.Build.props`, `vscode/package.json`.
- Docs: `docs/release-notes-0.2.0.md` (renamed from `release-notes-next.md`), `docs/releases.md`, `docs/compatibility.md` (the signed-updates row after publication), `docs/follow-ups.md` (closing items this release settles).
- No product code changes are planned. If the upgrade window probe finds a product defect, fixing it is a scope decision for the user, not part of this change.
- Outward actions: `git push` of `main`, the `v0.2.0` tag and the GitHub release body. Each needs the user's explicit authorization at the time it is taken.
- Both providers: every release note entry and the upgrade window probe cover Claude Code and Codex, including mixed simultaneous sessions where the underlying change verified them.
