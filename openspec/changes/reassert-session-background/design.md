# Design

## Context

`TerminalTitlePump` keeps a `Destination` for each attachment, holding `Desired` and `Successful`. A write runs only when `Successful != desired`. A successful write is never checked again, because OSC 11 is write-only for Bell Tower: reading it back would mean querying through the console and parsing the terminal's reply. Writes go through the isolated `sync-title` helper, one short process for each write. `RestoreUnpresentedAsync` gives presentation back (OSC 110/111 and the prior title) when a session stops resolving, and it logs only failures (`title-restore-unavailable`).

What can wipe the color (see proposal, Why): a terminal reset, OSC 111 sent by another program, a VS Code reload or revive, and possibly Windows Terminal reapplying its settings. None of these is visible to Bell Tower.

## Goals / Non-Goals

**Goals:**
- A wiped background comes back within one interval, the same way for both providers and both hosts.
- A reset the tray made is visible in `bell-tower.log`.

**Non-Goals:**
- Detecting an external reset (OSC 11 query, focus or reload events). The rewrite makes detection unnecessary.
- A user-facing setting for the interval.
- Changing how the color is first applied, or the color on a managed launch before the agent starts.

## Decisions

1. **The rewrite is timed by a receipt timestamp in the pump.** Store the time of the last successful write on `Destination` (`SucceededAt`). When `Successful == desired` and `clock() - SucceededAt >= ReassertInterval`, treat it as due: clear `Successful` and write through the normal path. This reuses the same validation, helper, backoff and failure logging. The alternative was a separate timer and write path, which would duplicate the policy checks. Rejected.
2. **Default interval of 2 minutes, kept as an internal constant** that tests can set through the constructor, the same way they set `clock`. A minute is cheap enough. Two keeps helper starts low with many sessions (12 sessions make 6 helpers a minute) while a lost color still comes back quickly. 30 seconds was rejected as noisy for a rare event.
3. **The rewrite writes the whole desired presentation, including the title Bell Tower owns.** `TerminalTitleService.WriteNative` already keeps the first recorded prior title, so a rewrite never captures Bell Tower's own title as the "previous" one. Writing the same title again also fixes a title an external reset wiped. A color-only rewrite needs no title read. Writing only the background was rejected: it needs a second request shape for the helper, and it gains nothing.
4. **Rewrites are spread out naturally.** Each destination has its own `SucceededAt`, so destinations that started at different times are rewritten at different times. Adding jitter isn't needed.
5. **Restore diagnostic.** Whenever `RestoreUnpresentedAsync` gives back at least one shell for an owner, log `title-restored`, even if another shell of that owner failed. Codes are fixed strings, so no name or path can be logged. Only the tray's give-back is logged. A managed launch resets its own colors on exit in `BellTower.psm1` and stores no restore record, so that reset is not logged (user decision 2026-12-19).

## Risks / Trade-offs

- [The rewrite fights a deliberate user change, for example a user who resets the colors by hand while Bell Tower presentation is on] → The color comes back within 2 minutes. This is consistent with Bell Tower owning presentation while the setting is on. Switching the setting off (or `-NoBackground` for a managed launch) is the opt-out. Record this in the docs.
- [OSC output from the helper lands in the middle of the agent's own output] → This is the same mechanism as today's writes, now more frequent. The escape sequences are written in one console write. Watch for this during the installed check.
- [Windows Terminal settings-reload behavior is unverified] → On 2026-12-19, every tab in one Terminal window lost its color during a background Microsoft Store update that included Terminal (correlation only; see `reports/findings.md`). The fix doesn't depend on it. Note this as unverified in compatibility.md.
- [More helper processes] → These are bounded, as described above. Unchanged ticks inside the interval still start nothing.

## Migration Plan

None. The change is behavioral only, there is no stored data, and sessions get it after the tray restarts.
