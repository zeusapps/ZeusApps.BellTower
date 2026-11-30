# Proposal

## Why

Updates from the GitHub feed are verified only by SHA-256, and the hash comes from the same release as the package, so anyone who can change the release can change both. A publisher signature on the release descriptor closes that gap. Separately, automatic update checks can only be turned off by editing `config.json`.

Revised 2026-11-30: the plan was written for 0.1.8 and the pre-simplify layout. 0.1.9 and 0.1.11 have since shipped unsigned, the predecessor `speed-up-claude-hook-ingestion` is archived, and the simplify series replaced immutable ingress images with one stable ingress file and rollback with `use <version>`. Scope is cut to what a one-user project needs.

## What Changes

- The release workflow signs the exact bytes of the validated `.release.json` descriptor with ECDSA P-256 (SHA-256) in the publish job and publishes a detached `.release.json.sig` asset. The private key lives only in a GitHub environment secret; validation never has it. Without the secret the release fails instead of publishing unsigned.
- The client verifies that signature against one public key built into the application, using .NET's built-in `ECDsa`, before it parses the descriptor. The descriptor already binds the version, contracts, the full file inventory (application, VSIX, ingress) and the archive hash, so the existing hash and inventory checks then carry the trust to every file. A missing or invalid signature rejects the offer.
- Only feed offers need a signature. `update --from` (local and dev packages) and `use <version>` (already installed versions) stay unchanged.
- A tray checkbox, "Check for updates automatically", turns the existing `updates.enabled` setting on and off. Manual checks and installs keep working when it is off.
- Documentation: the public key and how to verify a release by hand with `openssl`, how to change keys, and the limit that 0.1.11 and older clients install the first signed release using the hash alone.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `application-distribution`: publisher-signed feed offers, and a tray control for automatic update checks.

## Impact

`src/BellTower/Updates/ReleaseClient.cs` (signature check), a small verifier with the embedded public key, `TrayApplication` (checkbox), `.github/workflows/release.yml` (signing step), `docs/releases.md`, `docs/installation.md`, `docs/compatibility.md`. `scripts/package.ps1` and dev packages are unchanged.

Provider scope: the update path and the tray setting are provider-neutral, so Claude Code and Codex get the same behavior without provider adapters. This is not a provider exception. The existing smoke check that running sessions keep alerting after a switch already covers both clients.

Out of scope: separate rotation statements or revocation lists, a setup option with ownership and restore, rollback trust, signing dev packages, and Authenticode.

External prerequisite: the maintainer generates the real key pair and stores the private key as a GitHub environment secret before the first signed release. Tests use throwaway keys.
