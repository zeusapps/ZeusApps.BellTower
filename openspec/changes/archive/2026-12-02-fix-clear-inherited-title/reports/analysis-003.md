<!--
Saved by the orchestrator verbatim from the reviewer's returned text.
Reviewer: code-analyzer subagent. Client: Claude Code 2.1.334 (Agent SDK subagent, non-interactive). Model: claude-opus-5-5.
Refusal: the client refused the analyzer's native write to reports/analysis-003.md (known client restriction, see docs/agent-workflow.md#known-client-restrictions).
-->

# Analysis report: fix-clear-inherited-title / round 3 (task 3.4)

## Review target

- Reviewer / role: code-analyzer subagent / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.334 (`claude --version`), Agent SDK subagent, non-interactive mode, model `claude-opus-5-5`
- Date: 2026-12-02T20:50Z to 2026-12-02T21:05Z
- Change root / assignment: `openspec/changes/fix-clear-inherited-title`, code-analyzer review of task 3.4. Reserved IDs for new findings: ANALYSIS-021..ANALYSIS-040 (ANALYSIS-021 and ANALYSIS-022 used)
- Task and requirement references: task 3.4 in [tasks.md](../tasks.md); design decision 7 and the first risk line in [design.md](../design.md); requirement "Cleared conversations do not inherit a native user title" (bounded-wait sentence), scenarios "Claude conversation cleared after Bell Tower named it" and "Name not ready within the bounded wait" in [specs/session-identity/spec.md](../specs/session-identity/spec.md)
- Scope and relevant neighboring paths: `src/BellTower.Protocol/HookOutput.cs`, `src/BellTower/Tray/TrayApplication.cs` (`Tick`, `RefreshOverview`), `tests/BellTower.Tests/Providers/HookOutputTests.cs`, `docs/session-identity.md`. Neighbors read: `src/BellTower.Ingress/Program.cs`, `src/BellTower/Sessions/ClaudeNameService.cs`, `src/BellTower/Core/SessionPresentation.cs`, `src/BellTower/Sessions/IdentityResolver.cs`, `src/BellTower/IO/CheckoutCache.cs`, `src/BellTower/Sessions/IdentityHistoryReader.cs`, `src/BellTower/IO/StateStore.cs`, `src/BellTower/Setup/ProviderSettingsEditor.cs`, `docs/development.md`, `docs/hook-ingress.md`, `docs/session-titles.md`
- Baseline commit: 2605b07
- Implementation identity: `./scripts/review-identity.ps1 -Baseline 2605b07 -Paths src tests docs` in the main checkout before the analysis: HEAD 2605b07b95cd, manifest `M docs/session-identity.md`, `M src/BellTower.Protocol/HookOutput.cs`, `M src/BellTower/Tray/TrayApplication.cs`, `M tests/BellTower.Tests/Providers/HookOutputTests.cs`, tracked diff SHA-256 c6877e215a7ec927d64dbc4e49c665624d46a511f9c519d7c4c40e60c5db2aef, no untracked files. Summary `head=2605b07 baseline=2605b07 files=4 diff=c6877e215a7e untracked=0/e3b0c44298fc`. The review worktree printed the same summary.
- Before/after identity: after the analysis the same command in the main checkout printed `head=2605b07 baseline=2605b07 files=4 diff=c6877e215a7e untracked=0/e3b0c44298fc`. The runs match and the target did not change.
- Prior reports / rechecked findings: [analysis-001.md](analysis-001.md), [analysis-002.md](analysis-002.md); no recheck assigned

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Architecture | Compared the change with `docs/development.md` and `docs/hook-ingress.md` | The polling stays in `HookOutput` (Protocol), which already owned reading the tray's presentation snapshot. `Ingress/Program.cs` still only calls `HookOutput.For` after the capture is spooled, so the capture is queued before the wait as design decision 7 requires. The wake-up is a scheduling change inside `TrayApplication.Tick` and publishes nothing new. No Git, identity or lock work moved into the ingress, and no new cross-process signal was added. | Responsibilities kept. No finding |
| Complexity (`sleep` injection) | Inspection of `HookOutput.cs:21-58` | `Action<TimeSpan>? sleep` follows the project rule "inject a clock or time provider". The default is `Thread.Sleep`, and only the cleared-start branch calls it. The loop is bounded at 10 polls of 100 ms. `now + waited` advances the staleness clock; with a 30 s staleness and a 1 s bound, plain `now` would behave the same, but the expression is harmless. Extracting `Title` removed the duplicated JSON-writing block from the try body. | Proportionate. No finding |
| Complexity / correctness of the wait condition | Inspection of `HookOutput.Title`, `ClaudeNameService.Prepare`, `SessionPresentation.NativeName` | The loop waits for a fresh snapshot *with a name*, while design decision 7 says "when no fresh snapshot exists". The two differ only when the tray publishes a snapshot without a name for the new key. For a cleared start the new identity has synchronization enabled by default, the carried-over title is ignored, and a fallback write is allowed once, so `Prepare` returns a name. The difference is not reachable in normal use. | No finding; noted for the orchestrator |
| Tray wake-up: cost per tick | Inspection of `TrayApplication.cs:231-236` | `live` is already materialized. The added work is one `Any` over a `HashSet` and one `ToHashSet` of the live keys every 250 ms tick: O(n) with n the number of live sessions (a handful). | Negligible (source observation, not measured). No finding |
| Tray wake-up: repeated full passes | Inspection of `Tick` and `RefreshOverview` | `nextOverview = now` fires only on the tick that first sees a key, because `liveKeys` is rebuilt every tick. Ended sessions drop out of the set, so a resumed session wakes once again, which is wanted. If a pass is already running, the gate skips but `nextOverview` stays in the past, so the pass runs at the first tick after `refreshing` clears. If the tick throws after `liveKeys` was updated, `nextOverview` still stays in the past. The first tick after tray start marks every session new, which changes nothing because `nextOverview` starts at its default. At most one extra full pass per newly seen session; no loop. | Bounded. No finding |
| Simpler alternatives to `liveKeys` | Considered: `contexts` keys, presentation-file existence, a hook-to-tray signal, a shorter overview interval | Using `contexts` keys would need no new field, but a failing pass (`overview-refresh-failed`) leaves keys absent, which would force a full pass every 250 ms tick. Checking snapshot files adds disk I/O per tick. A hook signal adds a cross-process mechanism, which design decision 7 lists only as a fallback. A shorter interval multiplies Git and transcript work for every session. | `liveKeys` is the simplest. No finding |
| Performance of the pass that publishes the new session | Inspection of `RefreshOverview` (`TrayApplication.cs:336-381`), `CheckoutCache`, `IdentityResolver`, `StateStore.Drain` | The pass writes snapshots one session at a time, in `state.Sessions` order. The state is a `Dictionary` read from the snapshot JSON, so a new key usually comes last. Before reaching it, the pass refreshes the history, the Git context (5 s checkout cache, 30 s worktree cache) and, for Claude, the process checkout of every other live session. | ANALYSIS-021 (performance hypothesis) |
| Hook latency | Inspection; Claude hook `timeout = 3` in `ProviderSettingsEditor.cs:131` | Worst-case cleared start: ingress base cost (documented p99 about 140 to 250 ms) plus 1 s plus at most one 100 ms poll. Each missing-file poll throws and catches one `FileNotFoundException`, about 10 per second, which costs little next to the sleeps. Startup, resume and prompts take the unchanged path. | Within the 3 s timeout. No finding |
| Path not covered by the bound | Inspection of `Ingress/Program.cs` | With no tray running, a cleared start waits the full second and only then starts the tray (`HookTrayStart.TryStart` runs after the output). This happens only after a manual tray exit, since after sign-in the first hook is `startup`. | Rare path. Under the robustness scope this needs at most a one-line known limitation, not code. No finding |
| Parity | Inspection | The wait is Claude-only because only Claude has a `sessionTitle` hook output (already the case before this change). The tray wake-up applies to new sessions from both providers through shared code, so Codex sessions are also presented within one tick. | No parity gap introduced |
| Duplication / tests | Inspection of `HookOutputTests.cs` | Three new tests cover the three task 3.4 acceptance points. The `UserPromptSubmit` row of the new `OtherStartsAndPromptsNeverWait` theory repeats the existing `"missing"` row of `AMissingSnapshotNoPublishedNameOrACodexSessionYieldsNeutralOutput`, with an extra no-wait assertion. | ANALYSIS-022 |
| Build / tests | `dotnet build -c Release --no-restore`; `dotnet test -c Release --no-build --no-restore --filter "FullyQualifiedName~HookOutputTests"` in the review worktree | Build succeeded, 0 warnings; 17 passed, 0 failed | Passed |
| Format | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include` on the three changed C# files, in the review worktree | Exit code 0 | Passed |
| Live timing | Not performed | Needs the user's tray and live Claude sessions, which the safety rules forbid | Not performed |

## Findings

### ANALYSIS-021: The pass the wake-up starts presents the new session last

- Severity: suggestion
- Related task / requirement: task 3.4; design decision 7 and its risk line; scenario "Claude conversation cleared after Bell Tower named it"
- Locations: `src/BellTower/Tray/TrayApplication.cs:234-236` (wake-up), `src/BellTower/Tray/TrayApplication.cs:342-355` (`foreach (var session in live)` … `IdentityPresentationStore(paths).Save`)
- Observation: the wake-up starts the overview pass on the tick that drains the new capture. The pass then saves snapshots one session at a time, in `state.Sessions` order, and a newly seen key usually comes last (the dictionary is read back from the state JSON in insertion order). Before the new session's snapshot is written, the pass awaits history, Git (`IdentityResolver.RefreshAsync`; the checkout cache lasts 5 s against a 2 s cadence, so roughly every other or third pass spawns Git per distinct directory) and, for Claude, the process checkout read of every other live session. The cleared session itself shares its directory with the conversation it replaces, so its own Git context is usually cached. Its delay is therefore mostly the other sessions' work. The risk line names only an already running pass as the way to miss the bound; with several sessions, a fresh pass can also miss it.
- Proposed improvement and benefit: measure first. If cleared starts miss the bound with the usual number of sessions, iterate the pass with the newly seen keys first: compute them in `Tick` from the previous `liveKeys` and pass them to `RefreshOverview`, or order `live` by that set for the loop only. That is about three lines and no new mechanism. The new session's snapshot then waits for one session's work instead of all of them. If measurement shows the bound is met, change nothing.
- Behavior-preservation risks: only the loop order changes. `views.Cards(live, …)` and `contexts` and `progress` are keyed by session, so the Sessions page order and content stay the same. A running pass is still not interrupted (the existing known limitation stays).
- Evidence type: performance hypothesis from source observation; not measured
- Verification / measurement plan: one bounded manual trial by the orchestrator or user with the dev build and the usual 3 to 6 live sessions: run `/clear` a few times and check whether the title replaces the carried-over one at the cleared start, not at the next prompt. Alternatively, compare the presentation snapshot's `at` with the capture time of the cleared `SessionStart` in an isolated data directory. No benchmark or new test.
- Relationship: extends the risk line of design decision 7; no earlier finding

### ANALYSIS-022: Duplicate neutral-output case for a prompt without a snapshot

- Severity: suggestion
- Related task / requirement: task 3.4 test; project rule "one test per behavior"
- Locations: `tests/BellTower.Tests/Providers/HookOutputTests.cs:49` (`[InlineData("missing")]`), `tests/BellTower.Tests/Providers/HookOutputTests.cs:88-97` (`OtherStartsAndPromptsNeverWait`, `UserPromptSubmit` row)
- Observation: both run a Claude `UserPromptSubmit` with no snapshot and assert `{}`. The new row also asserts that the hook does not wait, so it is a strict superset of the old row.
- Proposed improvement and benefit: delete the `"missing"` `InlineData` row: one line, one fewer test case, no other code (that case has no branch in the test body). The `"no-name"` and `"codex"` rows stay.
- Behavior-preservation risks: none. "Missing snapshot gives neutral output at a prompt" stays covered by the new theory.
- Evidence type: source observation
- Verification / measurement plan: `dotnet test -c Release --no-build --no-restore --filter "FullyQualifiedName~HookOutputTests"` passes with one fewer case
- Relationship: none

## Re-verification

None assigned.

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| — | — | — | not performed (no recheck assigned) |

## Assessment and limitations

Task 3.4 is implemented with small, proportionate means. The hook waits only at a Claude `SessionStart` with source `clear`, for at most 10 polls of 100 ms, and the time source is injected. Protocol keeps ownership of reading the snapshot and the ingress still spools the capture first. The tray's wake-up is one set comparison per tick and starts at most one extra full overview pass per newly seen session, with no repeat loop. The obvious alternatives are either more costly or loop on a failing pass. Both layers keep their responsibilities under `docs/development.md`, and the wake-up serves Claude and Codex sessions alike.

Recommendations: ANALYSIS-021 is a hypothesis about ordering within the pass. Act on it only if the live check shows cleared titles still arriving at the next prompt with the usual number of sessions. ANALYSIS-022 is an optional one-line cleanup of a test.

Decisions for the orchestrator, not raised as findings:

- With no tray running, a cleared start waits the full second before the ingress starts the tray. Under the robustness scope this is at most a one-line known limitation.
- `docs/session-titles.md` (line 48) still describes the title at "start or resume" with no mention of `clear` or the bounded wait. QA can judge whether it needs alignment with `docs/session-identity.md`.

Not performed: live timing with the user's tray and sessions (forbidden by the safety rules). Building and testing ran only in the review worktree. There were no unexpected writes; the client refused the write of this report, so the text was returned inline.
