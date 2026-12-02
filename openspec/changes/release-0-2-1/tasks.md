# Tasks

## 1. Version and release docs

- [x] 1.1 Set `<Version>` in `Directory.Build.props` and `version` in `vscode/package.json` to 0.2.1. Update the example version in both `install-dev-build` skill copies and in `UseCommand` per design decision 4. Verify with `git grep -n "0\.2\.0"` outside archives, fixtures and the 0.2.0 notes, so that every remaining 0.2.0 is intentional, and with a dev package dry run reporting a 0.2.9xxx number with base 0.2.1.
- [x] 1.2 Write `docs/release-notes-0.2.1.md` in the 0.2.0 layout (What is new, Upgrading, Known limitations, Verify the download), using design decisions 1 and 2. Every entry and limitation names the client it affects. Verify that each change archived since `v0.2.0` maps to an entry or a recorded reason, and that the four sections exist.
- [x] 1.3 Point `docs/releases.md` checklist step 5 at `release-notes-0.2.1.md`. Verify that the relative links in both files resolve.

## 2. Review and release commit

- [x] 2.1 Run the light QA and code-analysis reviews (design decision 3). Verify that both reports exist and that every finding is triaged in `reports/findings.md`.
- [x] 2.2 Run the local release checks from `docs/releases.md` step 2: locked restore, Release build and test, JavaScript tests, `scripts/format.ps1 -Verify`, stable `scripts/package.ps1`, and `scripts/update-acceptance.ps1 -BaselineArchive` with the published 0.2.0 ZIP. Verify that every check passes on the candidate. Run them in a clean worktree if the main checkout's known environmental test failures recur.
- [x] 2.3 Commit on `release-0-2-1`. Check which branch the shared main checkout is on and whether `main` moved, and merge into `main`. When the merge is a fast-forward, the commit on `main` is the branch commit, so the branch push is skipped and task 3.1's Validate run covers it (user decision, 2026-12-02); otherwise push the branch with authorization and get a green Validate first. Verify with `git log` that `main` contains the release commit and that `Directory.Build.props` reads 0.2.1.

## 3. Publication (each outward step needs the user's explicit authorization)

- [x] 3.1 Push `main` with authorization. Verify that the Validate run for the pushed commit passes, including the packaged update acceptance with the published 0.2.0 baseline. If it fails, record the failure and stop for a decision. Do not push the tag.
- [ ] 3.2 Push tag `v0.2.1` with authorization. Verify that the release workflow completes and that the release lists the ZIP, `.sha256`, `.release.json` and `.release.json.sig`.
- [ ] 3.3 Replace the generated release body with `docs/release-notes-0.2.1.md`, with authorization. Verify with `gh release view v0.2.1` that the body matches the file.
- [ ] 3.4 Verify independently, in a fresh folder outside the checkout: download all four assets, check `Get-FileHash` against `.sha256`, check that the openssl signature verification prints `Verified OK`, extract the ZIP and run `--version` and `--distribution-info` through the launcher (both report 0.2.1), run `update --check` from an isolated 0.2.0 installation (offers 0.2.1, no signature error), and confirm that `releases/latest` is v0.2.1. Save the output as `evidence/publication-001.md`.

## 4. Post-publication record

- [ ] 4.1 Record the release and workflow links in `reports/findings.md`, commit, and push with authorization. Verify that Validate passes on the pushed commit.
