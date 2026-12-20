# Tasks

## 1. Version and release docs

- [x] 1.1 Set `<Version>` in `Directory.Build.props` and `version` in `vscode/package.json` to 0.2.2, and update the example version in both `install-dev-build` skill copies and in `UseCommand` per design decision 4. Verify:
  - `git grep -n "0\.2\.1"` outside archives, fixtures, dev-build artifacts and the 0.2.1 notes shows that every remaining 0.2.1 is intentional.
  - A dev package dry run reports a 0.2.9xxx number with base 0.2.2.
- [x] 1.2 Write `docs/release-notes-0.2.2.md` in the 0.2.1 layout (What is new, Upgrading, Known limitations, Verify the download), using design decisions 1 and 2. Every entry and limitation names the client it affects. Verify:
  - Each change merged since `v0.2.1` maps to an entry or a recorded reason.
  - The four sections exist.
  - No unobserved case is described as shipped.
- [x] 1.3 Point `docs/releases.md` checklist step 5 at `release-notes-0.2.2.md`, and align `docs/compatibility.md` wording with the notes' limitations where they differ. Verify that the relative links resolve and that the matrix and the notes agree.

## 2. Review and release commit

- [x] 2.1 Run the light QA and code-analysis reviews (design decision 3). Verify that both reports exist and that every finding is triaged in `reports/findings.md`.
- [x] 2.2 Run the local release checks from `docs/releases.md` step 2 in the release worktree:
  - locked restore
  - Release build and test
  - JavaScript tests
  - `scripts/format.ps1 -Verify`
  - stable `scripts/package.ps1`
  - `scripts/update-acceptance.ps1 -BaselineArchive` with the published 0.2.1 ZIP

  Verify that every check passes on the candidate. A test failure outside the diff is rerun in isolation and recorded.
- [x] 2.3 Commit on `release-0-2-2`, then check that the shared main checkout is on `main` and whether `main` moved, and merge. When the merge is a fast-forward, task 3.1's Validate run covers the branch. Otherwise push the branch with authorization and get a green Validate first. Verify with `git log` that `main` contains the release commit and that `Directory.Build.props` reads 0.2.2.

## 3. Publication (each outward step needs the user's explicit authorization)

- [x] 3.1 Push `main` with authorization. Verify that the Validate run for the pushed commit passes, including the packaged update acceptance with the published 0.2.1 baseline. If it fails, record the failure and stop for a decision. Do not push the tag.
- [x] 3.2 Push tag `v0.2.2` with authorization. Verify that the release workflow completes and that the release lists the ZIP, `.sha256`, `.release.json` and `.release.json.sig`.
- [x] 3.3 Replace the generated release body with `docs/release-notes-0.2.2.md`, with authorization. Verify with `gh release view v0.2.2` that the body matches the file.
- [x] 3.4 Verify independently, in a fresh folder outside the checkout, and save the output as `evidence/publication-001.md`:
  - Download all four assets.
  - Check `Get-FileHash` against `.sha256`.
  - Check that the openssl signature verification prints `Verified OK`.
  - Extract the ZIP and run `--version` and `--distribution-info` through the launcher. Both report 0.2.2.
  - Run `update --check` from an isolated 0.2.1 installation. It offers 0.2.2 with no signature error.
  - Confirm that `releases/latest` is v0.2.2.

## 4. Post-publication record

- [ ] 4.1 Record the release and workflow links in `reports/findings.md`, commit, and push with authorization. Verify that Validate passes on the pushed commit. Then tell the user that the installed checks of `share-state-file-reads` (2.2) and `reassert-session-background` (3.2) can run on 0.2.2.
