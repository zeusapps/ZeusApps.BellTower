# Tasks

## 1. Version and release docs

- [x] 1.1 Set `<Version>` in `Directory.Build.props` and `version` in `vscode/package.json` to 0.2.0. Update the "current stable" example version in `.claude/skills/install-dev-build/SKILL.md`, `.agents/skills/install-dev-build/SKILL.md` and the `use` command description. Verify with `scripts/package.ps1 -Dev -WhatIf` (or its preview switch), which reports a 0.2.9xxx dev number with base 0.2.0, and with `git grep` showing no remaining 0.1.11 "current release" references outside fixtures, archives and the 0.1.11 notes.
- [x] 1.2 Rename `docs/release-notes-next.md` to `docs/release-notes-0.2.0.md` and restructure it into the layout in design decision 2. Keep the four existing entries. Verify that the file has the sections What is new, Upgrading, Known limitations and Verify the download, and that no "pending" or "draft" status line remains.
- [x] 1.3 Add the missing user-visible entries, each sourced from its archived proposal and `docs/` text:
  - signed releases (first signed release, 0.1.11 hash-only bootstrap, the openssl check, the automatic check control)
  - `sync-native-session-titles` (Claude Code native titles on by default, ownership and pause for both clients, the timing limitation, **BREAKING** loss of the Codex directory fallback name)
  - `quiet-viewed-waits`
  - `show-change-progress`
  - `show-worktree-context-first`
  - `add-notification-volume-level`, including `bell-tower volume`
  - `fix-null-process-hook-identity` (ANALYSIS-265, ANALYSIS-242), replacing the 0.1.11 regression note
  - `simplify-c-session-identity` (forks as new conversations, newest strong work evidence wins)
  - `simplify-d-hook-start-and-doctor` (scheduled-task route removed, the elevated Exit limitation, doctor capability states)

  Record in the QA assignment that `fix-test-tray-leaks-and-timing` and `verify-codex-repository-subagents` need no entry. Verify that each of the 15 changes archived since the 0.1.11 tag maps to an entry or a recorded reason.
- [x] 1.4 Write the Known limitations section from the archived changes and the `docs/compatibility.md` rows that are unverified or unfinished. It must cover the `use` of a pre-stable-path version (`mismatch`), the one-time monitoring state reset, the Claude title timing limitation, the Codex native folder and branch fields, the nested Claude agent limitation (ANALYSIS-003/101), and the fact that cleanup may remove 0.1.11 once 0.2.0 is selected. Verify that every limitation cites the client it affects.
- [x] 1.5 Update `docs/releases.md` checklist step 5 to name `release-notes-0.2.0.md`, and update `docs/follow-ups.md` "0.1.11 release follow-ups" to mark items this release settles (ANALYSIS-265/242 shipped). Verify with a link check that both docs files resolve their relative links.

## 2. Upgrade window probe

- [x] 2.1 Write the one-off probe script in the change's `evidence/` (design decision 1): published 0.1.11 ZIP, candidate built with `scripts/package.ps1`, a muted 0.2.0 tray on sandbox data, then the published 0.1.11 `bell-tower-ingress.exe` run directly with a Claude Code and a Codex permission payload. Verify that the script writes only under the sandbox and stops only its own sandbox processes.
- [x] 2.2 Run the probe once and save its output as `evidence/upgrade-window-001.md`. The output covers each client's delivery result, what `doctor` reports for the sandbox, and which 0.2.0 behavior is absent until the rerun (for example the Claude native title output). Verify that the evidence records the exact package hashes and that nothing outside the sandbox changed.
- [x] 2.3 Write the probe's observed result into the Upgrading section of `docs/release-notes-0.2.0.md`. If a client's attention was lost, stop and escalate to the user before group 3. Verify that the notes text matches the evidence for both clients.

## 3. Review and release commit

- [x] 3.1 Run the light QA and code-analysis reviews (design decision 5). QA cross-checks each note entry against its archived proposal, the probe evidence and the committed-content hygiene. Verify that both reports exist and that every finding is triaged in `reports/findings.md`.
- [x] 3.2 Run the local release checks from `docs/releases.md` step 2: locked restore, Release build and test, JavaScript tests, `scripts/format.ps1 -Verify`, stable `scripts/package.ps1`, and `scripts/update-acceptance.ps1 -BaselineArchive` with the published 0.1.11 ZIP. Verify that every check passes on the release commit candidate.
- [x] 3.3 Commit on a `release-0-2-0` branch, check which branch the shared main checkout is on, then merge into `main`. Verify with `git log` that `main` contains the release commit and that `Directory.Build.props` reads 0.2.0.

## 4. Publication (each outward step needs the user's explicit authorization)

- [x] 4.1 Push `main` with authorization. Verify that the Validate run for the pushed commit passes, including the packaged update acceptance with the published 0.1.11 baseline. If it fails, record the failing tests and stop for a decision. Do not push the tag.
- [x] 4.2 Push tag `v0.2.0` with authorization. Verify that the release workflow completes and the release lists the ZIP, `.sha256`, `.release.json` and `.release.json.sig`.
- [x] 4.3 Replace the generated release body with `docs/release-notes-0.2.0.md`, with authorization. Verify with `gh release view v0.2.0` that the body matches the file.
- [x] 4.4 Verify independently, in a fresh folder outside the checkout:
  - download all four assets
  - check `Get-FileHash` against `.sha256`
  - check the openssl signature verification prints `Verified OK`
  - extract the ZIP, then run `--version` and `--distribution-info` through the launcher (both report 0.2.0)
  - run `update --check` against isolated data, which reports no signature error and no newer offer
  - confirm that `releases/latest` is v0.2.0

  Save the output as `evidence/publication-001.md`.

## 5. Post-publication record

- [x] 5.1 Change the `docs/compatibility.md` publisher-signed updates row to supported with the publication evidence, remove the "until the first signed release" limitation from `docs/releases.md`, and record the release and workflow links in a handoff note. Verify the links resolve.
- [ ] 5.2 Commit, then push with authorization. Verify that Validate passes on the pushed commit.
