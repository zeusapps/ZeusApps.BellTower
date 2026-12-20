# Design

## Context

See proposal.md. This follows the archived `release-0-2-1` change. The relevant state:

- **`main` since `v0.2.1`:**
  - `release-0-2-1` completion records and its archive.
  - `fix-intermittent-ci-tests`, archived. Its only product-code edit is an optional caller-budget constructor parameter in `CodexNameService` and `CodexPermissionPump`, which defaults to the existing 3 s.
  - The SDK 10.0.116 pin.
  - `reassert-session-background` and `share-state-file-reads`, both merged with green Validate runs and not archived.
- **Unpushed commits:** local `main` (`e898601`) is ahead of `origin/main`. The release push carries those commits.
- **Open tasks of the two unarchived changes:**
  - `reassert-session-background` 3.2: Windows Terminal with an adopted Claude Code session is observed. Still to do are Codex, exit giving `title-restored`, an unchanged Windows Terminal settings save, and VS Code.
  - `share-state-file-reads` 2.2: a 10-minute run with both providers' status lines.
- **Update acceptance baseline:** Validate uses the newest published stable release below the built version. For 0.2.2 that is 0.2.1, which is signed.
- **Release-day notes:** the 0.2.1 release needed reruns because of CI flakiness. `fix-intermittent-ci-tests` addressed that. The local full-suite runs on 2026-12-20 still showed occasional process-timing failures that passed in isolation.

## Goals / Non-Goals

**Goals:**

- Publish 0.2.2 with accurate notes for both clients and the same verification as 0.2.1.

**Non-Goals:**

- No upgrade-window probe (decision 2).
- No product code changes. A defect found during the release is a scope decision for the user.
- Archiving `reassert-session-background` or `share-state-file-reads`. That happens in those changes after their installed checks on 0.2.2.

## Decisions

1. **Notes source.** Entries come from the two unarchived changes' proposals, spec deltas, design risks and findings ledgers, and from `docs/compatibility.md` and `docs/session-identity.md`.
   - **Crash fix:** the entry covers both providers' status lines and the hook ingress.
   - **Background reassertion:** the entry gives the about 2-minute interval and says that a manual reset comes back while the setting is on. Opting out is through the setting or `-NoBackground`.
   - **Known limitations:**
     - The Windows Terminal settings-reload effect on colors is unverified.
     - The reassertion has been observed only for Claude Code in Windows Terminal. Codex and VS Code are unverified until the installed check.
     - The crash fix's live race is unobserved, so its regression tests are the proof.
     - A symlinked state or provider-settings file now makes the write fail (QA-001 of `share-state-file-reads`).
   - **No entry:** `fix-intermittent-ci-tests` and the SDK pin, each with a recorded reason (tests and toolchain only, no behavior change).
2. **No upgrade-window probe.** As in 0.2.1, the hooks name one stable ingress path that every update swaps, and this release changes nothing there. The Upgrading section says that no setup rerun is needed.
3. **Reviews.** One light QA review and one light code analysis of the version and docs diff, with the analyzer on the cost-efficient model as the workflow allows for a docs and config target. QA checks each note entry against the source changes, the version agreement and the hygiene of committed content. The local release checks follow `docs/releases.md` step 2, with `update-acceptance.ps1 -BaselineArchive` pointing at the published 0.2.1 ZIP.
4. **Example versions.** As in 0.2.1, an example that means "the current stable" moves to 0.2.2. One that means "an older installed version to return to" keeps an older number that is still valid. The developer settles each occurrence by its sentence.
5. **Branch and worktree.** The release is prepared on branch `release-0-2-2` in its own worktree (`D:/Code/ZeusApps.BellTower-release`), cut from `main` `e898601`. Other sessions switch branches in the main checkout. When the merge into `main` is a fast-forward, the push of `main` is the branch's Validate run, as in 0.2.1.

## Risks / Trade-offs

- [The installed checks find a defect after publication] → Fix it in a superseding 0.2.3. A public tag is never moved or deleted. The notes already list the unobserved cases.
- [Validate on the release commit fails for an unrelated flaky test] → Record it, and stop for the user's decision before the tag. Do not rerun until green without triage.
- [Another session merges into `main` before the release merge] → Check `main` again before merging. If new changes landed, ask the user whether to include them.
