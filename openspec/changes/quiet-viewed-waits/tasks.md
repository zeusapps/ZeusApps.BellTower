# Tasks

## 1. Shared viewed policy

- [ ] 1.1 Add `SessionState.IsViewed` and exclude viewed episodes from `ReminderPolicy`'s active set; verify with a Claude Code/Codex theory that a viewed, due, idle-gated episode schedules and plays no reminder and loses its escalation record, and that a new episode after it reminds normally
- [ ] 1.2 Update `SessionPresentation.GroupOf`, `WaitingSince` and `Headline` so a viewed wait (confirmed or unverified) is grouped as Idle and shows its reason without elapsed time; verify with a provider theory, and that an unviewed wait is unchanged

## 2. Navigation source

- [ ] 2.1 Replace `hideTimer` with `NavigationSource` (`Chip`, `Window`, `Cli`) in `TrayApplication.Navigate` and `NavigationOutcome.ApplyViewed`. Chip and Window mark the episode viewed on success or a permanent limit, Cli never does, and the notice anchor follows the source. Wire the window's Go to session to `Window`. Verify with the existing `NavigationOutcome` tests extended to the source, as one theory
- [ ] 2.2 Update `docs/attention-reminders.md` and the README attention section to say that navigating to a wait from its chip or the window silences its reminders and moves it to Idle; verify by reading the changed paragraphs

## 3. Acceptance

- [ ] 3.1 Build, run the full test suite and `openspec validate quiet-viewed-waits --strict`; all pass
- [ ] 3.2 Live check on a dev build with one Claude Code and one Codex session: click a waiting chip, then stay idle past the reminder delay; no reminder plays, the chip stays without a timer, and the window lists the session under Idle; repeat with Go to session from the window; a new wait brings the timer, sound and Needs you back
