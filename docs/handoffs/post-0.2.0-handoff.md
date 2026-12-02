# Handoff after the 0.2.0 release

Written 2026-12-02, after v0.2.0 was published and verified.

## Released: 0.2.0

- [v0.2.0](https://github.com/zeusapps/ZeusApps.BellTower/releases/tag/v0.2.0), published 2026-12-02 14:41 UTC. The tag is annotated and points at `main` `4741020`. It is the first publisher-signed release.
- Validate run 46899090995 and Release workflow run 46903865714 both passed. The independent download, hash, signature, `--version`, `--distribution-info`, `update --check` and `releases/latest` checks are in `publication-001.md` in the evidence of the `release-0-2-0` change.
- What shipped: see [release-notes-0.2.0.md](../release-notes-0.2.0.md). The release body is that file.
- The upgrade-window probe (a 0.1.11 ingress against a 0.2.0 tray) is in `upgrade-window-001.md` in the evidence of the `release-0-2-0` change.

## Open follow-ups

- **QA-020 (`release-0-2-0`) and CI load flakes.** `CodexSharedRuntimeServiceTests` asserts before the stand-in's accept thread runs and fails under load, in both directions. Give it the `SpinWait.SpinUntil` wait its sibling test already uses. CI runs the tests once, with no retry, so a flake fails Validate.
- **ANALYSIS-006** (`release-0-2-0`): the probe exercised only the Bell Tower-launched hook shape. Revisit if a plain-session upgrade problem is reported.
- **QA-004** (`release-0-2-0`): `scripts/package.ps1` resolves a relative output directory against the process directory, not the repository.
- **Process proposal:** require a green branch Validate run before merging each change to `main`, instead of finding a CI failure after the merge.
- **Archive:** archive `release-0-2-0` and `fix-strip-anchor-ci` (task 5.2 pushes the post-publication docs first).

## Resume here

1. Check the repository state (`git status`, the branch of the shared main checkout).
2. Pick one follow-up above. A defect in 0.2.0 goes into 0.2.1, a superseding release. A public tag is never moved or deleted.
