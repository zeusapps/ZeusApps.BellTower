# Bell Tower 0.2.2 release notes

A patch release. The previous stable release is 0.2.1 (signed). It changes no contract, hook command, ingress path or setup step.

## What is new since 0.2.1

### No more "Access to the path is denied" dialog

For Claude Code and Codex alike (one shared reader and writer):

- The tray could show an unhandled-exception dialog, "Access to the path is denied", when a Claude Code or Codex status line (or a hook) read one of Bell Tower's session files while the tray rewrote it. Bell Tower's state files can now be replaced while they are read, and a reader still sees one complete version.
- If something outside Bell Tower holds such a file (an antivirus scanner or the search indexer, for example), the tray skips that refresh, logs `overview-refresh-failed` and tries again on the next one. It never shows a dialog.

### A session's background color comes back

For Claude Code and Codex, in Windows Terminal and VS Code (the same helper and checks for both):

- While **Title and color native sessions** is on, a session's background color is written again about every 2 minutes. A color that something else reset comes back within about 2 minutes.
- This includes a reset you make by hand: it comes back while the setting is on. To opt out, switch the setting off on the Terminals page, or start a managed launch with `-NoBackground`.
- When the tray gives a title or color back (exit, switching the setting off, or loss of the verified agent or shell), it is now logged as `title-restored`. A managed launch's own color reset at exit is not logged.

## Upgrading

From 0.2.1, let the installed tray update (or run `bell-tower update`), after verifying the download (see "Verify the download"). No setup rerun and no new Codex trust are needed: the provider hooks of both clients name the stable ingress path, and this release changes nothing there. Sessions that run during the update keep working and use the new ingress from their next event. Monitoring state may start empty after the switch and refills from the next hooks and transcripts. Configuration, manual names, pinned colors and setup ownership are kept.

For a manual install, extract the whole ZIP into a new or empty stable directory, never over a live installation (step 3 of "Verify the download").

## Known limitations

- **Background reassertion was observed only for Claude Code in Windows Terminal (a development build).** It has not been observed for Codex or in VS Code, and the `title-restored` log entry on exit has not been observed on any client or host.
- **Windows Terminal settings reload (Claude Code and Codex).** Whether Windows Terminal wipes the colors when it reloads its settings is unverified.
- **A manual color reset comes back (Claude Code and Codex).** That is the intended behavior while the setting is on. Switch the setting off, or use `-NoBackground`, to keep a color you reset.
- **The dialog fix was not seen live (Claude Code and Codex).** The race between a status-line read and a tray write was not reproduced in an installed build after the fix. A regression test proves the fix.
- **Symlinked state or provider settings files (Claude Code and Codex).** A state file or provider settings file that is a symbolic link now makes the write fail with an error, where the link used to be replaced silently by a regular file. Regular files, which are the normal case, are not affected.

## Verify the download

Download the ZIP, its `.sha256`, `bell-tower-0.2.2-win-x64.release.json` and `bell-tower-0.2.2-win-x64.release.json.sig` from the official release.

1. Compare `Get-FileHash -Algorithm SHA256 bell-tower-0.2.2-win-x64.zip` with the `.sha256` file.
2. Check the signature with the public key [release-signing-key.pub.pem](https://github.com/zeusapps/ZeusApps.BellTower/raw/v0.2.2/docs/release-signing-key.pub.pem) (SHA-256 fingerprint of its DER public key: `bc98d65780fa0a68a5f09ee31a5c1a82fd7fd0754d9b959af25daf3d2c4224b2`). A good check prints `Verified OK`:

   ```
   openssl dgst -sha256 -verify release-signing-key.pub.pem -signature bell-tower-0.2.2-win-x64.release.json.sig bell-tower-0.2.2-win-x64.release.json
   ```

3. Manual install only: extract the whole ZIP into a new or empty, stable user-writable directory (for example `%LOCALAPPDATA%\Programs\ZeusApps.BellTower`), then run `bell-tower --version` and `bell-tower --distribution-info` (both report 0.2.2).

The hash proves the file matches what was published. The signature proves the release descriptor, which lists every file hash, comes from the publisher. See [releases.md](https://github.com/zeusapps/ZeusApps.BellTower/blob/v0.2.2/docs/releases.md) for the key fingerprint.
