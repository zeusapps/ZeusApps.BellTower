# Design

## Context

See proposal.md. This follows the archived `release-0-2-0` change, scaled down to a patch release. The relevant state:

- `main` has three first-parent merges after `v0.2.0`: the 0.2.0 completion record and archive, `ci-hygiene`, and `fix-clear-inherited-title`. The last two are archived (`2026-12-02-ci-hygiene`, `2026-12-02-fix-clear-inherited-title`).
- `fix-clear-inherited-title` changed product code in identity, native-name sync, hook output, the tray tick and the Codex hook probe. It changed no hook command, ingress path, payload layout, contract or setup step.
- Validate's packaged update acceptance uses the newest published stable release below the built version as its baseline. For 0.2.1 that is 0.2.0, which is signed.
- `docs/releases.md` step 5 names the 0.2.0 notes.

## Goals / Non-Goals

**Goals:**

- Publish 0.2.1 with accurate notes for both clients and the same verification as 0.2.0.

**Non-Goals:**

- No upgrade-window probe (decision 2).
- No product code changes. A defect found during the release is a scope decision for the user.
- `reassert-session-background` is not in this release.

## Decisions

1. **Notes source.** Entries come from the archived `fix-clear-inherited-title` proposal, spec delta, findings ledger (VALIDATE-001, the deferred suggestions that are user-visible limitations) and `docs/session-identity.md`. `ci-hygiene` gets a recorded reason for having no entry: it changes CI and review process only. The notes follow the 0.2.0 layout but are short.
2. **No upgrade-window probe.** 0.2.0 needed one because updating from 0.1.11 left hooks pointing at an old ingress until setup ran again. Since 0.2.0 the hooks name one stable ingress path that every update swaps (docs/releases.md), and this release changes nothing there. The Upgrading section states that no setup rerun is needed, and that sessions stuck under 0.2.0 can be freed with **Use Bell Tower name**.
   - *Alternative:* repeat the probe for symmetry. Rejected: nothing it checks changed.
3. **Reviews.** One light QA review and one light code analysis of the version and docs diff. QA checks each note entry against the archive, the version agreement and the hygiene of committed content. The local release checks are run from `docs/releases.md` step 2, with `update-acceptance.ps1 -BaselineArchive` pointing at the published 0.2.0 ZIP.
4. **Example versions.** Where the skill copies and `UseCommand` show a version to return to, they keep naming 0.2.0 only if the text means "an older installed version". Where they mean "the current stable", they move to 0.2.1. The developer settles each occurrence by its sentence.

## Risks / Trade-offs

- [The deferred Codex question stays open] → It is a known limitation in the notes and stays unverified in the matrix.
- [Validate's update acceptance fails on the release commit for an unrelated reason, as happened with VALIDATE-001] → Record it and stop for the user's decision before the tag.
- [The other session merges `reassert-session-background` before the tag] → The release branch is cut from `main` as it is now. Before merging, check `main` again: if new changes landed, ask the user whether to include them.
