# Proposal

## Why

A session's terminal background color sometimes disappears and stays gone while the session keeps running. Bell Tower writes the palette background once and only writes again when the resolved title, palette or destination changes. It never checks the color again, so anything else that resets the terminal's colors leaves the tab uncolored until the next title change. Examples are a `reset` or full terminal reset, a program that sends OSC 111 when it exits, a VS Code window reload or terminal revive, or Windows Terminal applying its settings again. It also can't be told from the log when Bell Tower itself reset a session's colors on purpose.

## What Changes

- The terminal presentation pump writes the presentation it already applied again, for each verified live destination, at a bounded slow interval (default 2 minutes). OSC 11 can't be read back cheaply, so writing it again is how the color is verified. A color that was wiped comes back within one interval, and writing the same values again changes nothing visible.
- The rewrite uses the existing isolated helper and the existing checks on destination, ownership and setting. It applies the same way to managed and adopted sessions, to Claude Code and Codex, and to Windows Terminal and VS Code. Sessions that are failing still use the existing backoff, and the rewrite never replaces it.
- When the tray gives back a session's presentation (resetting its colors with OSC 110/111 and restoring its title), it writes a local log code. A reset the tray made can then be told apart from a reset made by something else. A managed launch's own reset when it exits is not logged.
- The "Change-driven terminal presentation" requirement is relaxed. Unchanged refresh ticks still start no child process, but each destination may be written again once per interval.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `session-identity`: "Change-driven terminal presentation" allows one bounded write again per verified destination and interval, and requires a diagnostic when the tray gives presentation back.

## Impact

- Code: `src/BellTower/Hosts/TerminalTitlePump.cs` (rewrite timing and the restore log code). Possibly a constant or option for the interval. The helper (`sync-title`), the resolver and the native-presentation policy are unchanged.
- Cost: at most one short helper process per live colored session per interval (for example 6 sessions at 2 minutes, which is 3 helpers a minute), with no Git child, because the checkout cache is shared.
- Docs: `docs/compatibility.md` (session background row and the known-limitation wording), `docs/session-identity.md` (color section).
- Both providers and both hosts share the one pump, so the behavior has no provider-specific exception.
