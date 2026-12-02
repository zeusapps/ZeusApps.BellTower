# Publication evidence: v0.2.0

Recorded by the orchestrator on 2026-12-02. The user authorized the tag, the release body and the post-publish steps. Every check below was run in a fresh folder outside the checkout (the session scratch directory) against the public release.

## Release

- Release: https://github.com/zeusapps/ZeusApps.BellTower/releases/tag/v0.2.0, published 2026-12-02T14:41:24Z, not a draft and not a prerelease.
- Tag `v0.2.0` is annotated and points at `main` `4741020` (`Merge fix-strip-anchor-ci`). `Directory.Build.props` there reads 0.2.0.
- Validate on `main` `4741020`: run 46899090995 passed (.NET tests 1983/1983; packaged update acceptance `old 0.1.11 -> new 0.2.0 -> 0.2.1`).
- Release workflow: run 46903865714 passed (`validate / windows` success, `publish` success).
- Body: replaced with `git show v0.2.0:docs/release-notes-0.2.0.md`. `gh release view` returns the same text, apart from one trailing newline.

## Assets (task 4.4)

| Check | Command | Result |
| --- | --- | --- |
| Four assets | `gh release download v0.2.0` | `.zip`, `.zip.sha256`, `.release.json`, `.release.json.sig` |
| Archive hash | `sha256sum` against `.sha256` | both `62e8f9dc377f3a7c13b46db4068876b9f928a2965399f3b29642503d71843d8e` |
| Descriptor binds the archive | read `archiveHash` and `contract.version` | `archiveHash` equals the archive hash; `contract.version` 0.2.0, capture 1, layout 1 |
| Public key from the notes' link | `curl -L https://github.com/zeusapps/ZeusApps.BellTower/raw/v0.2.0/docs/release-signing-key.pub.pem`, then `openssl pkey -pubin -outform DER \| sha256sum` | `bc98d65780fa0a68a5f09ee31a5c1a82fd7fd0754d9b959af25daf3d2c4224b2`, equal to the documented fingerprint |
| Signature | `openssl dgst -sha256 -verify key.pem -signature ...release.json.sig ...release.json` | `Verified OK` |
| Launcher version | `bell-tower.exe --version` from the extracted ZIP | `0.2.0` |
| Distribution info | `bell-tower.exe --distribution-info` | version 0.2.0, effectiveVersion 0.2.0, isDev false, capture 1, package `bell-tower-0.2.0-win-x64.zip` |
| Signed feed check | `bell-tower.exe update --check --data-dir <isolated>` | "Running 0.2.0; selected 0.2.0. No newer compatible stable release available." exit 0, so no signature error |
| Latest stable endpoint | `gh api repos/zeusapps/ZeusApps.BellTower/releases/latest` | `v0.2.0` |
| Links in the release body | `curl -L` on each of the three distinct URLs | 200 for `blob/v0.2.0/docs/compatibility.md`, `blob/v0.2.0/docs/releases.md` and `raw/v0.2.0/docs/release-signing-key.pub.pem` |

## Not covered

- A 0.1.11 tray installing 0.2.0 from the feed (bootstrap install by hash only) was not run against the public feed here. It was covered by the packaged update acceptance from the published 0.1.11 package in CI, and by the upgrade-window probe (`upgrade-window-001.md`).
- Both clients: the assets and the feed check are provider-neutral. Provider behavior evidence is in CI and the probe.
