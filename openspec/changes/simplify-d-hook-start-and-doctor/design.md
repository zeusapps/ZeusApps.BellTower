# Design

## Context

See `proposal.md` for the motivation. The rules are in `.agents/roles/project-facts.md`, "Scope of robustness" and "Tests". The inventory is in `docs/handoffs/post-0.1.11-handoff.md`, section F, items 5.6 and 7.1 to 7.5, plus the rest of Area 6.

**Precondition:** `simplify-c-session-identity` is implemented, so the fork entries are already gone from `IdentityHistoryReader.Capabilities`.

**Hook start, at `main` `1c3c499`.** The ingress (`src/BellTower.Ingress`) saves the capture, writes `{}`, then calls `HookTrayStart`. That checks, in order:
1. the tray-instance mutex;
2. the user-stop record (`TrayProcess.SignInToken`: logon session id plus logon time, using the linked limited token when the process is elevated);
3. the update marker;
4. the launcher record (`hook-start/launcher.txt`, with reparse-point and path checks);
5. an exclusive `attempt-<bucket>.lock` per 30-second interval, plus `last-attempt.txt`.

It then calls `TrayProcess.Start`, which creates the tray suspended as a child of `explorer.exe` (`DesktopShell`) and checks its elevation. If that fails, it runs the on-demand scheduled task (`HookStartTask`, created by `HookStartTaskSetup`). A tray started by a hook runs `TrayJobGuard` and records `tray-job.txt` when it refuses its job. `HookStartReporter` shows the route and the refusals.

`HookTrayStartTests` is 965 lines.

## Goals / Non-Goals

**Goals:** one start route with the fewest records that keep the behavior in the spec, and doctor output that states facts rather than repeating the docs.

**Non-Goals:**
- Changing the explorer-parent start itself: the parent attribute, suspended creation, environment block, scrubbed variables and elevation check stay.
- `ProviderHookProbe`, which the `standalone-setup` spec requires.
- Adding logon autostart. The user chose hook start.

## Decisions

### 1. One start route

- Delete `HookStartTask`, the task route in `HookTrayStart` and `HookStartReporter`, `TrayJobGuard` and `tray-job.txt`, and `JobRefusalRecord` with its clearing.
- Reduce `HookStartTaskSetup` to one unregister step that setup apply and setup remove run when a task created by an earlier version exists. Keep its PowerShell unregister script, and remove the registration.

Alternative considered: keep the task fallback for the case where explorer is restarting. Rejected. The next hook retries within the interval, and the fallback doubles the setup and diagnostics surface.

### 2. User stop without the linked token

- **Exit** writes `hook-start/user-stop.txt` containing the current process token's logon session id and logon time.
- A hook compares the record with its own token's values.
- `start` deletes the record. So does a new sign-in, since the values no longer match.
- Remove the linked-token lookup in `SignInToken`.

Known limitation, one line in `docs/hook-ingress.md`: an elevated token and its linked limited token have different logon sessions, so **Exit** and a later hook at different elevation levels don't match, in either direction. For example, the tray's own **Exit** runs non-elevated, so a hook from an elevated terminal may start the tray again (ANALYSIS-002; user decision 2026-11-30: document, no code).

### 3. One attempt record

- Replace the bucketed `attempt-<bucket>.lock` files with `hook-start/last-attempt.txt` holding a UTC timestamp.
- A hook proceeds when the record is missing or older than 30 seconds, and writes it before starting.
- Two hooks racing can both start a process. The second tray exits on the tray-instance mutex, which already happens today.
- Launcher record: accept an absolute path to an existing regular file named `bell-tower.exe`, and drop the per-segment reparse-point walk.

### 4. Doctor as short facts

- **`CapabilityMatrix` rows** become `(surface, provider, state, reason)`. The state is one of `supported`, `unverified`, `restricted` or `unfinished`, and the reason is at most one sentence.
- **`IdentityHistoryReader.Capabilities`** is deleted, because its rows repeated matrix rows (ANALYSIS-001). **The long strings in `DiagnosticsReporter` and the other reporters** are cut the same way, and static fields that repeat a matrix row are dropped (ANALYSIS-009).
- **`docs/compatibility.md`** stays the one place for evidence detail. Each doctor row's surface name matches a row name there, so a reader can look it up.
- **Tests** check states and reasons, not prose.

The rules in AGENTS.md (an honest matrix, restrictions with evidence) are kept: the evidence moves to the doc and isn't lost.

### 5. Harness

- Delete `tools/BellTower.Ingress.Bench` and its solution entry.
- Delete `Isolation/ProductionSnapshot.cs` and `ProductionSnapshotTests`. `ProductionGuard` and `RealEnvironmentExposure` still keep runs off the real installation.
- `LeftoverSweep` keeps only its process sweep. No version of setup registers a task any more, so the harness's scheduled-task sweep and its `schtasks` tool go (ANALYSIS-005; user decision 2026-11-30).
- Run control: Ctrl+C sets a stop flag, ends the run's own sandbox processes, and runs per-instance cleanup and `LeftoverSweep`. Remove the stages beyond that, and cut `RunControlTests` to that behavior.

### 6. Dead code

These are the items of ANALYSIS-005 and -006 listed in the proposal. Delete each item and its own tests.

## Risks / Trade-offs

- **[Trade-off] No tray starts while explorer can't be verified.** → The next hook after 30 seconds retries, and `bell-tower start` always works.
- **[Trade-off] Exit and a hook at different elevation levels don't match.** → One-line limitation. `bell-tower start` and **Exit** from the same kind of terminal still behave as expected.
- **[Risk] Removing doctor prose hides detail someone relied on.** → Each row names its `docs/compatibility.md` surface.

## Migration Plan

The next setup apply or remove deletes a scheduled task left by an earlier version. Leftover `attempt-*.lock` and `tray-job.txt` files are left alone: no version reads them, and switching back to v0.1.11 recreates them anyway (ANALYSIS-011; user decision 2026-11-30).
