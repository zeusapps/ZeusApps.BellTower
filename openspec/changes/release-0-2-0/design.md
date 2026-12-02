# Design

## Context

- The release pipeline already exists. Validate runs on every push. A `vMAJOR.MINOR.PATCH` tag reruns validation on the exact tag, and the publish job signs `bell-tower-VERSION-win-x64.release.json` with `RELEASE_SIGNING_KEY` from the `release` environment. That secret was set on 2026-11-30. The tag must match `Directory.Build.props` ("Verify tag agreement" step).
- Validate downloads the latest published release, 0.1.11, as the update acceptance baseline. The smoke (`tools/BellTower.Smoke`) provisions hooks with the **candidate's** setup before the update, so they already name the stable ingress path. The window in which a real 0.1.11 user's hooks still name the per-hash image under `integrations/provider-ingress/1/` is not exercised.
- `release-notes-next.md` was written incrementally by four changes. The other user-visible changes added no entry. Each archived proposal and its `docs/` updates are the sources for the missing entries.
- The dev range moves with the bump. Packaging derives dev numbers from `Directory.Build.props`, so later dev builds become 0.2.9000+. The installed dev build 0.1.9064 has base 0.1.11, and 0.2.0 is offered to it as a normal stable update.

## Goals / Non-Goals

**Goals:**
- One release commit (bump plus notes plus docs) that passes Validate on `main`, a published, signed and independently verified `v0.2.0`, and a small post-publication docs commit that records the verified signing state.
- An honest statement in the upgrade section of the notes about the window before the setup rerun, based on an observed probe.

**Non-Goals:**
- No product code changes. Any defect the probe or CI finds goes to the user as a scope decision.
- No permanent harness for the old-ingress window. The release-readiness spec already excludes upgrades from an older baseline without a setup rerun from required CI acceptance, and this check matters only for the 0.1.11 to 0.2.0 transition.
- No renaming of `0.1.11` strings that are fixtures or examples in tests and specs (`SettingsViewModelTests`, `PayloadRetentionTests`, the `application-distribution` cleanup scenario). They describe arbitrary versions, not the current release.

## Decisions

1. **The upgrade window probe is a one-off script with saved evidence.** It lives in the change folder (`evidence/`) and is not a smoke extension. It downloads the published 0.1.11 ZIP with `gh release download`, builds the 0.2.0 candidate locally with `scripts/package.ps1`, and starts a 0.2.0 tray on sandbox data, muted. It then runs the published 0.1.11 `bell-tower-ingress.exe` directly, with the argument shape that the per-hash hook commands use (`--provider <client> --data-dir <sandbox>`) and a fixture permission payload for each client. These are the bytes that a 0.1.11 user's hooks execute until the setup rerun. Finally it reads the 0.2.0 state for the waits and runs `doctor` against the sandbox. *Revised 2026-12-02 by user decision:* the first approach ran the real 0.1.11 `setup --host-bridge --apply` in a sandbox. It stopped at its isolation precondition because that setup registers a per-user Task Scheduler entry (`HookStart`) that no sandbox redirects, and because its Codex shell probe fails when the app-data folders are redirected. Nothing was written. Running the ingress directly answers the release question (does the old ingress reach the new tray) without system writes. It does not exercise the provider shells that wrap the command, and those are unchanged from 0.1.11. *Alternative considered:* extending the smoke with a 0.1.11-style per-hash provisioning. That was rejected because it would be permanent harness code for a one-time transition.
2. **The release notes follow the 0.1.11 notes layout.** The sections are: what is new (grouped by user-visible area, each stating "for Claude Code and Codex alike" or naming the client), upgrading with the required steps, known limitations, and verify the download, which now includes the `.sig` openssl check. The existing four entries are kept and edited into this layout, not rewritten. Known limitations come from the archived changes' proposals and `docs/compatibility.md` rows marked unverified or unfinished, not from memory.
3. **Commit, branch and publication order.**
   1. Create a `release-0-2-0` branch and commit the bump, notes and docs.
   2. Merge into `main` after checking which branch the shared main checkout is on.
   3. Push `main` (authorization 1).
   4. Wait for Validate to pass.
   5. Push tag `v0.2.0` (authorization 2) and let the release workflow publish.
   6. Replace the generated release body with `docs/release-notes-0.2.0.md` (authorization 3).
   7. Verify independently.
   8. Commit and push the post-publication docs (authorization 4).

   Authorizations may be granted together, but each is asked for explicitly. Notes that are wrong in the tagged tree are fixed on `main` and in the release body. The tag never moves.
4. **Post-publication facts are written after publication.** The `compatibility.md` signed-updates row (unverified to supported), the removal of the "until the first signed release" limitation in `releases.md`, and the handoff record of release and workflow links all describe a published state. Writing them before the tag would make the tagged tree claim something unobserved.
5. **Review depth.** Under the delegated workflow this is a docs-only and config-only target. QA and the code analyzer each do a light correctness and safety review. QA also cross-checks every note entry against its archived proposal and checks the probe evidence. Per the delegation workflow, the analyzer may run on the cost-efficient default model as a recorded override.

## Risks / Trade-offs

- [CI fails without the retry, on load-sensitive tests such as the `LiveSessionColorAllocationTests` 2 s budget] → Fix forward in a separate change or a bounded fix the user approves. The tag waits. Rerunning a failed job once to tell a flake from a defect is allowed, and the result is recorded.
- [The probe finds that hooks through the 0.1.11 ingress do not reach the 0.2.0 tray for one client] → Publication stops and the user decides: ship with a prominent "rerun setup immediately" step, or fix first in a separate change.
- [0.1.11 clients install 0.2.0 by hash only] → This is documented bootstrap behavior. The notes state it and describe the manual openssl check.
- [Signing secret is wrong or mismatched with the embedded key] → The workflow's verify step refuses to publish. The release fails visibly and nothing unsigned is published. Fix the secret and rerun the workflow. Never retag with a different commit.
- [Another session switches the shared main checkout during the merge] → Check the branch immediately before merging and pushing.

## Migration Plan

Users upgrade from 0.1.11 through the tray's Install update, `bell-tower update`, or a manual ZIP install. Then they rerun `bell-tower setup --host-bridge --apply` once, trust the changed hooks in Codex `/hooks`, and restart sessions started before the rerun. Rollback is `bell-tower use 0.1.11` while that payload is retained. Cleanup keeps the newest stable release, and after the update that is 0.2.0, so 0.1.11 may be removed. A broken published release is superseded by 0.2.1. A public tag is never moved or deleted.
