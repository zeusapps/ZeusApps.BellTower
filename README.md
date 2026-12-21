# Bell Tower

A personal Windows tray app that alerts when Claude Code or Codex needs attention in VS Code terminals or Windows Terminal. Session names and colors connect the terminal badge, attention strip, and the application window's Sessions page. It runs independently of WorkLog, OpenSpec, and personal Claude mods.

## Build and run

Requires the SDK in global.json for development. Packaged Windows x64 releases include the runtime.

```powershell
dotnet restore --locked-mode
dotnet build -c Release --no-restore
dotnet test -c Release --no-build
node --test vscode/service.test.js vscode/focus.test.js
./scripts/format.ps1 -Verify
./scripts/package.ps1
```

Download a [Windows release](https://github.com/zeusapps/ZeusApps.BellTower/releases), or run the root executable in artifacts/releases/bell-tower-0.1.8-win-x64 after packaging:

```powershell
./bell-tower.exe setup --desktop --apply
```

Then open a new **Claude** or **Codex** profile from VS Code or Windows Terminal's menu. PowerShell invokes the agent directly and starts Bell Tower separately. You can also run `Start-Codex -Name 'codex support' -Silent` from a new shell. Omit `--apply` from setup to review the files and extension action first.

Add profiles for a project with `./bell-tower.exe setup --desktop --project 'D:\Code\ZeusApps.BellTower' --apply`. This adds **Claude (ZeusApps.BellTower)** and **Codex (ZeusApps.BellTower)** with that working directory. Generic Windows Terminal profiles start in your home folder.

Session functions accept `-Executable PATH` and `-AgentArguments @(...)`. The optional `bell-tower launch` command remains available for custom workflows. Setup preserves unrelated hooks and refuses to replace an existing unowned Claude status line. New agent sessions need their normal trust flow; Codex requires reviewing /hooks. No personal configuration is installed by the build or tests.

See [installation](docs/installation.md), [architecture](docs/architecture.md), and [observed compatibility](docs/compatibility.md). See the [validation record](docs/validation.md) for completed checks and the remaining live agent/host acceptance work.

Code organization and formatting follow the [development conventions](docs/development.md), using WorkLog's command-per-class approach with System.CommandLine.

## Attention behavior

- Completion waits 20 seconds. Permission requests are provisional until a supported signal confirms that a person is needed (Claude's permission prompt notification, or the verified Codex owning-runtime approval status) and then use a 5-second grace that counts the provider's own delay; automatically approved requests never alert. A session with no supported signal (Codex without a verified owning runtime, or Claude with no permission prompt notification observed) shows a silent \"possibly waiting for approval\" chip after 15 seconds, with no sound, reminder or escalation and never labelled confirmed. Question dialogs stay questions. Questions and terminal failures remain immediate.
- Background subagent/workflow/monitor activity suppresses completion, while foreground questions remain visible.
- Left-click requests focus and at once silences that wait's sound and speech (the chip stays); successful navigation from the chip, or from the window's Go to session, hides only its timer for the current wait, silences that wait's reminders and moves it to Idle in the window; the chip stays. Right-click dismisses the chip.
- The application window (tray **Open Bell Tower** or a double-click on the tray icon) has a Sessions page that groups live sessions as Needs you, Working and Idle, with a detail view for manual name, change, color and checkout editing and native-title controls, and pages for Sound, Reminders, Strip, Terminals, Updates and About.
- Successful edits, patches and literal new-change commands update each Claude Code or Codex session's title independently; read-only OpenSpec inspection never renames a session. Bell Tower titles and native user titles take precedence. [Session identity](docs/session-identity.md) covers evidence tiers, history recovery, checkout, color/reset, native names (both clients; Claude Code through the hook session title) and provider limits; the [capability matrix](docs/compatibility.md#session-identity-capability-matrix) states what is supported, restricted or unverified per client.
- Branch and linked-worktree names are supplementary context, shown in a chip's detail card and the application window.
- OpenSpec change progress is read from the session's change `tasks.md` (working checkout first, then the planning root and the launch directory; no `openspec` process) for both clients. It shows as "N of M tasks" with a bar and the current section, `Planning`, `All tasks checked` or `Archived`, in a chip's detail card, as a short `N/M` in the `+N` list, and in the window's session cards and detail view. A change that is not found shows nothing. Ticking a task updates it within a refresh pass without pulsing or reordering the chip.
- The strip is a WPF window that never takes keyboard focus and follows the Windows light or dark setting. Chips show a reason icon, `name · reason · HH:mm:ss` on one line, in a row or a column (Strip page). It never wraps: when chips do not fit the screen they step down to a compact (icon, name, short timer) and then a minimal (icon, short name) density, and the rest go behind a `+N` element. Time is elapsed waiting for that reason, including the completion grace. A bell handle shows the count, drags the strip and, when clicked, collapses it to the bell or expands it. Hovering a chip, `+N` or the collapsed bell opens a detail card with client, name, reason, time, branch and worktree, change progress, reminders played and navigation quality, and Go to session, Dismiss and Open in window. Appearing waits and reminders pulse once; animation is off when Windows animation effects are off or in a remote session. The strip keeps its nearest screen corner fixed as it grows.
- Bundled default tones distinguish permission, question, completion and error. Choose a custom WAV or the classic chime on the Sound page, or restore event tones with `bell-tower tone --reset`.
- A completion or question that arrives while its session's VS Code or Windows Terminal window is in front and you used the keyboard or mouse within the last 2 minutes still shows its chip and pulse, but its sound is held back. If it is still open after 5 minutes it is announced then (also when you are idle or in another window), and its reminders count from that announcement. Permission waits and errors always sound at once. A tray restart drops a pending held-back announcement. See [attention reminders](docs/attention-reminders.md).
- Startup restores existing waits silently. Voice can be disabled independently of chimes; Mute suppresses all alert audio.
- Unresolved live attention repeats while the current Windows interactive session is idle: first after five minutes, then every ten minutes, with a five-minute inactivity threshold and three-reminder cap. The window's **Reminders** page configures the shared policy for Claude and Codex. Reminders reuse the same reason tone, respect Mute/Voice/microphone rules, and are not replayed after restart. See [attention reminders](docs/attention-reminders.md).

Audio tests use silent substitutes. Test sound only plays when explicitly invoked in the running application.

The Sound page includes **Suppress voice while microphone is active** (enabled by default). Bell Tower checks shared-mode capture sessions on active capture endpoints and keeps notification tones while suppressing speech when a stream is active. Exclusive-mode capture may be missed; Remote Desktop sessions and probe failures are reported as unknown and suppress speech. `doctor` reports the current state and scope. Disable the option to restore the existing Voice/Mute behavior.

The Sound page's **Notification volume** list (Off, 10% to 100% in 10% steps) and `bell-tower volume [off|10..100]` (no value prints the current one) set one level for every alert from Claude Code and Codex: tone, speech, test sound and reminders. Bell Tower sets its own per-app volume before each alert so the alert sounds like your device at the lower of that level and its master volume; it never changes or unmutes the master volume, and a muted device stays silent. Off, the default, leaves volume alone; after a level was applied, the first alert at Off in the same tray run restores Bell Tower's own volume to 100%, but a switch to Off made while the tray is not running, or across a tray restart, keeps the last applied per-app volume until Bell Tower's Volume Mixer slider is reset. While a level is set, Bell Tower overwrites its own Volume Mixer slider at every alert (choose Off to control it there). A master volume change during a playing alert applies from the next alert. The level is matched to the measured Windows volume curve, so it is approximate on devices whose curve differs, and tone files can differ in loudness. `doctor` shows the setting, the master volume and the level the next alert would use. See [compatibility](docs/compatibility.md).

## Useful commands

```powershell
bell-tower doctor
bell-tower list
bell-tower rename --session "codex:SESSION_ID" --name "working name" --change "change-name"
bell-tower focus --session "codex:SESSION_ID"
bell-tower toggle-voice
bell-tower volume 50
bell-tower exit
```

Use --data-dir PATH or BELLTOWER_DATA_DIR for an independent data directory. The default is %LOCALAPPDATA%/ZeusApps.BellTower. Keep data separate from the executable installation.

The installed tray checks for stable releases automatically. Use **Install update** on the Updates page (the tray menu shows **Update X available** while an offer exists and opens that page) or `bell-tower update`; check the eventual outcome with `bell-tower update --status`. Compatible updates restart the tray and reconnect to running sessions while agents and their existing runtime processes continue. See [release/update operations](docs/releases.md) for verification, switching versions with `bell-tower use`, and the one-time legacy migration.

MCP identity tools, WorkLog integration, and per-repository instruction setup remain deferred in the archived change's [handoff](openspec/changes/archive/2026-10-21-build-standalone-session-attention/handoff.md).
