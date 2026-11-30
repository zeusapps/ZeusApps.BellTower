# Full run: verify-signed-releases-and-update-policy

Baseline `ac87a86`, working tree uncommitted.

## Task 3.1: local signature check (throwaway key, no real key or secret)

The signing and verification steps of the `release.yml` publish job were run unchanged in PowerShell 7 against a sample descriptor with a freshly generated throwaway P-256 key (key files kept outside the repository and discarded):

```
openssl ecparam -name prime256v1 -genkey -noout -out throwaway.pem
openssl ec -in throwaway.pem -pubout -out throwaway.pub.pem
pwsh -NoProfile -File sign.ps1      # ECDsa.ImportFromPem + SignData(SHA256, Rfc3279DerSequence) + VerifyData -> "pwsh verify ok"
openssl dgst -sha256 -verify throwaway.pub.pem -signature bell-tower-9.0.0-win-x64.release.json.sig bell-tower-9.0.0-win-x64.release.json
```

Result: `Verified OK`. After appending one byte to the descriptor the same command printed `Verification failure`.

The real workflow run needs the maintainer's `RELEASE_SIGNING_KEY` secret and `release` environment: not performed (external prerequisite). `validate.yml` does not reference the secret (checked with grep).

## Task 4.2

- `dotnet format ZeusApps.BellTower.slnx --no-restore --include <changed .cs files>` -> passed (verify-no-changes exit 0).
- `dotnet build -c Release --no-restore` -> passed, 0 warnings, 0 errors.
- `dotnet test -c Release --no-build --no-restore` -> passed, 1842 of 1842.
- Not run: `node --test vscode/...` (vscode/ unchanged).

Notes: `DiscoveryTests` needed its fake feed to serve a signed descriptor and a third request per check (descriptor, signature) so its request counts changed from 2/4 to 3/6; the `CapabilityMatrix` row "Publisher-signed updates" changed from unfinished to supported to match the docs row (`CapabilityMatrixTests` enforces agreement). Smoke and `--from` tests are unchanged.

## DEV-2

Real release public key installed (fingerprint bc98d65780fa0a68a5f09ee31a5c1a82fd7fd0754d9b959af25daf3d2c4224b2, recomputed with openssl); "Publisher-signed updates" marked unverified; ANALYSIS-001..006 applied; key-change procedure documented.
- dotnet format: applied. Release build: 0 warnings, 0 errors.
- Full suite (Release): 1840 passed, 1 failed (CodexSharedRuntimeServiceTests.AStalledSharedBackendBacksOffThePermissionPumpForTheWholeHome, timing-sensitive, unrelated); the test passed alone on one rerun.
