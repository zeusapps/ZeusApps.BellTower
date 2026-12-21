# Analysis report: quiet-attention-in-place / analysis-001 (final, all groups)

## Review target

- Reviewer / role: analysis-001 / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code / version not exposed to the agent / read-only analysis, effort high / claude-sonnet-5-5
- Date: 2026-12-21 (UTC)
- Change root / assignment: `openspec/changes/quiet-attention-in-place` / analysis-001, finding IDs ANALYSIS-001 to ANALYSIS-020
- Task and requirement references: tasks 1.1-3.2 in [tasks.md](../tasks.md); specs in [specs/](../specs/)
- Scope and relevant neighboring paths: `src/BellTower/Core` (`AlertPolicy`, `InPlace`, `InPlaceSettings`, `ReminderPolicy`, `AppConfig`), `src/BellTower/Hosts` (`Navigator`, `ITerminalNavigator`, `VsCodeNavigator`, `WindowsTerminalNavigator`, `VsCodeWindowOwnership`, `NativeWindowInspector`), `src/BellTower/IO` (`ConfigStore`, `StateStore`), `src/BellTower/Tray` (`TrayApplication`, `AlertEffects`, `AlertSilence`, `UserIdleSnapshot`, `WindowsUserIdleSource`, Shell reminders page), the matching tests, `docs/attention-reminders.md`, `README.md`
- Baseline commit: 4a47f879e92e7672e7dc34df8d0fe5910e23a086
- Implementation identity (before): `head=4a47f87 baseline=4a47f87 files=24 diff=14797dd17375 untracked=6/0786b9bfe0ef`
- Before/after identity: after the analysis the same command printed the same summary line: `head=4a47f87 baseline=4a47f87 files=24 diff=14797dd17375 untracked=6/0786b9bfe0ef`. No unexpected mutation.
- Prior reports / rechecked findings: none

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Architecture, layers | Read the full diff against the layer rules in `docs/development.md` | `InPlace`, `InPlaceSettings`, `AlertPolicy` are in Core with no host, disk or UI code. Host facts come from `ITerminalNavigator.OwningWindow` (Hosts). `AlertEffects` and the window read are in Tray. `ConfigStore` validation is in IO. | Layers hold. No provider-specific code anywhere in the change. |
| Architecture, parity | Looked for provider branches in the new code and tests | No provider name appears in policy code. The owning window is routed by host kind. Codex shared backend is excluded through the existing `NavigationReasons.ForSharedConversation`. Tests use `[Theory]` over provider, plus one mixed test. | No parity gap found. |
| Duplication | Compared the new code with its neighbors | See ANALYSIS-001 (key format copy), ANALYSIS-003 (guard copy in `Navigator`). | Two findings. |
| Simplification | Looked for dead safeguards, double checks, leftovers | See ANALYSIS-002 (dead catch, redundant freshness check) and ANALYSIS-006 (tests). | Findings below. |
| Performance, per-tick foreground read | Read `NativeWindowInspector.Foreground` and the tick (250 ms timer) | Each tick makes 5 native calls and allocates a 256-character `StringBuilder`, even when no episode is due. | Cheap. See ANALYSIS-004 (suggestion). Source observation, not measured. |
| Performance, owning-window query | Read `Navigator.OwningWindow`, `VsCodeNavigator.OwningWindow`, `VsCodeWindowOwnership.Verify`, `WindowsTerminalNavigator.IsAvailable` | The query runs only for a Done or Question episode on its first due tick (the `announced` gate runs first). VS Code reuses the 200 ms registration snapshot and walks process ancestors once. Windows Terminal checks the process identity and enumerates windows once. `Precision` already does comparable work for every chip on every tick. | No problem in cost. One ordering point, ANALYSIS-004. |
| Performance, per-tick allocations | Read `AlertSilence.Episodes()` and `AlertPolicy.PendingHeldBack` | Both build a new `HashSet` on every tick, normally empty. | Trivial cost, fixed together with ANALYSIS-001. |
| Behavior check by reading | Traced `Evaluate` against the specs | Muted at first due: no hold, as before. Muted at the held-back delay: pulse only. Order in the tick: alerts before reminders, so receipt creation moves to the announcement tick. Held key and silence key use the same format. | Matches the specs. No defect found. QA owns functional checks. |
| Tests | Read the new tests against the profile's test rules | See ANALYSIS-006. | Suggestion. |
| Commands | Targeted tests, format verification | Not run. QA runs the full suite in the same worktree at the same time, and a build here could collide with it. The assignment allowed only targeted runs. | Not performed (reason given). Read-only analysis only. |

## Findings

### ANALYSIS-001: Silence set copies the reminder key format and is rebuilt every tick

- Severity: suggestion
- Related task / requirement: 1.3, 2.2
- Locations: `src/BellTower/Tray/AlertSilence.cs:22`, `src/BellTower/Core/AlertPolicy.cs:25`, `:62`, `:75`, `src/BellTower/Tray/TrayApplication.cs:243`, `tests/BellTower.Tests/Tray/AlertEffectsTests.cs` (`SilencedEpisodesAreGivenInTheReminderKeyForm`)
- Observation: `AlertSilence.Episodes()` builds the string `key + "\n" + episode` by hand. This is a copy of `ReminderPolicy.Key`, kept in step only by a test. `AlertPolicy` now also uses three forms for one idea: `s.Key + ":" + s.Episode` for `announced`, `ReminderPolicy.Key` for `held`, and the tuple `(Key, Episode)` stored in the value of `held`. `Episodes()` and `PendingHeldBack` each allocate a new set on every 250 ms tick, although both are almost always empty.
- Proposed improvement and benefit: Let `Evaluate` take `Func<string, string, bool> isSilenced` (key, episode) and pass `alertSilence.IsSilenced`. Add a small `IsSilenced(string key, string episode)` overload to `AlertSilence`. `Episodes()`, its key copy and its test then go. Key `held` by the stored `(Key, Episode)` pair or by `ReminderPolicy.Key` only, and use the same form for `announced`. Return `held.Keys` to `ReminderPolicy` without a copy by keeping `held` keys in a `HashSet` field, or accept `IReadOnlyCollection<string>` there. About 8 lines fewer, one rule in one place, and no per-tick allocation.
- Behavior-preservation risks: Both key forms are in memory only. Changing the `announced` key format has no persisted effect. Tests that call `Evaluate` with a silenced set need the new parameter type (4 uses in `InPlaceTests`).
- Evidence type: source observation
- Verification / measurement plan: Existing `HeldBackEpisodeIsDroppedWithoutSound` (the "silenced" case) covers the behavior after the change. No measurement is needed.
- Relationship: none

### ANALYSIS-002: Dead exception catch and a repeated freshness check in `InPlaceFactsNow`

- Severity: suggestion
- Related task / requirement: 2.2
- Locations: `src/BellTower/Tray/TrayApplication.cs:294-301`
- Observation: (a) `windowInspector.Foreground()` is wrapped in `catch (Win32Exception or InvalidOperationException) { }`. `NativeWindowInspector.Foreground` uses plain `DllImport` calls without `SetLastError`, returns null on failure and throws neither exception. The empty catch guards a path that does not exist. (b) `idleSnapshot.IsFresh(UtcNow, 500 ms)` repeats a check that `userIdle.GetSnapshot()` already made a few lines earlier in the same tick (`WindowsUserIdleSource.GetSnapshot` returns `Unknown` when the observation is older than 500 ms). The reminder call on line 247 passes `idleSnapshot.IdleFor` without this check. Two ways to read the same value in one tick.
- Proposed improvement and benefit: Drop the `try/catch` around `Foreground()`. Read `idleSnapshot.IdleFor` under the lock without the extra `IsFresh`, as line 247 does. About 7 lines fewer. The method then reads: foreground handle, idle value, facts.
- Behavior-preservation risks: For (b) `IsFresh` also rejects an idle value that is negative or above `MaximumIdleFor`. The Windows source cannot produce those values. A fake source in a test could; no test relies on it. The `catch` in `OwningWindowOf` is not part of this finding. It is needed, because an exception there would escape after `announced.Add` and the alert for that session would be lost for the tick.
- Evidence type: source observation
- Verification / measurement plan: Build and run `InPlaceTests` and `AlertEffectsTests`. A functional check stays with the user's live check (task 4.2).
- Relationship: none

### ANALYSIS-003: `Navigator.OwningWindow` copies the guard of `Precision`

- Severity: suggestion
- Related task / requirement: 2.1
- Locations: `src/BellTower/Hosts/Navigator.cs:39-46`
- Observation: `OwningWindow` and `Precision` repeat the same three conditions: attachment not ended, process identity verified, host kind known. `FocusAsync` repeats the same checks again with its own failure reasons. `OwningWindow` adds one more condition (not a shared conversation). The identity check calls `ProcessProbe.Identify` in each member.
- Proposed improvement and benefit: Add `private ITerminalNavigator? Verified(Attachment? attachment)` returning the host or null, and use it in `Precision` and `OwningWindow`. The shared-conversation check stays in `OwningWindow`. About 4 lines fewer and one place for the rule when the host guard changes.
- Behavior-preservation risks: None if `FocusAsync` is left alone (it needs distinct reasons). `ClickReasonTests` stubs throw in `Precision` and `OwningWindow` for a shared conversation. They keep passing, because the shared check still comes first.
- Evidence type: source observation
- Verification / measurement plan: `ClickReasonTests`, `OwningWindowTests` and `VsCodeWindowNavigationTests`.
- Relationship: none

### ANALYSIS-004: The foreground window is read on every tick, and the costly owning-window query runs before the cheap facts

- Severity: suggestion
- Related task / requirement: 2.2
- Locations: `src/BellTower/Tray/TrayApplication.cs:243` and `:291-302`, `src/BellTower/Core/AlertPolicy.cs:72-73`, `src/BellTower/Core/InPlace.cs`
- Observation: `InPlaceFactsNow()` reads the foreground window (5 native calls, one 256-character buffer) and the idle value on all ticks. Only the first due tick of a Done or Question episode needs them. Inside `Evaluate`, `InPlace.Decide(facts.OwningWindow(s), ...)` evaluates its first argument eagerly. The owning-window query (VS Code: process ancestor walk; Windows Terminal: process identity and window enumeration) therefore runs for an episode when the user is away or idle, where the cheap idle test already decides "not in place". Observed by reading, not measured. One query per episode, so the effect is small.
- Proposed improvement and benefit: Make the facts lazy: `InPlaceFacts(Func<long?> Foreground, Func<TimeSpan?> Idle, Func<SessionState, long?> OwningWindow)`, or build the facts only when `Evaluate` meets the first candidate. Test idle and foreground first, and call `OwningWindow` last. Result: no native calls on the common tick, and no process walk when the user is idle.
- Behavior-preservation risks: `InPlace.Decide` can stay a pure function (it is tested as one). The change is in the call order only. Keep the "unknown means not in place" rule.
- Evidence type: source observation, performance hypothesis for the cost (not measured)
- Verification / measurement plan: Optional. A stopwatch around `InPlaceFactsNow()` on an idle tick would show microseconds. Do not add a benchmark. If the developer judges the cost negligible, dismiss this finding.
- Relationship: none

### ANALYSIS-005: `AlertPolicy.Collect` is now used only by tests

- Severity: suggestion
- Related task / requirement: 1.3
- Locations: `src/BellTower/Core/AlertPolicy.cs:28-29`, about 30 test call sites
- Observation: `TrayApplication` no longer calls `Collect`. It stays as a one-line wrapper over `Evaluate` for existing tests. The PM accepted this and the wrapper holds no policy copy. Recorded for completeness only.
- Proposed improvement and benefit: None now. If those tests are touched later, move them to `Evaluate` and delete the wrapper and its `new()` settings allocation.
- Behavior-preservation risks: none
- Evidence type: source observation
- Verification / measurement plan: none
- Relationship: accepted by the PM (ledger, 2026-12-21T11:33Z). No action needed.

### ANALYSIS-006: Three tests repeat behavior that another test covers or that is a documented limitation

- Severity: suggestion
- Related task / requirement: 1.3 (profile "Tests" rules)
- Locations: `tests/BellTower.Tests/Core/InPlaceTests.cs:122` (`StillInTheSameWindowAfterTheDelayStillAnnounces`), `:180` (`RestartedPolicyDoesNotAnnouncePreviouslyHeldEpisode`), `:190` (`ChangedSettingsApplyToTheNextDecision`)
- Observation: (a) `StillInTheSame...` repeats the first `[Theory]`, which already announces at the delay with `Facts(session, true)` and a question reason. (b) `RestartedPolicy...` tests the documented limitation "a tray restart drops the pending hold". The assertion exercises the existing `due <= startedAt` rule. The profile says no tests for documented limitations. (c) `ChangedSettings...` checks only that the `settings` argument of one call is read, which `Evaluate` makes obvious by its signature, and the first `[Theory]` already checks the delay boundary with the default.
- Proposed improvement and benefit: Remove (a) and (b). Remove (c), or keep it if the developer wants one check that a non-default delay is used. About 40 lines fewer. The spec scenario "Tray restart before the announcement" keeps its coverage through the existing silent-restore behavior.
- Behavior-preservation risks: none for product code
- Evidence type: source observation
- Verification / measurement plan: Run `InPlaceTests` after the removal.
- Relationship: none

### ANALYSIS-007: Doc comment on `AlertKind.HeldBack` contradicts the effects code

- Severity: suggestion
- Related task / requirement: 1.3, 2.2
- Locations: `src/BellTower/Core/AlertPolicy.cs:10` (summary of `HeldBack`), `src/BellTower/Tray/AlertEffects.cs:21-23`
- Observation: The enum comment says `HeldBack` means "pulse the chip, no audio". `AlertEffects` adds no pulse for it (the chip pulses by appearing) and only logs. A reader of the enum would expect a pulse from `Pulses`. This is a concrete contradiction between two rules, not a style point.
- Proposed improvement and benefit: Change the comment to "The episode appeared while the user is in place: no audio; the chip pulses as it appears." One line.
- Behavior-preservation risks: none
- Evidence type: source observation
- Verification / measurement plan: none
- Relationship: none

## Re-verification

Not applicable. This is the first analysis report of the change.

## Assessment and limitations

- Result: the change is sound for architecture and parity. Shared policy is in Core, host facts are in Hosts, `AlertEffects` is a thin Tray mapper, and no provider-specific policy copy exists. The cost of the per-tick foreground read and the owning-window query is small. I found no correctness defect and no critical or warning finding. Seven suggestions follow; ANALYSIS-001, -002 and -006 remove the most code. ANALYSIS-005 is a note with no action.
- Not run: targeted tests and the verify-only format check (reason in the table). Nothing was measured; the performance points are source observations and are labeled so.
- The README bullet and the section in `docs/attention-reminders.md` state the same rules in two places. Task 2.3 asked for both, so I did not raise it.
- The identity before and after the analysis is the same. My only write is this report.
- Decisions for the orchestrator: triage the suggestions. A fix round for any of them is optional under the profile's rule that gaps and style alone do not need a round.
