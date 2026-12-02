# Bell Tower 0.2.1 release notes

A patch release. The previous stable release is 0.2.0 (signed). It changes no contract, hook command, ingress path or setup step.

## What is new since 0.2.0

### A cleared conversation no longer keeps the old title

For Claude Code and Codex alike (one shared rule):

- `/clear` starts a new conversation. A native name carried over from the cleared one is no longer taken for a rename of yours, so it no longer pauses name synchronization or outranks the change the new conversation works on. The name follows new work.
- Bell Tower replaces the carried-over name with the new conversation's name. When there is no work yet, that is the branch name (or the other fallback), written once. A name you set natively in the new conversation is still a rename and pauses synchronization as before.
- Claude Code: the name arrives right after `/clear`, within about a second, through the title output of the cleared session start. Live acceptance on a development build passed.
- Codex: the same rule applies to a thread name read before the first prompt. Whether Codex carries a name over on `/clear` or `/new` is unverified (see Known limitations), so this has not been seen on Codex.
- A session that got stuck under 0.2.0 is not repaired automatically. **Use Bell Tower name** (Sessions page, session details) frees it, for both clients.

### Setup no longer fails intermittently in the Codex hook probe

For Codex (the probe is Codex-only):

- Setup's check of the Codex hook could fail when its local endpoint stopped while a response was still being written. The endpoint now stops without error. Claude Code setup is not affected.

## Upgrading

From 0.2.0, let the installed tray update (or run `bell-tower update`), after verifying the download (see "Verify the download"). No setup rerun and no new Codex trust are needed: the provider hooks of both clients name the stable ingress path, and this release changes nothing there. Sessions that run during the update keep working and use the new ingress from their next event. Monitoring state may start empty after the switch and refills from the next hooks and transcripts. Configuration, manual names, pinned colors and setup ownership are kept.

For a manual install, extract the whole ZIP into a new or empty stable directory, never over a live installation (step 3 of "Verify the download").

## Known limitations

- **Renaming a cleared conversation to exactly the old title (Claude Code and Codex).** The rename is ignored, because it cannot be told from the carried-over copy. Any other name is a normal rename.
- **Title timing after `/clear` (Claude Code).** A busy tray, a stopped tray or paused native-name sync can miss the one-second window. The title then lands at your next prompt.
- **Claude Code title follows new work at the next prompt.** Claude's own title for a conversation changes only at the next prompt after the work starts (an existing limitation, see the 0.2.0 notes).
- **Carry-over on `/clear` or `/new` (Codex).** Whether Codex copies the thread name into the new thread is unverified (source inspection only, no native trial). If it does, the shared rule above applies. If it does not, nothing changes.

## Verify the download

Download the ZIP, its `.sha256`, `bell-tower-0.2.1-win-x64.release.json` and `bell-tower-0.2.1-win-x64.release.json.sig` from the official release.

1. Compare `Get-FileHash -Algorithm SHA256 bell-tower-0.2.1-win-x64.zip` with the `.sha256` file.
2. Check the signature with the public key [release-signing-key.pub.pem](https://github.com/zeusapps/ZeusApps.BellTower/raw/v0.2.1/docs/release-signing-key.pub.pem) (SHA-256 fingerprint of its DER public key: `bc98d65780fa0a68a5f09ee31a5c1a82fd7fd0754d9b959af25daf3d2c4224b2`). A good check prints `Verified OK`:

   ```
   openssl dgst -sha256 -verify release-signing-key.pub.pem -signature bell-tower-0.2.1-win-x64.release.json.sig bell-tower-0.2.1-win-x64.release.json
   ```

3. Manual install only: extract the whole ZIP into a new or empty, stable user-writable directory (for example `%LOCALAPPDATA%\Programs\ZeusApps.BellTower`), then run `bell-tower --version` and `bell-tower --distribution-info` (both report 0.2.1).

The hash proves the file matches what was published. The signature proves the release descriptor, which lists every file hash, comes from the publisher. See [releases.md](https://github.com/zeusapps/ZeusApps.BellTower/blob/v0.2.1/docs/releases.md) for the key fingerprint.
