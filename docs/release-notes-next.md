# Bell Tower release notes (pending entries)

Status: draft entries for the next release, collected as changes land. Nothing is published.

## One application window replaces the tray submenus and the Sessions grid

For Claude Code and Codex alike:

- **Open Bell Tower** (or a double-click on the tray icon) opens one window with the pages Sessions, Sound, Reminders, Terminals, Updates and About. It follows the Windows light or dark setting, and closing it only hides it.
- The Sessions page lists live sessions as cards grouped by Needs you, Working and Idle, with Go to session and a detail view (name, change, color, checkout, native title controls for Codex, connection). The Sessions grid window is gone.
- The tray menu is now short: Open Bell Tower, **Update X available** (only while an offer exists; it opens the Updates page), Mute, Test sound and Exit.

Where each former tray menu item lives now:

| Former tray menu item | Now |
|---|---|
| Sessions | Sessions page |
| Check for updates, Install update, Check for updates automatically | Updates page |
| Mute | Tray menu and Sound page (the same setting) |
| Voice, Suppress voice while microphone is active | Sound page |
| Notification volume | Sound page |
| Notification tone (event tones, classic chime, choose WAV) | Sound page |
| Attention reminders (Enabled, Settings) | Reminders page |
| Title and color native sessions | Terminals page |
| Test sound, Exit | Tray menu (Test sound is also on the Sound page) |

Configuration keys, the CLI and stored data are unchanged.

## A new attention strip

For Claude Code and Codex alike:

- The strip is rebuilt as a window that still never takes keyboard focus and now follows the Windows light or dark setting. It stays on one line, a row by default or a column on the new **Strip** page. When chips do not fit it shrinks them (icon, name and short timer, then icon and short name) and puts the rest behind a `+N` element.
- A bell handle replaces the three-dot grip: drag it to move the strip, click it to collapse the strip to the bell with its count or expand it again. The collapsed state and the nearest screen corner are saved; the strip grows away from the screen edge.
- Each chip has a reason icon. Hovering a chip, `+N` or the collapsed bell opens a detail card (client, branch and worktree, reminders played, navigation quality) with Go to session, Dismiss and Open in window, replacing the tooltip.
- New waits and reminders pulse the chip once. Animation is off when Windows animation effects are off or in a remote session, with a static highlight instead.
- `bell-tower preview` now also writes compact, minimal and detail-card PNGs next to the full-density one. The new `StripOrientation` setting is stored in `config.json` (`horizontal` by default).

## One switching path, a stable ingress path, no legacy badge import

For Claude Code and Codex alike:

- `bell-tower update --from PACKAGE.zip` installs a local package, `bell-tower use VERSION` selects any installed version (newer or older). Automatic cleanup is the only payload removal: it keeps the selected version, the newest installed stable release and versions in use, so `use` can always return to the stable release. `scripts/install-dev.ps1` is now a thin wrapper over them. There is no separate rollback: go back with `bell-tower use VERSION`.
- Provider hooks name one stable ingress file in the data directory. Updates and switches replace its bytes, so a switch changes no hook command, needs no setup rerun and asks Codex for no new trust, and sessions that were already running use the selected version's ingress from their next event. Monitoring state may start empty after a switch and refills from the next hooks and transcripts; configuration, manual names, pinned colors and setup ownership are kept.
- `bell-tower import` (the legacy badge import) is removed.

### One-time step after upgrading to this release

1. Rerun `bell-tower setup --host-bridge --apply` once. It rewrites the owned hook commands of both clients to the stable path and removes the old per-hash images.
2. Trust the changed hooks once in Codex `/hooks`.
3. Restart the Claude Code and Codex sessions that were started before the rerun.

Until you do, `doctor` reports `hookStart.ingressImage` as `per-hash (run setup once)` for the provider whose hooks still name an old image.

### Known limitation

`bell-tower use` for a version built before the stable path existed runs that version's own coordinator, which does not replace the stable ingress file. The newer ingress stays in place (both speak capture-v1) and `doctor` reports `mismatch`.

## Simpler monitoring state

For Claude Code and Codex alike:

- Monitoring state may reset once. The first start of this version after an earlier one can start with empty monitoring state (live sessions, waits and ended-session history) when it cannot read what the earlier version wrote, and refills from the next hooks and the transcripts. Names, colors and change associations are kept, and so are the configuration, reminder and update settings and the setup ownership record.
- There are no backup copies of `state.json` or of identity files any more, and no size budget for `state.json` (ended sessions are still removed beyond 200 or 30 days). Leftover `inbox/`, `*-ingress-revision.json` and `.bak` files are deleted once when the tray starts.
- The `bell-tower event` command and the `inbox/` folder are removed. Hooks write capture envelopes through the ingress, as before. A development executable that is not an installed package installs no hooks.
- The doctor `confirmationCoverage` section no longer reports `ingressImage`, the legacy-image notice or the always-zero `unverified` wait count.
