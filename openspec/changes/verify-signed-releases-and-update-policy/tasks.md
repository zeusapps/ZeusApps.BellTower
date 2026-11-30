# Tasks

## 1. Client verification

- [x] 1.1 Add a release signature verifier: .NET `ECDsa` P-256 / SHA-256, DER signatures, the public key passed in, and the production public key (`docs/release-signing-key.pub.pem`, the maintainer's release key provisioned 2026-11-30). Test valid, tampered, missing and wrong-key cases as one theory plus one valid case.
- [x] 1.2 In `ReleaseClient.CheckAsync`, require the `.release.json.sig` asset, download it with a small size limit, and verify the descriptor bytes before deserializing them. A failure returns `Error` and no offer. Leave `update --from` and `use` unchanged.

## 2. Automatic check control

- [x] 2.1 Add the tray checkbox "Check for updates automatically", bound to `updates.enabled` through `ConfigStore`. Existing `ConfigStore` and discovery tests cover field preservation and the disabled behavior; no separate tray test (ANALYSIS-003, user decision 2026-11-30).

## 3. Release signing

- [x] 3.1 Extend the `release.yml` publish job: sign the descriptor with the secret from the `release` environment, verify it with the repository public key, and upload `.sig` with the other assets. Fail without the secret. The validate workflow must not reference the secret. Check a signature produced locally with a throwaway key using `openssl`. Generating the real key and storing it as a secret is the maintainer's step (external prerequisite).

## 4. Docs and acceptance

- [x] 4.1 Update `docs/releases.md` (public key, fingerprint, `openssl` manual check, key change by release with its skip limitation, 0.1.11 bootstrap limit), `docs/installation.md` (tray checkbox) and the `docs/compatibility.md` "Publisher-signed updates" row.
- [x] 4.2 Run formatting, the Release build and the full test suite; the existing update, smoke and `--from` tests pass unchanged.
