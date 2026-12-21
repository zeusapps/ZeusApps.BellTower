# Design

## Context

See proposal.md for the motivation and the specs for the behavior.

- `AlertPolicy.Collect` (Core) runs on each tray tick. It returns each episode whose `NotificationDue` has passed, once per episode. A completion becomes due 20 seconds after it becomes eligible, and a question becomes due at once. `TrayApplication` puts each returned episode in the audio queue and pulses its chip. The policy's memory is in-process, so a tray restart starts from an empty set, and restored waits are silent.
- `ReminderPolicy.Advance` creates an episode's reminder receipt on the first tick that sees it actionable, unviewed and verified-live. The first reminder comes `InitialDelayMinutes` later, and only when input has been idle for `IdleThresholdMinutes`.
- `AlertSilence` (Tray) records the episodes that navigation from Bell Tower silenced. The audio thread drops their items.
- `IWindowInspector.Foreground()` (Hosts) gives the foreground window. The navigators already verify a session's owning window. For VS Code, `VsCodeNavigator` uses a fresh bridge registration and `VsCodeWindowOwnership`. For Windows Terminal, `WindowsTerminalNavigator` uses the attachment's `HostTarget.WindowHandle`, checked against the live window process.
- `IUserIdleSource` (Tray) gives the time since the last keyboard or mouse input. Reminders already use it.

## Goals / Non-Goals

**Goals:**
- One shared decision of "in place", in Core, fed by host facts. The decision is the same for Claude Code and Codex.
- No new state on disk.

**Non-Goals:**
- No exact-terminal or exact-tab match. Matching the owning window is enough, as the user decided.
- No change to the VS Code extension, to the provider adapters or to the permission and error timing.
- No held-back announcement after a tray restart (see Risks).

## Decisions

1. **The in-place decision is a pure function in Core.** Its inputs are the session's verified owning window handle (or none), the foreground window handle (or none), the input idle time (or unknown) and the recent-input window. It returns true only when both handles are known and equal, and the idle time is known and below the window. It needs no clock and is trivial to test. *Alternative:* have each host compute "in place". That would duplicate the input rule per host.

2. **The owning window comes from the navigators, read-only.** Add a query to the navigator interface that returns the verified owning top-level window of an attachment without activating anything. VS Code uses the fresh registration and the window-ownership verdict, as navigation does. Windows Terminal uses `HostTarget.WindowHandle` after the existing live-window check. `Navigator` routes the query by host kind, as it routes navigation. A host or session that cannot be verified returns none. That covers the Codex shared backend, unknown hosts and stale registrations. *Alternative:* read `HostTarget.WindowHandle` directly. VS Code attachments do not hold a verified window there, and the check would skip the verification that navigation relies on.

3. **`AlertPolicy` holds episodes back in memory.** When an episode first becomes due, the policy checks it if its reason is Done or Question, and only for that first decision. In place, it records the episode with the current time as held back and returns it as "appeared silently": the chip pulses, no audio plays. On later ticks, a held-back episode that still requires attention and is not silenced is returned for announcement once `now - heldAt >= HeldBackDelay`. Then it plays the normal phrase and tone through the normal queue and mute rules, with a pulse. An episode that stopped requiring attention, was acknowledged, or was silenced by navigation is dropped without sound. The policy needs to know the silenced episodes, so `AlertSilence` (or a read-only view of it) is passed to `Collect`. *Alternative:* persist the hold. The robustness scope allows forgetting live monitoring state on restart, and silent restoration already covers restored waits.

4. **Reminders skip held-back episodes until they are announced.** `ReminderPolicy.Advance` receives the set of episodes that are pending as held back and leaves them out of the actionable set, so no receipt is created. Their receipt is created on the tick of the held-back announcement, so the initial delay counts from it. The idle rule and the cap are unchanged. Reminders off does not touch the held-back path, because the announcement is an alert, not a reminder.

5. **Settings live in a new `InPlace` section of `AppConfig`**, with `RecentInputMinutes` (default 2, 1 to 60) and `HeldBackDelayMinutes` (default 5, 1 to 1440), validated like `ReminderSettings`. They are edited on the Reminders page under their own heading, with a one-line explanation. A missing section reads as the defaults. *Alternative:* add them to `ReminderSettings`. That would wrongly suggest that turning reminders off disables them.

6. **Diagnostics:** the tray log gets one line when an episode is held back and one when its held-back announcement plays or is dropped, with the session key and reason. No user-facing notice is added.

## Risks / Trade-offs

- [Another tab of the same Windows Terminal window, or another editor group of the same VS Code window, counts as in place] → The chip and pulse still show, and the sound comes after the held-back delay. The user accepted this.
- [A tray restart during the held-back delay loses the pending announcement] → The wait is restored silently and reminders pick it up under their idle rule. This is a known limitation, consistent with the robustness scope.
- [The foreground or idle read fails] → The session is treated as not in place and alerts as today. A failure never hides an alert.
- [A combined announcement] → A held-back announcement joins the queue like any alert, so the serialized and count-phrase rules apply unchanged.

## Migration Plan

None. A configuration without the new section reads the defaults, and older versions ignore the section through the existing extension data.
