# Bell Tower 0.2.0 release notes

This is the first release signed by the publisher. The previous stable release is 0.1.11.

## What is new since 0.1.11

### Signed releases and an update control

For Claude Code and Codex alike (the update path is shared):

- This is the first publisher-signed release. Each release carries `bell-tower-VERSION-win-x64.release.json.sig`, an ECDSA P-256 signature over the release descriptor. From 0.2.0 on, the client checks it against the key built into the running version before it reads the descriptor. A missing or wrong signature gives no offer.
- 0.1.11 and older clients do not know the signature. They install 0.2.0 by its SHA-256 hash only. See "Verify the download" for the manual check.
- **Check for updates automatically** is a checkbox on the Updates page. Manual checks and installs work when it is off.
- `update --from` and `use` need no signature.

### One application window replaces the tray submenus and the Sessions grid

For Claude Code and Codex alike:

- **Open Bell Tower** (or a double-click on the tray icon) opens one window with the pages Sessions, Sound, Reminders, Strip, Terminals, Updates and About. It follows the Windows light or dark setting, and closing it only hides it.
- The Sessions page lists live sessions as cards grouped by Needs you, Working and Idle, with Go to session and a detail view (name, change, color, checkout, native title controls, connection). The Sessions grid window is gone.
- The tray menu is now short: Open Bell Tower, **Update X available** (only while an offer exists; it opens the Updates page), Mute, Test sound and Exit.
- The page list uses the Windows 11 navigation style, and page content sits on a raised layer.

Where each former tray menu item lives now:

| Former tray menu item | Now |
|---|---|
| Sessions | Sessions page |
| Check for updates, Install update | Updates page |
| Mute | Tray menu and Sound page (the same setting) |
| Voice, Suppress voice while microphone is active | Sound page |
| Notification tone (event tones, classic chime, choose WAV) | Sound page |
| Attention reminders (Enabled, Settings) | Reminders page |
| Title and color native sessions | Terminals page |
| Test sound, Exit | Tray menu (Test sound is also on the Sound page) |

Moving these items changes no configuration key, CLI command or stored data.

### A new attention strip

For Claude Code and Codex alike:

- The strip is rebuilt as a window that still never takes keyboard focus and now follows the Windows light or dark setting. It stays on one line, a row by default or a column on the new **Strip** page. When chips do not fit it shrinks them (icon, name and short timer, then icon and short name) and puts the rest behind a `+N` element.
- A bell handle replaces the three-dot grip: drag it to move the strip, click it to collapse the strip to the bell with its count or expand it again. The collapsed state and the nearest screen corner are saved; the strip grows away from the screen edge.
- Each chip has a reason icon. Hovering a chip, `+N` or the collapsed bell opens a detail card (client, branch and worktree, reminders played, navigation quality) with Go to session, Dismiss and Open in window, replacing the tooltip.
- New waits and reminders pulse the chip once. Animation is off when Windows animation effects are off or in a remote session, with a static highlight instead.
- `bell-tower preview` now also writes compact, minimal and detail-card PNGs next to the full-density one. The new `StripOrientation` setting is stored in `config.json` (`horizontal` by default).

### Change progress

For Claude Code and Codex alike (it follows the session's change association):

- A session linked to an OpenSpec change shows "N of M tasks", a progress bar and the section of the next open task. The data comes from the change's `tasks.md`, read only when the file changes. No `openspec` process is started.
- The working checkout's copy of the change is read first, then the planning root and the launch directory.
- States: no change or no folder (no row), a change without `tasks.md` ("Planning"), tasks open, all tasks checked ("All tasks checked", never "done") and a change moved to `archive/` ("Archived").
- It shows on the chip detail card, as "13/20" in the `+N` list, on the Sessions page card and in the session detail view.

### Viewed waits go quiet

For Claude Code and Codex alike:

- A wait counts as seen after you open it yourself: a chip click, or Go to session in the application window. `bell-tower focus` does not count.
- A seen wait gets no further reminders. The window lists it under Idle with its reason, and the chip stays in the strip without its timer. A new wait starts fresh.

### Worktree context first, and Codex branch in the name

For Claude Code and Codex alike:

- Chips, strip rows, the Sessions page and managed tab titles show `worktree: <name>  branch: <branch>`, worktree first. Tab titles read from the working checkout from the first write.
- Codex only: when a session works in a checkout whose branch differs from its process folder, the synchronized chat name carries the working branch (`<name> | worktree: <worktree> | branch: <branch>`). The native footer fields still show the process folder (see Known limitations).

### Native chat titles for Claude Code, and Codex loses the directory name (**BREAKING**)

For Claude Code and Codex alike:

- Claude Code sessions now get Bell Tower's name as their native title, so `/resume` lists them by change. The hook ingress returns `hookSpecificOutput.sessionTitle` for `SessionStart` (start, resume) and `UserPromptSubmit`. It is on by default for new and existing sessions. Tested with Claude Code 2.1.332; the minimum version is 2.1.152.
- Both clients follow one rule. Bell Tower writes a native name only when it comes from a Bell Tower manual name or a change association, and never over a native title you set. A `/rename` pauses writes for that session. **Use Bell Tower name** resumes and **Pause native names** stops them, for both clients. `bell-tower native-sync` accepts Claude Code sessions. A session that already has a native title set outside Bell Tower starts paused.
- **BREAKING (Codex):** Codex no longer receives the project-directory fallback name. A Codex session without a change keeps its current native name, so its footer no longer shows the project name.

### Notification volume

For Claude Code and Codex alike:

- Choose **Off** (default) or 10% to 100% in 10% steps on the Sound page, or run `bell-tower volume <off|10..100>` (no argument prints the setting).
- With a level set, each alert (tone and speech) plays at the lower of your level and the Windows master volume. A muted device stays muted. It never boosts above the master volume.
- The level survives updates and `use`. While a level is set, Bell Tower's Volume Mixer slider is overridden at the next alert. `doctor` reports the level and the last applied volume.

### Hook identity fix (ANALYSIS-265, ANALYSIS-242)

For Claude Code and Codex alike:

- A conversation whose first hook cannot identify the agent process keeps one stable placeholder attachment and is upgraded by its next identified hook. This fixes the 0.1.11 regression where a Bell Tower-launched Codex conversation lost its later events (ANALYSIS-265) and the plain Claude Code conversation that created one attachment file per hook (ANALYSIS-242). No restart is needed.

### Simpler session identity

For Claude Code and Codex alike:

- A fork is a new conversation with its own color and normal name rules. It usually shows the parent's change, read from its copied history. It inherits nothing else.
- The newest strong work evidence wins. A branch switch refreshes the shown Git context and does not clear the change or move the checkout. The "retained" checkout is gone.
- A change stored by a build before 0.1.9 is no longer shown. The next work evidence sets it again.

### Hook tray start and doctor

For Claude Code and Codex alike:

- A hook starts a stopped tray through one route (the explorer parent, non-elevated). The scheduled-task fallback is removed, and setup deletes a task left by an earlier version. Exit records your sign-in session, and `bell-tower start` or a new sign-in clears it. If explorer cannot be verified, no tray starts until the next hook or a manual start.
- `doctor` prints each capability as `supported`, `unverified`, `restricted` or `unfinished` with a short reason. The evidence text lives in [compatibility.md](https://github.com/zeusapps/ZeusApps.BellTower/blob/v0.2.0/docs/compatibility.md).

### One switching path, a stable ingress path, no legacy badge import

For Claude Code and Codex alike:

- `bell-tower update --from PACKAGE.zip` installs a local package, `bell-tower use VERSION` selects any installed version (newer or older). Automatic cleanup is the only payload removal: it keeps the selected version, the newest installed stable release and versions in use. `scripts/install-dev.ps1` is now a thin wrapper over them. There is no separate rollback: go back with `bell-tower use VERSION`.
- Provider hooks name one stable ingress file in the data directory. Updates and switches replace its bytes, so a switch changes no hook command, needs no setup rerun and asks Codex for no new trust, and sessions that were already running use the selected version's ingress from their next event. Monitoring state may start empty after a switch and refills from the next hooks and transcripts; configuration, manual names, pinned colors and setup ownership are kept.
- `bell-tower import` (the legacy badge import) is removed.

### Simpler monitoring state

For Claude Code and Codex alike:

- Monitoring state may reset once. The first start of this version can start with empty monitoring state (live sessions, waits and ended-session history) when it cannot read what 0.1.11 wrote, and refills from the next hooks and the transcripts. Names, colors and change associations are kept, and so are the configuration, reminder and update settings and the setup ownership record.
- There are no backup copies of `state.json` or of identity files any more, and no size budget for `state.json` (ended sessions are still removed beyond 200 or 30 days). Leftover `inbox/`, `*-ingress-revision.json` and `.bak` files are deleted once when the tray starts.
- The `bell-tower event` command and the `inbox/` folder are removed. Hooks write capture envelopes through the ingress, as before. A development executable that is not an installed package installs no hooks.
- The doctor `confirmationCoverage` section no longer reports `ingressImage`, the legacy-image notice or the always-zero `unverified` wait count.

## Upgrading: required steps

1. Verify the download (see "Verify the download", steps 1 and 2). Then let the installed tray update (or run `bell-tower update`), or for a manual install extract the whole ZIP into a new or empty stable directory (step 3 of "Verify the download"). Never extract over a live installation. A 0.1.11 client installs this release by hash only.
2. **Rerun `bell-tower setup --host-bridge --apply` once, when you can restart your open Claude Code and Codex sessions.** It rewrites the owned hook commands of both clients to the stable ingress path and deletes the old per-hash images as soon as no hook file names one. A session that was started before the rerun keeps its old hook command, which names a deleted image, so it goes silent after the rerun until you restart it (step 4). This applies to both clients. It also registers the two Claude Code title hooks as synchronous, which native titles need. Until you do, the hooks keep naming the 0.1.11 per-hash image and keep alerting. By the doctor's definition, `doctor` then reports `hookStart.ingressImage` as `per-hash (run setup once)` for that client.
3. Trust the changed hooks once in Codex `/hooks`.
4. Restart the Claude Code and Codex sessions that were started before the rerun. They are silent until you do.

What to expect before the rerun (checked by running the 0.1.11 ingress against a 0.2.0 tray with isolated data, for both clients): attention keeps working. A Claude Code permission request and a Codex permission request that go through the old hooks both reached the 0.2.0 tray as waits. What stays inactive until the rerun is the Claude Code native title, because only the 0.2.0 ingress returns it. The check covered permission requests only, and the `per-hash (run setup once)` doctor state comes from the doctor's definition, not from this check. Rerun setup when the open sessions can be restarted. This check ran the ingress program directly, not through the Claude Code or Codex hook shell.

Cleanup keeps the newest stable release. Once 0.2.0 is selected, cleanup may remove the 0.1.11 payload, so `bell-tower use 0.1.11` is not guaranteed to work.

## Known limitations

- **Switching to an older version (both clients).** `bell-tower use` for a version built before the stable path existed (0.1.11 and older) runs that version's own coordinator, which does not replace the stable ingress file. The newer ingress stays in place (both speak capture-v1) and `doctor` reports `mismatch`.
- **Monitoring state resets once (both clients).** See "Simpler monitoring state".
- **Claude Code title timing.** A title lands at session start or resume, or at your next prompt. If a change is first selected in a session's last reply, the title never lands and `/resume` shows Claude's generated title. The first prompt after a tray restart gets no title. A `/rename` followed by a prompt within about 2 s can be overwritten. Behavior on a Claude Code older than 2.1.152 is unverified.
- **Codex title list.** Codex 0.172.0 lists the thread name in its `/resume` picker according to a reading of its source. There was no live trial.
- **Codex native fields.** Codex's native footer folder and `git-branch` fields keep showing the process folder and its branch. Bell Tower cannot set them per session, so the synchronized name carries the worktree and branch.
- **Codex explicit native names (unfinished).** A Codex name set outside Bell Tower is read only for Bell Tower-owned runtimes and a shared backend, so other Codex conversations have no explicit native-title tier. This is a parity gap, not a proven restriction.
- **Codex shared backend (unfinished).** A click on a plain shared-backend `codex` session states that it cannot reach a terminal and names the two supported routes (the Codex profile and `codex --no-daemon`).
- **Nested Claude Code agent (ANALYSIS-003, ANALYSIS-101).** A nested Claude Code agent started inside a Bell Tower Claude Code session, whose first hook cannot find its process, takes the launch's attachment and its later events are ignored.
- **Elevated Exit (both clients).** After **Exit** from an elevated terminal, a later hook may start the tray again.
- **Forks and change switches (both clients).** If a forked conversation's parent switched branches before the fork, the fork can briefly show an outdated change. Between finishing one change and touching the next in one session, the chip still shows the previous change.
- **Manual testing (both clients).** The live desktop checks and the descoped installed-harness scenarios (soak, bridge faults, alerts and audio) rest on the maintainer's manual testing, with no recorded artifacts. The [capability matrix](https://github.com/zeusapps/ZeusApps.BellTower/blob/v0.2.0/docs/compatibility.md) lists each as unverified or unfinished.

## Verify the download

Download the ZIP, its `.sha256`, `bell-tower-0.2.0-win-x64.release.json` and `bell-tower-0.2.0-win-x64.release.json.sig` from the official release.

1. Compare `Get-FileHash -Algorithm SHA256 bell-tower-0.2.0-win-x64.zip` with the `.sha256` file.
2. Check the signature with the public key [release-signing-key.pub.pem](https://github.com/zeusapps/ZeusApps.BellTower/raw/v0.2.0/docs/release-signing-key.pub.pem) (SHA-256 fingerprint of its DER public key: `bc98d65780fa0a68a5f09ee31a5c1a82fd7fd0754d9b959af25daf3d2c4224b2`). A good check prints `Verified OK`:

   ```
   openssl dgst -sha256 -verify release-signing-key.pub.pem -signature bell-tower-0.2.0-win-x64.release.json.sig bell-tower-0.2.0-win-x64.release.json
   ```

3. Manual install only: extract the whole ZIP into a new or empty, stable user-writable directory (for example `%LOCALAPPDATA%\Programs\ZeusApps.BellTower`), then run `bell-tower --version` and `bell-tower --distribution-info` (both report 0.2.0).

The hash proves the file matches what was published. The signature proves the release descriptor, which lists every file hash, comes from the publisher. See [releases.md](https://github.com/zeusapps/ZeusApps.BellTower/blob/v0.2.0/docs/releases.md) for the key fingerprint.
