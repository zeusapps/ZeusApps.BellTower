# Publication evidence: v0.2.1

Recorded by the orchestrator on 2026-12-02. The user authorized the `main` push, the tag, both workflow re-runs and the release body. Every check below was run in a fresh folder outside the checkout (the session scratch directory) against the public release.

## Release

- Release: https://github.com/zeusapps/ZeusApps.BellTower/releases/tag/v0.2.1, published 2026-12-02T22:27:39Z, not a draft and not a prerelease.
- Tag `v0.2.1` is annotated and points at `main` `1efafbf` (`Record fast-forward release merge`, on top of `36dc666` `Prepare release 0.2.1`). `Directory.Build.props` there reads 0.2.1.
- Validate on `main` `1efafbf`: run 46980320428. Attempt 1 failed in one unrelated test (VALIDATE-001); attempt 2 passed (.NET tests 2003/2003; packaged update acceptance `old 0.2.0 -> new 0.2.1 -> 0.2.2`).
- Release workflow: run 46983080549. Attempt 1 failed in one unrelated test in `validate / windows`, and `publish` was skipped; attempt 2 passed (`validate / windows` success, `publish` success).
- Body: replaced with `git show v0.2.1:docs/release-notes-0.2.1.md`. `gh release view` returns the same text, apart from one trailing newline.

## Assets (task 3.4)

| Check | Command | Result |
| --- | --- | --- |
| Four assets | `gh release download v0.2.1` | `.zip`, `.zip.sha256`, `.release.json`, `.release.json.sig` |
| Archive hash | `sha256sum` against `.sha256` | both `6b54ba15e3f3dfc3cc7f3571b710fb885f5202922e06135aa0cff8fa3f542198` |
| Descriptor binds the archive | read `archiveHash` and `contract.version` | `archiveHash` equals the archive hash; `contract.version` 0.2.1, capture 1, layout 1 |
| Public key from the notes' link | `curl -L https://github.com/zeusapps/ZeusApps.BellTower/raw/v0.2.1/docs/release-signing-key.pub.pem`, then `openssl pkey -pubin -outform DER \| sha256sum` | `bc98d65780fa0a68a5f09ee31a5c1a82fd7fd0754d9b959af25daf3d2c4224b2`, equal to the documented fingerprint |
| Signature | `openssl dgst -sha256 -verify key.pem -signature ...release.json.sig ...release.json` | `Verified OK` |
| Launcher version | root `bell-tower.exe --version` from the extracted ZIP | `0.2.1` |
| Distribution info | root `bell-tower.exe --distribution-info` | version 0.2.1, effectiveVersion 0.2.1, isDev false, capture 1, package `bell-tower-0.2.1-win-x64.zip` |
| Signed offer from 0.2.0 | published 0.2.0 ZIP extracted, `bell-tower.exe update --check --data-dir <isolated>` | "Running 0.2.0; selected 0.2.0; available 0.2.1." with the v0.2.1 link, exit 0, so the 0.2.0 client accepted the 0.2.1 signature |
| Latest stable endpoint | `gh api repos/zeusapps/ZeusApps.BellTower/releases/latest` | `v0.2.1` |

## Limitations

- The `update --check` ran from an extracted 0.2.0 ZIP with isolated data, not from an installed 0.2.0. No install of 0.2.1 onto the user's installation was performed; the packaged update acceptance in Validate covers the install path from the real 0.2.0 package.
