# Analysis report: reassert-session-background / ANALYSIS-2

## Review target

- Reviewer / role: code-analyzer subagent / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.353 / subagent in auto mode / claude-opus-5-5
- Date: 2026-12-19T21:52:40Z
- Change root / assignment: `openspec/changes/reassert-session-background` / ANALYSIS-2
- Task and requirement references: tasks 1.1, 1.2, 1.3 and 2.1 in [tasks.md](../tasks.md); requirement "Change-driven terminal presentation" in [specs/session-identity/spec.md](../specs/session-identity/spec.md); design decisions 1 to 5 in [design.md](../design.md). User decision 2026-12-19 in [findings.md](findings.md): a managed launch's own exit reset in `BellTower.psm1` is deliberately not logged, so it is not treated as a gap here.
- Scope and relevant neighboring paths: in scope: `src/BellTower/Hosts/TerminalTitlePump.cs`, `tests/BellTower.Tests/Hosts/PresentationSchedulerTests.cs`, `docs/session-identity.md`, `docs/compatibility.md`. Neighbors read: `src/BellTower/Hosts/TerminalTitleService.cs`, `src/BellTower/Hosts/IsolatedTerminalPresentationWriter.cs`, `src/BellTower/Hosts/TerminalPresentationResolver.cs`, `src/BellTower/Core/NativePresentation.cs`, `src/BellTower/Cli/SyncTitleCommand.cs`, `src/BellTower/IO/CheckoutCache.cs`, `src/BellTower/IO/GitReader.cs`, `src/BellTower/Hosts/WindowsTerminalNavigator.cs`, `src/BellTower/Tray/TrayApplication.cs` (refresh tick), `docs/development.md`.
- Baseline commit: bb0fd68 (HEAD), uncommitted dirty tree on the four scoped paths.
- Implementation identity (before): `./scripts/review-identity.ps1 -Baseline bb0fd68 -Paths src/BellTower/Hosts/TerminalTitlePump.cs tests/BellTower.Tests/Hosts/PresentationSchedulerTests.cs docs/session-identity.md docs/compatibility.md`: HEAD bb0fd68d165265de48410b2bc24ef6fb9b816b68; manifest `M docs/compatibility.md`, `M docs/session-identity.md`, `M src/BellTower/Hosts/TerminalTitlePump.cs`, `M tests/BellTower.Tests/Hosts/PresentationSchedulerTests.cs`; tracked diff SHA-256 63763086b40e99d48d87873f84933ef5fd2b66dbe1a0f1725159480c54a2137d; no untracked files. Summary: `head=bb0fd68 baseline=bb0fd68 files=4 diff=63763086b40e untracked=0/e3b0c44298fc`.
- Before/after identity: after the analysis the same command printed `head=bb0fd68 baseline=bb0fd68 files=4 diff=63763086b40e untracked=0/e3b0c44298fc`. Identical; no unexpected mutation. The only write is this report.
- Prior reports / rechecked findings: none. ANALYSIS-1 (`analysis-001.md`) was cancelled before it started.

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Architecture: one shared path | Inspection of `TerminalTitlePump.RefreshAsync`, `TerminalPresentationResolver.Resolve`, `NativePresentation`, `TerminalTitleService.Apply(desired)` | The reassertion is three lines in the pump loop (`TerminalTitlePump.cs:94-98`) plus `SucceededAt` (`:29`, `:119`). It has no branch on provider, host kind or managed/adopted. Every write, reassertion included, goes through the resolver (provider, host kind `vscode`/`windows-terminal`, liveness and setting) and then the helper, which repeats those checks under the `presentation` lock (`TerminalTitleService.cs:19-37`). | Pass. Claude Code and Codex, managed and adopted sessions, Windows Terminal and VS Code share the one path. No provider-specific policy was added. |
| Architecture: mixed simultaneous sessions | Inspection | `destinations` is keyed by `AttachmentId` (`:83-87`). Each `Destination` has its own `Desired`, `Successful`, `SucceededAt` and backoff. `desired` is computed per session from that session's identity and attachment, so its `Shell` comes from its own attachment. A reassertion clears only that destination's receipt. | Pass. Each destination is rewritten independently, with its own palette and shell. See the assessment for a test-adequacy note for QA. |
| Performance: Git children | Inspection of `CheckoutCache.ReadAsync`, `SyncTitleCommand`, `TerminalTitleService.Apply(desired)` | The pump reads the shared tray `CheckoutCache` (`TrayApplication.cs:84`) once per session on every tick (`TerminalTitlePump.cs:81`), before the reassertion decision and independent of it. The cache TTL is 5 s (`CheckoutCache.cs:19`). The helper's `--desired` mode (`SyncTitleCommand.cs:29-37`) calls `Apply(desired)`, which runs no `GitReader`. | Confirmed statically: a reassertion starts no Git child. Git reads happen on the existing tick-and-TTL schedule whether or not a reassertion is due. That schedule predates this change and is unchanged. |
| Performance: helper count per interval | Inspection of `IsolatedTerminalPresentationWriter`, refresh cadence (`TrayApplication.cs:262-267`, 2 s) | Each due destination starts one `sync-title --desired` helper (one process per write, timeout 3 s). Writes run sequentially inside one `RefreshAsync`. Steady state: N live presented destinations produce N helpers every 2 minutes (12 destinations: 6 helpers a minute, as the design says). Unchanged ticks within the interval start nothing. | Bound as designed. Clustering after a tray start: see ANALYSIS-022 (hypothesis, not measured). |
| Performance: restore logging | Inspection of `RestoreUnpresentedAsync` | `restored` is computed against `owner`, the records listed at the start of this pass (`:164`, `:184-185`). On a 30 s retry of a partly failed owner, shells already given back are no longer listed, so `title-restored` is not repeated on each retry. | No log flood. The pump also logs `title-restored` when the helper drops a record because its shell is dead and nothing was written (`TerminalTitleService.cs:75-78`). The orchestrator noted and accepted this in the ledger (2026-12-08 note). The code names no shell, so the extra line cannot mislead about a live tab. No finding. |
| Simplification | Inspection of the reassertion block | `TerminalTitlePump.cs:94-98` clears `Successful` so that the check at `:99` falls through, and `:106` clears it again before the write. | ANALYSIS-020. |
| Simplification: two mechanisms for one job | Repository search for other title-write paths | `WindowsTerminalNavigator.RepairTitle` (`:60`, `:70-90`) starts `sync-title --session` (legacy helper mode), which runs `TerminalTitleService.Apply(string key)` (`:91-115`). That method is a second copy of the resolver policy and reads Git uncached in the helper (`GitReader.cs:26-38`, up to four `git` children). It applies to Windows Terminal only. | ANALYSIS-023 (pre-existing neighbor, made more redundant by this change). |
| Duplication: tests | Inspection of the 5 new tests against the existing ones | The new provider theory (reassertion and no Git read) checks a different behavior from `FreshUnchangedTicksLaunchNoWriterOrGitAndChangedIdentityWritesOnce`. `FailedRewriteFallsIntoBackoffAndASuccessRestartsTheInterval` checks the interval restarting after recovery, not the backoff schedule that `FailedTargetBacksOffAndLogsAtMostOnceAMinuteAndChangesResetRetry` covers. The two restore-log tests check a full and a partial give-back, which task 1.3 names separately. | No redundant tests. Parity is a provider `[Theory]` where the provider can matter, and there is one mixed-provider test. |
| Complexity | Inspection | The change adds one constructor parameter with a default, one field, one property and two `if` blocks. The interval is injectable in the same way as `clock` (design decision 2). | Proportional. No new types, timers or options. |
| Docs (task 2.1) | Diff reading of `docs/session-identity.md` and `docs/compatibility.md` against the code | The interval, the shared path, the opt-outs, the unverified Windows Terminal settings reload, the logged `title-restored` and the unlogged managed exit reset are all present. One condition is inaccurate for managed sessions. | ANALYSIS-021. |
| Format / build | `dotnet format ... --verify-no-changes` | Not run. `global.json` pins SDK 10.0.115 with roll-forward disabled and only 10.0.116 is installed. The assignment says static analysis is enough. | Not performed. DEV-2 reported a green targeted class in a scratch copy (ledger). |

## Findings

### ANALYSIS-020: The reassertion block can be one condition, with no early receipt mutation

- Severity: suggestion
- Related task / requirement: 1.1; design decision 1
- Locations: `src/BellTower/Hosts/TerminalTitlePump.cs:94-102` and `:106` at the reviewed identity
- Observation: the reassertion clears `target.Successful` (`:97`) only so that `target.Successful == desired` at `:99` turns false. The write section then clears it again at `:106`. As a result the receipt is changed in two places, and the reader has to follow the mutation to see that "due" means "write now".
- Proposed improvement and benefit: replace `:94-102` with one gate, keeping the comment:
  ```csharp
  // The terminal cannot be read back, so an unchanged success is written again once per interval in case something reset it.
  var due = target.Successful != desired || clock() - target.SucceededAt >= reassertInterval;
  if (!due || clock() < target.Next)
  {
      continue;
  }
  ```
  This saves about 4 lines. The receipt is then mutated only in the write section (`:106`, `:118`).
- Behavior-preservation risks: none found. `Next` is reset to `default` on every success and on every change of `desired`, so a due destination with a successful receipt is never blocked by `Next`. A failed destination has `Successful == null` and keeps the existing backoff in both forms. The interval check is the same comparison.
- Evidence type: source observation
- Verification / measurement plan: the existing tests `UnchangedPresentationIsWrittenAgainOnceAfterTheReassertionIntervalWithoutGit`, `FailedRewriteFallsIntoBackoffAndASuccessRestartsTheInterval` and `FailedTargetBacksOffAndLogsAtMostOnceAMinuteAndChangesResetRetry` stay green without changes.
- Relationship: none

### ANALYSIS-021: The session-identity docs make managed-session reassertion depend on the native setting

- Severity: suggestion
- Related task / requirement: 2.1; spec "Change-driven terminal presentation" (managed and adopted sessions)
- Locations: `docs/session-identity.md:73` (new bullet: "While native title and color presentation is on, ... for each live verified session ... managed and adopted sessions"); code: `src/BellTower/Core/NativePresentation.cs:24`, `:32-33`
- Observation: `NativePresentation.GrantsPresentation` is false for any attachment with `ManagedTitle`, so the **Title and color native sessions** setting does not apply to a managed launch. A managed session's presentation, and so its reassertion every 2 minutes, continues with the setting off. The bullet starts with "While native title and color presentation is on" and in the same sentence says the behavior covers managed sessions, so the docs state a condition the code does not apply. The opt-out sentence in the same bullet is correct (setting for adopted sessions, `-NoBackground` for a managed launch). A user who switches the setting off to keep a hand-made color in a managed tab would still see it overwritten.
- Proposed improvement and benefit: change the opening condition to something like "While Bell Tower presents a session (a managed launch, or an adopted session with **Title and color native sessions** on)". This is a one-line docs edit and matches the code and the opt-out sentence.
- Behavior-preservation risks: none (docs only).
- Evidence type: source observation
- Verification / measurement plan: read the corrected sentence against `NativePresentation.GrantsPresentation`.
- Relationship: none

### ANALYSIS-022: After a tray start, reassertions are clustered into one refresh, not spread out as design decision 4 says

- Severity: suggestion
- Related task / requirement: 1.1; design decision 4; proposal "Cost"
- Locations: `src/BellTower/Hosts/TerminalTitlePump.cs:71-138` (sequential writes in one refresh), `:119` (`SucceededAt = clock()`); `src/BellTower/Tray/TrayApplication.cs:262-267` (2 s tick, no overlapping refresh); `openspec/changes/reassert-session-background/design.md` decision 4
- Observation: a new tray process starts with an empty `destinations` map. Its first refresh writes every live destination one after another, so all `SucceededAt` values fall within that one refresh. Every 2 minutes after that, they come due in the same tick or the next one, so the pump starts N helpers back to back inside one `RefreshAsync`. While it runs, `Update` skips new refreshes, so a title change for another session waits for the burst. Design decision 4 ("Each destination has its own `SucceededAt` ... rewritten at different times") holds only for sessions that started after the tray did. The average rate is the same as designed: N helpers per 2 minutes, no Git child.
- Proposed improvement and benefit: no code. Add jitter only if the installed check (task 3.2) shows a visible delay. That fits the project's no-overengineering rule. Optionally correct decision 4 to say that sessions present when the tray starts are rewritten together, once per interval.
- Behavior-preservation risks: none for the wording change.
- Evidence type: performance hypothesis (not measured). The estimate assumes about 0.1 to 0.3 s per self-contained helper start, attach and write. That gives roughly 1 to 4 s of burst per interval with 12 sessions. The upper bound is the 3 s helper timeout per destination, but a failing destination is in backoff and is not reasserted.
- Verification / measurement plan: optional, bounded, during task 3.2. With the installed build and 4 or more live sessions, restart the tray, then read two consecutive groups of helper starts about 2 minutes apart (for example from process-creation timestamps of `sync-title`). Record the elapsed time of one burst. Do not add a benchmark.
- Relationship: none

### ANALYSIS-023: The Windows Terminal title repair is a second, Git-reading write path that duplicates the resolver (pre-existing neighbor)

- Severity: suggestion
- Related task / requirement: 1.1 (reassertion now repairs a wiped title); AGENTS.md parity (shared policy, thin adapters)
- Locations: `src/BellTower/Hosts/WindowsTerminalNavigator.cs:60`, `:70-90` (`RepairTitle`); `src/BellTower/Cli/SyncTitleCommand.cs:12`, `:25-28` (`--session`, "legacy helper mode"); `src/BellTower/Hosts/TerminalTitleService.cs:91-115` (`Apply(string key)`, "Compatibility path for older callers"); `src/BellTower/IO/GitReader.cs:26-38`
- Observation: when Windows Terminal tab selection times out, the navigator starts `sync-title --session <key>`. That helper re-derives the presentation in `TerminalTitleService.Apply(string key)`, a second copy of the attachment, setting, host and liveness rules in `TerminalPresentationResolver`. It reads Git uncached in the helper (up to four `git` children per call) instead of using the tray's shared `CheckoutCache`. Only Windows Terminal has it; VS Code relies on the pump. With this change the pump already rewrites the unchanged title for every presented session every 2 minutes through the shared path, so the repair is now a second mechanism for the same job. Size: about 20 lines in the navigator, about 25 in `TerminalTitleService` and the `--session` option and branch in `SyncTitleCommand`. No test references `RepairTitle` or `sync-title --session`.
- Proposed improvement and benefit: in a separate change (outside this change's tasks), remove `RepairTitle`, `TerminalTitleService.Apply(string key)` and the `sync-title --session` mode. This removes one duplicated copy of the presentation rule, a host-specific write path and an uncached Git read.
- Behavior-preservation risks: after a selection timeout, the title would be repaired within the reassertion interval (up to about 2 minutes) instead of immediately, so a second click in that window may also fall back to window focus. Today that click already falls back to window focus with the timeout logged. Check that no installed launcher or script calls `sync-title --session`. The repository search found only the navigator.
- Evidence type: source observation
- Verification / measurement plan: repository search for `sync-title` callers. The existing navigator and title-service tests stay green.
- Relationship: none. This is pre-existing and not introduced by this change. Triage may defer it.

## Re-verification

No existing IDs were assigned for recheck.

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| none | n/a | n/a | n/a |

## Assessment and limitations

The implementation of tasks 1.1 to 1.3 is minimal and keeps to the design. The reassertion reuses the existing write path, validation, helper, backoff and failure logging, and has no provider, host or launch-mode branch. Simultaneous Claude Code and Codex destinations are rewritten independently. A reassertion starts no Git child. The `title-restored` log follows the narrowed decision: it is logged when at least one shell of an owner was given back, including after a partial failure, and is not repeated on retries. The managed exit reset is not logged, by user decision, and is not reported.

Recommendations: ANALYSIS-020 and ANALYSIS-021 are small and cheap to apply in this change. ANALYSIS-022 needs no code. ANALYSIS-023 is a pre-existing cleanup for a separate change.

Observation for QA (not an analyzer finding; no test requested): `Register` in `PresentationSchedulerTests` gives every session the test process as its shell. In `SimultaneousProvidersAreRewrittenEachWithTheirOwnPresentation`, both destinations therefore have the same `Shell`, so the test can check per-attachment and per-provider separation but cannot tell whether a write went to another session's shell. That is part of the wording of task 1.2 ("their own palette and shell"). Static inspection shows the shell is taken per attachment, and QA may judge whether the test is enough.

Not performed: build, test and format verification (SDK pin; static analysis per the assignment), any measurement (ANALYSIS-022 is a hypothesis), and installed or live checks (task 3.2 is outside this scope). Unexpected writes: none. Identity is unchanged before and after.
