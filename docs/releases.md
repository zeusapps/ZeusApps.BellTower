# Release operations and updates

## Native ingress prerequisite

Build packages with PowerShell 7, .NET 10, MSVC x64/x86 build tools and the Windows SDK. NativeAOT publication is mandatory; packaging fails rather than substituting the desktop event executable. The native ingress is included in the payload inventory and the release advertises `capture: 1`.

Setup copies the selected payload's verified ingress to one stable path under the data root (`integrations/provider-ingress/bell-tower-ingress.exe`); the provider hook commands name that path and never change. Every update and switch replaces the file's bytes with the selected version's ingress (Windows allows renaming a running image, so a hook running at that moment finishes on the old bytes; leftover `.old-*` copies are removed at a later swap). Codex keys hook trust on the command text, not on the bytes it runs (probe at Codex 0.172.0 recorded in the `simplify-a-install-and-switching` change evidence), so no re-trust follows an update. [Contract and acceptance evidence](hook-ingress.md) includes isolated benchmarks and lifecycle trials. Unverified provider transcript schemas and authenticated field acceptance remain explicitly open.

Bell Tower is distributed from [zeusapps/ZeusApps.BellTower](https://github.com/zeusapps/ZeusApps.BellTower). The primary branch is main. Pushes to every branch and pull requests run Windows validation, which installs the pinned Codex CLI 0.172.0 for the hook shell-selection probe. A matching immutable vMAJOR.MINOR.PATCH tag calls the same validation before publishing its exact checked ZIP, SHA-256 file, small release-metadata JSON sidecar and the sidecar's detached publisher signature (`.release.json.sig`, see [Publisher signature](#publisher-signature)). Automatic application checks never publish source or install an update.

## Install a versioned release

Download the ZIP and .sha256 from the official release, compare Get-FileHash -Algorithm SHA256, and extract the complete ZIP into a stable user-writable directory such as %LOCALAPPDATA%/Programs/ZeusApps.BellTower. Keep %LOCALAPPDATA%/ZeusApps.BellTower (or your custom --data-dir) separate. Invoke the root bell-tower.exe; do not register the executable under versions/ directly.

The root launcher selects a verified complete payload through current.json. installation.json declares the bootstrap/layout protocol. Each versions/VERSION directory contains the application, matching VSIX, installation docs/helpers, and release.json file inventory/contracts. New commands use the selected version. Existing runtime managers and long-running launch commands stay on their original payload until they finish naturally. Ordinary updates do not overwrite the root launcher.

Run setup --desktop without --apply first to review integration changes, then apply deliberately. Review provider trust as usual. Setup uses the stable entry point and resolves the matching VSIX from its selected payload.

## Check and install

The installed tray checks the official stable feed in the background, at most once per day for processes sharing a data directory. Checks use bounded requests, coordinated cache state, server retry guidance, and seven-day notice expiry. They transmit application identification and HTTP metadata, not session contents, paths, or runtime tokens. Turn automatic checks off with the "Check for updates automatically" checkbox on the Updates page of the Bell Tower window (it writes `updates.enabled` in the selected data directory's config.json; editing the file works too). Check for updates and Install update stay available. Source builds do not start automatic discovery.

Use Check for updates on the application window's Updates page or:

~~~powershell
bell-tower update --check
bell-tower update
bell-tower update --status
bell-tower update --from PACKAGE.zip
bell-tower use VERSION
~~~

--check fetches release metadata only. update explicitly downloads, verifies, and stages a newer compatible version. It returns before the separate coordinator finishes; wait for recovery and then inspect --status, using the same --data-dir when applicable. --status is local and offline, and reports running/selected versions independently. A staged result does not mean monitoring has recovered. Installation from the tray's Install update action follows the same path. Discovery never installs unattended. `update --from` installs a local package whose version is not installed yet (the error for an installed version names `use`), `use VERSION` plans a switch to an installed payload whose contract and file hashes verify. `update --from` and `use` wait for the transaction, print its outcome and exit non-zero unless the version is active; the tray's Install update action and `update` return once the transaction is staged. All of them run the target version's coordinator and the same transaction.

During activation, only the tray for the selected data directory restarts. Claude/Codex agents, terminal hosts, dedicated runtime managers/backends, and other data-directory trays remain running. Hooks still write captures to the spool through the stable ingress. The new tray reloads state and verified runtime endpoints. Existing due waits restore silently; names, palettes, episode timing, dismissal, and viewed timers survive. If no tray was running when a CLI update started, activation leaves it stopped.

Owned shell functions and the owned bridge are refreshed without enabling other providers or adopting unowned extensions. New shells load refreshed functions. Reload VS Code when convenient to load a new extension. User edits can leave integration refresh pending; status reports that partial result. Editors, shells, and agent sessions are never restarted automatically.

## Publisher signature

The publish job signs the exact bytes of `bell-tower-VERSION-win-x64.release.json` with ECDSA P-256 / SHA-256 (DER signature) and uploads the result as `bell-tower-VERSION-win-x64.release.json.sig`. The private key is the `RELEASE_SIGNING_KEY` secret of the protected `release` environment; validation never receives it, and a release without the secret fails instead of publishing unsigned. A client verifies the feed's descriptor against the public key built into the running version before it reads the descriptor; a missing or invalid signature gives a trust error and no offer. `update --from` and `use` do not need a signature. The hash, inventory and activation checks run as before.

Public key (the same file is embedded in the application and read by the workflow): [release-signing-key.pub.pem](release-signing-key.pub.pem)

SHA-256 fingerprint of the DER public key: `bc98d65780fa0a68a5f09ee31a5c1a82fd7fd0754d9b959af25daf3d2c4224b2`

Known limitation: until the first signed release is published, a build with this change reports "Release is not signed." on Check for updates and `update --check` exits non-zero, because the newest release on the feed is the unsigned 0.1.11.

Manual check of a downloaded release (a successful check prints `Verified OK`):

~~~
openssl dgst -sha256 -verify release-signing-key.pub.pem -signature bell-tower-VERSION-win-x64.release.json.sig bell-tower-VERSION-win-x64.release.json
~~~

Key change: a client trusts only the key built into its own version, so a bridging release signed with the old key must carry the new key.

1. Generate a new key pair.
2. Replace `docs/release-signing-key.pub.pem` with the new public key and update the fingerprint above.
3. For this one bridging release only, keep `RELEASE_SIGNING_KEY` as the old private key and temporarily point the workflow's verify step at the old public key: line 53 of `.github/workflows/release.yml` (`$verifier.ImportFromPem((Get-Content -LiteralPath 'docs/release-signing-key.pub.pem' -Raw))`) reads the repository file, which already holds the new key and would refuse the old signature.
4. Tag and publish the bridging release.
5. Set `RELEASE_SIGNING_KEY` to the new private key and revert the verify step. Later releases are signed with the new key.

Known limitation: a client that skips the bridging release rejects a later release signed only by the new key and its user installs a later release by hand.

Bootstrap limit: 0.1.11 and older clients do not know `.sig`, so they install the first signed release by its hash only; every release after that is verified by the client.

## Compatibility, switching, and retained versions

The initial versioned release uses layout/bootstrap/state/runtime/shell/bridge contract 1 and keeps the existing state schema. A release must support coexistence with old helpers and loaded integrations before selection changes. Unsupported bootstrap/data contracts require a maintenance update; they are not forced over an active session. Package verification covers official assets, checksum/sidecar agreement, bounded safe extraction, declared file inventory hashes, and a read-only executable contract/version probe.

Each activation writes its staged/activated/monitoring-restored/failed/rolled-back outcome to one file, installation/updates/outcome.json. The coordinator selects the previous version again, swaps the previous ingress back and reopens its tray when activation or readiness fails. There is no compatibility contract between installed versions: a tray that cannot read monitoring state written by another version starts empty, and user data (configuration, identities, setup ownership) keeps the fields a version does not understand. A new update or switch waits briefly for the update gate and then refuses as busy; a superseded plan fails its own id and token check. Never edit state snapshots by hand.

Known limitation: `use` for a version built before the stable ingress path existed runs that version's own coordinator, which does not replace the stable file, so the newer ingress stays in place (both speak capture-v1) and doctor reports `mismatch`.

Cleanup is the only payload removal. It keeps the selected version, the newest installed stable release (a payload without the dev marker, so `use` can always return to it), the original and target of a running transaction and payloads leased by a running process; it removes every other payload, including older dev builds and older stable releases, and deletes update folders that no pending transaction uses. It retries busy versions later. There is no need to stop a session merely to reclaim disk space.

## Development builds and stable updates

Local development builds use the reserved version range PATCH >= 9000 (for base 0.1.8: 0.1.9001 and up) so they never collide with stable release folders or block a stable update. Stable packaging refuses the range, and a published release in the range is never offered. While a dev build is selected, update checks, tray discovery and staging compare stable offers with the dev build's base version recorded in its `release.json` build metadata (an unmarked dev-range payload counts as MAJOR.MINOR.0). A stable release newer than that base is offered and installs normally; the dev build is cleaned up automatically once it is no longer selected.

The dev channel, packaging, the install/use procedure and the cleanup of the legacy unmarked trial payloads 0.1.9 and 0.1.10 are described in [Development builds](development.md#development-builds). Dev packages never go into releases: they stay under artifacts/dev-builds/ and are installed only by scripts/install-dev.ps1 (which runs `bell-tower update --from`) with the maintainer's authorization.

A switch that is interrupted leaves updates/pending.json behind; the next switch replaces it. If the selection ended on a version you do not want, run `bell-tower use VERSION`.

## One-time migration from the legacy executable

A legacy installation has a full application at its registered bell-tower.exe path. That file can be held open by the tray, a runtime manager, or launch command. Establishing a launcher at the identical path may need one planned window after sessions finish naturally. Bootstrap replacement in a future release can likewise need maintenance; routine compatible payload updates do not.

A separate installation directory is an alternative: extract the new complete release there, retain the existing data root, preview setup from the new root launcher, and deliberately refresh owned paths. Existing sessions may still have cached old hook/module paths; retain the old installation until those sessions naturally end. Do not replace or delete a locked legacy executable, stop an agent/backend, or bypass trust to complete migration. Source builds and unsupported layouts receive this manual guidance instead of self-replacement.

## Maintainer release checklist

1. Verify the authenticated account, repository identity/visibility, and intended origin. Review outgoing tracked files and history; keep runtime data, private integration backups, test output, caches, and generated packages ignored. Establish main without rewriting history.
2. Select an unpublished version and synchronize Directory.Build.props and vscode/package.json. Never reuse/move a public tag. Run locked restore, Release build/test, JavaScript tests, formatting, package creation, and scripts/update-acceptance.ps1.
3. The first acceptance baseline is current source compiled separately with fixture version 0.1.7; it proves two compiled versions and the new layout/process contracts, not historical compatibility with the legacy executable-only 0.1.7. On later releases, CI downloads the previous official stable version as the baseline. Locally pass -BaselineArchive to test that real package.
4. Commit and push main, observe validation, then push the matching version tag. The release workflow validates the exact tag and downloads the already validated artifact for publication; its publisher alone receives contents-write permission.
5. The maintained notes for 0.2.0 are in [release-notes-0.2.0.md](release-notes-0.2.0.md); the workflow only generates notes with --generate-notes, so paste or replace the body. Independently download all four public assets, verify hashes/contracts and the `.sig` with the openssl command above, extract and run --version and --distribution-info through the launcher, and check update --check against isolated data. Confirm the latest stable endpoint and record release/workflow links plus actual evidence before declaring the release complete.

Packaged acceptance uses disposable hidden Windows consoles, a fixture authenticated loopback backend (no model calls), a real dedicated runtime manager, a live fake agent/launch process, and isolated state. It exercises version activation, reconnection, event delivery, state preservation, stopped-tray activation, and a second package installed with `update --from` without a setup rerun, with hooks delivered through the stable ingress. The fixture terminates only its own processes during cleanup. Existing authenticated provider/host acceptance gaps remain documented separately.
