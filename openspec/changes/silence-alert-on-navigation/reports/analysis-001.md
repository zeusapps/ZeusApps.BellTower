# Analysis report: silence-alert-on-navigation / round 1

## Review target

- Reviewer / role: crew:code-analyzer / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code (version not exposed to the agent) / subagent, auto mode / claude-sonnet-5-5 (profile setting: sonnet, effort high)
- Date: 2026-12-20 22:17 UTC
- Change root / assignment: `openspec/changes/silence-alert-on-navigation` / final review, analysis-001 (IDs ANALYSIS-001 to ANALYSIS-020)
- Task and requirement references: tasks 1.1-1.4; requirements "Navigation silences the session's alert" and "Silencing is limited to one episode" in [spec](../specs/attention-notifications/spec.md); [design](../design.md); [handoff](handoff-build-1.md)
- Scope and relevant neighboring paths: `src/BellTower/Tray/AlertSilence.cs`, `src/BellTower/Tray/TrayApplication.cs`, `src/BellTower/Tray/AudioQueue.cs`, `src/BellTower/Tray/AudioItem.cs`, `src/BellTower/IO/StateStore.cs` (reminder scheduling), `tests/BellTower.Tests/Tray/AlertSilenceTests.cs`, `tests/BellTower.Tests/Tray/ReminderPlaybackTests.cs`, `README.md`, `docs/installation.md`
- Baseline commit: b072bdec70452a4e6bc9b051e31643cf0c894af3
- Implementation identity (before): `Summary: head=b072bde baseline=b072bde files=6 diff=13920ce52de7 untracked=2/015117e1443f` (tracked diff SHA-256 13920ce5...; matches the expected line)
- Before/after identity: the same summary line after the analysis. No unexpected mutation.
- Prior reports / rechecked findings: none

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Design decisions | Read the diff, `Navigate`, `IsCurrentAlert`, `AudioQueue.Run/Play` | The mark is set at `TrayApplication.cs:442`, before `await navigation.FocusAsync` (line 443). `IsCurrentAlert` (line 385) is the only validity callback (passed at line 105). `AudioQueue`, `IAudioSink` and the sink are unchanged. | Holds. No new cancellation path. |
| Parity / duplication | Read `AlertSilence`, grep for provider names in the change | The mark is keyed by session key and episode only. No `claude` or `codex` branch in product code. One provider theory in the test. | Holds. One shared policy. |
| Entry points | Read `Navigate`, `ISessionActions`, `SessionsViewModel`, line 121-122 | Chip, card Go to session (`stripModel` first delegate) and window (`key => Navigate(key, Window)`) all reach `Navigate`. CLI does not. | Matches the spec scope. |
| Combined item behavior | Read `AudioQueue.Play` | `Cancelled` uses `!items.Any(valid)`; `SpeechCancelled` uses `items.Any(!valid)`. | Matches the "combined announcement loses only its speech" scenario. No code needed. |
| Thread safety | Read `AlertSilence` | `ConcurrentDictionary<string,string>`, write on UI thread, read on audio thread. | Correct and the simplest fit. A plain dictionary would race. |
| Performance | Source reading only | `IsSilenced` is one lock-free dictionary lookup plus one string compare, run before the existing check. For reminders the existing check starts a bounded fresh idle probe (`CurrentIdle`) on each poll, so a silenced item now returns before that probe. | Hypothesis, not measured. The added cost is far below the 20-30 ms poll interval. No measurement is needed. |
| Simplification | Searched for leftovers, second mechanisms, dead guards | `Silence(string key, string? episode)` guard is live: `SessionState.Episode` is `string?`. The test-helper line in `ReminderPlaybackTests.cs:309` is required because the helper skips the constructor, as for `idleGate`. | Nothing to remove, except the points in the findings below. |
| Tests | Read `AlertSilenceTests` | One theory, provider-parameterized, one behavior. | Fits the profile rules. See ANALYSIS-003. |
| Format | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <4 changed .cs files>` | exit 0 | Passed. Build and tests not re-run (developer reports 2012 passed; no code changed since). |

## Findings

### ANALYSIS-001: Reminders for a silenced episode are issued and counted but never sound

- Severity: warning (low effect: only after a failed navigation)
- Related task / requirement: 1.2, 1.3; requirement "Silencing is limited to one episode", scenario "Navigation fails"; design Risks
- Locations: `src/BellTower/Tray/TrayApplication.cs:387-390` (check), `:442` (mark); `src/BellTower/IO/StateStore.cs:35-54` (reminder scheduling); spec lines 33-35; design line 48
- Observation: the mark covers the whole episode and `IsSilenced` ignores the item kind. After a click, `AdvanceReminders` keeps issuing reminders while the episode stays unviewed (this is the failed-click case). Each one is recorded in the receipts, uses up one of `MaxPerEpisode`, pulses the chip and keeps escalation eligible. Its audio is then dropped at `IsCurrentAlert`. The spec says the episode "stays unviewed and eligible for reminders" and the design says "reminders stay eligible, so the wait is not lost". This is true for scheduling. It is not true for sound: after a failed click no reminder for that episode ever plays. A successful click is not affected, because the viewed mark already stops reminders.
- Proposed improvement and benefit: pick one of two simple options and let the orchestrator decide.
  - Option A (no code, recommended): reword the spec scenario and the design risk to say that the reminders stay scheduled and visible (chip pulse), but their sound is silenced with the episode. The docs already say "that wait's sound" is silenced, so they stay as they are.
  - Option B (small code): drop the mark again when the result is a failure that leaves the episode unviewed (`!result.Success` and not a stated permanent limit). A `Forget(key, episode)` method is needed. This conflicts with the design line "The result of navigation does not change the mark", and it reopens a 20-30 ms race for audio still playing at the time of failure. It adds code and a rule for a rare path.
- Behavior-preservation risks: Option A has none. Option B changes what a failed click means for reminder sound and needs a test.
- Evidence type: source observation
- Verification / measurement plan: Option A needs a read of the reworded text only. Option B would need one extra assertion in the existing theory.
- Relationship: none

### ANALYSIS-002: The field is declared in the middle of the class

- Severity: suggestion
- Related task / requirement: 1.2
- Locations: `src/BellTower/Tray/TrayApplication.cs:383` (field), fields block at lines 16-69
- Observation: `alertSilence` sits between two methods. All other `TrayApplication` fields, including the other `= new()` ones, are in the field block at the top of the class.
- Proposed improvement and benefit: move the one line next to `idleGate` or `policy` (lines 47-55). Benefit: the field is found where a reader looks; zero behavior change. Skip it if the orchestrator does not want a fix round for it.
- Behavior-preservation risks: none. The helper `UninitializedApplication` sets the field by name, not by position.
- Evidence type: source observation
- Verification / measurement plan: build and the verify-only format command.
- Relationship: none

### ANALYSIS-003: One test assertion repeats another

- Severity: suggestion (optional)
- Related task / requirement: 1.1
- Locations: `tests/BellTower.Tests/Tray/AlertSilenceTests.cs:22-23`
- Observation: `Alert($"{provider}:two", "e1")` and `Alert($"{other}:one", "e1")` both check one rule: a different key is not silenced. The code compares the whole key and has no provider branch, so the second assertion proves nothing more. The profile's test rule is one test per behavior.
- Proposed improvement and benefit: drop the `other` variable and the second assertion, or keep it as the readable parity check. The gain is 2 lines. This is a judgment call; keeping it is also acceptable.
- Behavior-preservation risks: none.
- Evidence type: source observation
- Verification / measurement plan: run the test class.
- Relationship: none

## Re-verification

None. This is not a recheck.

## Assessment and limitations

- The change holds the design: one small shared type, one added early return in the existing validity check, the mark set before navigation is awaited, no change in the audio queue or sink, no provider branch. Size is minimal (a 20-line type, 7 lines in the tray).
- No duplication, leftover or second mechanism found. No architecture drift: the type depends on `AudioItem`, which is a `Tray` type, so `Tray` is the right layer and `Core` is not.
- The mark map is never cleaned. It holds one short pair per session key and the design accepts this; raised as nothing.
- Performance is a source-reading hypothesis. The added work per poll is one dictionary lookup; no measurement was made or is advised.
- Not performed: the live audio check (task 2.2, the user's), build, full tests (no code changed since the developer's passing run).
- Decision needed: ANALYSIS-001, Option A or B (or accept the behavior as it is and fix the wording).
