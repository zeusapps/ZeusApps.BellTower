# Publication evidence: v0.2.2

Recorded by the orchestrator on 2026-12-20. The user authorized the `main` push and the tag. For the tag they said "just make it done", which also covered the release body, verification and the record push. Every check below ran in a fresh folder outside the checkout (the session scratch directory) against the public release.

## Release

- Release: https://github.com/zeusapps/ZeusApps.BellTower/releases/tag/v0.2.2, published 2026-12-20T10:09:41Z. It is not a draft and not a prerelease.
- Tag `v0.2.2` is annotated ("Bell Tower 0.2.2") and points at `main` `5b2f045` (`Prepare release 0.2.2`). `Directory.Build.props` there reads 0.2.2.
- Validate on `main` `5b2f045`: run 50610203408 passed on the first attempt. Its packaged update acceptance used the published v0.2.1 baseline: `old 0.2.1 -> new 0.2.2 -> 0.2.3` passed.
- Release workflow: run 50611035218 passed on the first attempt.
- Body: replaced with `docs/release-notes-0.2.2.md`. `gh release view` returns the same text apart from one trailing newline.

## Assets (task 3.4)

| Check | Command | Result |
| --- | --- | --- |
| Four assets | `gh release download v0.2.2` | `.zip`, `.zip.sha256`, `.release.json` and `.release.json.sig` |
| Archive hash | `sha256sum` against `.sha256` | both `2dfa852ca966a7d65019aed59b8ae2dfd02d6a8edc8c6d11d7dcff41492a7a79` |
| Descriptor binds the archive | read `archiveHash` and `contract` | `archiveHash` equals the archive hash; `contract.version` 0.2.2, capture 1, layout 1 |
| Public key from the notes' link | `curl -L https://github.com/zeusapps/ZeusApps.BellTower/raw/v0.2.2/docs/release-signing-key.pub.pem`, then `openssl pkey -pubin -outform DER \| sha256sum` | `bc98d65780fa0a68a5f09ee31a5c1a82fd7fd0754d9b959af25daf3d2c4224b2`, which equals the documented fingerprint |
| Signature | `openssl dgst -sha256 -verify key.pem -signature ...release.json.sig ...release.json` | `Verified OK` |
| Launcher version | root `bell-tower.exe --version` from the extracted ZIP | `0.2.2` |
| Distribution info | root `bell-tower.exe --distribution-info` | version 0.2.2, effectiveVersion 0.2.2, isDev false, capture 1, package `bell-tower-0.2.2-win-x64.zip` |
| Signed offer from 0.2.1 | published 0.2.1 ZIP extracted, `bell-tower.exe update --check --data-dir <isolated>` | "Running 0.2.1; selected 0.2.1; available 0.2.2." with the v0.2.2 link, exit 0. The 0.2.1 client accepted the 0.2.2 signature |
| Latest stable endpoint | `gh api repos/zeusapps/ZeusApps.BellTower/releases/latest` | `v0.2.2` |

## Limitations

- `update --check` ran from an extracted 0.2.1 ZIP with isolated data, not from an installed 0.2.1. Nothing was installed onto the user's installation. The packaged update acceptance in Validate covers the install path from the real 0.2.1 package.
- The installed checks of `share-state-file-reads` (task 2.2) and `reassert-session-background` (task 3.2) are to be done on 0.2.2 after the user updates (user decision, 2026-12-20).
