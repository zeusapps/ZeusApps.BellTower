# Design

## Context

The feed path today (`ReleaseClient.CheckAsync`) reads the latest GitHub release, requires the ZIP, `.sha256` and `.release.json` assets, downloads `.release.json` and parses it into a `ReleaseOffer` (contract plus archive hash). `ReleasePackage.Extract` then checks the archive hash, the checksum file, every archive entry against the contract's file inventory, and that the payload's `release.json` equals the offer's contract. So everything depends on the descriptor; nothing authenticates the descriptor itself.

`update --from` reads a local descriptor next to a local ZIP, and `use <version>` selects an installed payload. `updates.enabled` (default true) already gates automatic discovery, is reloaded live and is documented as editable only in `config.json`.

Baseline: 0.1.11 is the newest release and the installed stable version. Old clients accept extra release assets, because `ReleaseClient` only requires its three named assets to be present.

## Goals / Non-Goals

**Goals:** Authenticate feed offers with a publisher signature, and give automatic checks an on/off control in the tray.

**Non-Goals:** Custom cryptography, third-party crypto packages, rotation statements, revocation lists, signing dev packages, signature checks for `update --from` or `use`, unattended installation, a setup option, and claiming that 0.1.11 or older clients verify signatures.

## Decisions

### 1. ECDSA P-256 over the descriptor bytes

- The publish job signs the exact bytes of `bell-tower-<version>-win-x64.release.json` with ECDSA P-256 / SHA-256, using `System.Security.Cryptography.ECDsa` from PowerShell (`ImportFromPem`). The signature is DER-encoded (`DSASignatureFormat.Rfc3279DerSequence`) so that `openssl dgst -sha256 -verify` can check it by hand. The asset is `<descriptor>.sig`.
- The client keeps the downloaded descriptor bytes, downloads `.sig` (size-bounded like the other metadata), verifies it with the embedded public key and only then deserializes. The `.sig` asset joins the required assets that `CheckAsync` already checks.
- No signature, a bad signature or a parse error returns no offer, and the tray or CLI shows the trust error. `CheckAsync` already returns `Error` for failures; a signature failure uses the same path, so the selection and running sessions are never touched.
- Why not minisign: it needs Ed25519, which .NET does not have built in, so it would add NSec (native libsodium) or BouncyCastle. ECDSA is built in, and `openssl` covers manual checks.

### 2. One embedded key; key change by release

- The public key is a PEM constant in the verifier. The verifier takes the key as a constructor argument so that tests can pass a throwaway key.
- To change keys, publish a release signed with the old key that contains the new key. Its signature proves the change, so no separate statement format is needed.
- Known limitation: a client that skips that release and finds a newer one signed only by the new key rejects it. The user then installs the bridging release by hand. This is documented in one line.

### 3. Signing in the publish job

- `release.yml` publish job: download the validated artifact, check the hash as today, sign the descriptor with the secret from a protected GitHub environment (`release`), verify the signature with the public key from the repository, then upload `.sig` together with the other assets.
- If the secret is missing, the step fails and nothing is published. The validate workflow (pushes, pull requests and the reused tag validation) never references the secret.

### 4. Tray checkbox

- Add a checked menu item, "Check for updates automatically", that is bound to `updates.enabled` and written through `ConfigStore`, which keeps unknown fields, just like "Title and color native sessions". Turning it off stops background checks and the update notice from the next discovery cycle. Check for updates and Install update stay available.

### 5. First signed release

- 0.1.11 and older clients install the first signed release by hash only, because they do not know about `.sig`. `docs/releases.md` says so, publishes the public key and its SHA-256 fingerprint, and gives the `openssl` command for checking a downloaded descriptor by hand. Every release after that is verified by the client.

## Risks / Trade-offs

- [Secret not provisioned] → The release fails closed; tests use throwaway keys. Creating the real key is the maintainer's step.
- [Key lost or leaked] → Ship a release signed with the old key, if it is still available, that contains a new key. Otherwise users reinstall by hand. Acceptable for one user.

## Verification

- Unit tests with a throwaway key: a valid signature is accepted; a tampered descriptor, a missing `.sig` and a wrong key are each rejected without an offer. Use one theory over the failure cases.
- The checkbox writes through `ConfigStore`, whose tests already cover keeping other fields; the existing "disabled means no automatic request" test covers the setting. No separate tray test.
- A release-workflow dry run is not possible without the secret. Review the step and verify a signature produced locally with a throwaway key using `openssl`.
- Existing update, smoke and `--from` tests must keep passing unchanged.
