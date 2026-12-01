> Saved by the orchestrator. Reviewer: code-analyzer subagent (AN-R1); client: Claude Code 2.1.332, subagent, auto mode; model: claude-opus-5-5. The client refused the reviewer's native write of this report ("The client refused my write of `reports/analysis-001.md`"), so the returned text is saved verbatim below. Known restriction: see docs/agent-workflow.md, Known client restrictions.

# Analysis report: sync-native-session-titles / AN-R1

## Review target

- Reviewer / role: code-analyzer subagent (assignment AN-R1) / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.332 / subagent, auto mode / claude-opus-5-5
- Date: 2026-11-30T20:35Z
- Change root / assignment: `openspec/changes/sync-native-session-titles` / AN-R1
- Task and requirement references: tasks 1.1-5.2 in [tasks.md](../tasks.md); requirement "Shared native chat-name synchronization" in [the delta spec](../specs/session-identity/spec.md); design decisions 1-6 in [design.md](../design.md)
- Scope and relevant neighboring paths: `git diff 0b207ae` over `src`, `tests`, `docs`, `README.md`, plus untracked `src/BellTower.Protocol/HookOutput.cs`, `src/BellTower/Sessions/ClaudeNameService.cs`, `tests/BellTower.Tests/Providers/HookOutputTests.cs`, `tests/BellTower.Tests/Sessions/ClaudeNameTests.cs`. Neighbors read: `src/BellTower/IO/DataLock.cs`, `src/BellTower/IO/CheckoutCache.cs`, `src/BellTower/Core/WorkPolicy.cs`, `src/BellTower/Providers/HookInput.cs`, `src/BellTower/Providers/StatusLineReader.cs`, `src/BellTower.Protocol/BellTower.Protocol.csproj`, `src/BellTower/Tray/TrayApplication.cs` (tick and `RefreshOverview`), `src/BellTower/Sessions/NativeNamePump.cs`
- Baseline commit: 0b207aea8c742fa93a4b5217da9cc51540e82ac2
- Implementation identity (before): HEAD 0b207aea8c742fa93a4b5217da9cc51540e82ac2; 35 files (29 modified, 6 untracked); tracked diff SHA-256 `c29a03b5e941b184eee4a7ed68d6bb22f4621760cc4c35a583743e68f77f46ae`; untracked: `probe-claude-session-title.md` 41952064…, `probe-codex-resume-name.md` c2820ddb…, `HookOutput.cs` 60075776…, `ClaudeNameService.cs` f0f963e2…, `HookOutputTests.cs` fda7557f…, `ClaudeNameTests.cs` cb2c9877…; `Summary: head=0b207ae baseline=0b207ae files=35 diff=c29a03b5e941 untracked=6/1a894a6a28d5`
- Before/after identity: after the analysis `Summary: head=0b207ae baseline=0b207ae files=35 diff=c29a03b5e941 untracked=6/1a894a6a28d5`. Identical; no unexpected mutation.
- Prior reports / rechecked findings: none

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Duplication: per-provider policy | Read `ClaudeNameService.Prepare` against `CodexNameService.Sync` and `NativeNamePolicy` | Both adapters call the shared Core rules (`SessionPresentation.NativeName`, `NativeNamePolicy.Conflict/Pause/RecordIntent/Confirm`). The adapters themselves repeat only about 10 lines of orchestration (lock, get, enabled check, guarded `Update`). The guard on confirmation differs: Codex guards `Confirm` with `NativeSyncEnabled`, the Claude read-back does not | ANALYSIS-001. The repeated orchestration is not worth extracting at this size |
| Duplication: two pause sites | Traced the foreign-title path through `IdentityHistoryReader.Merge` and `ClaudeNameService.Prepare` in the order `TrayApplication.RefreshOverview` runs them | The history reader pauses on every foreign title it reads while sync is enabled. That leaves `Prepare`'s `Conflict` branch reachable only for a `NativeTitle` stored with sync enabled before this build | ANALYSIS-002 |
| Duplication: snapshot contract | Compared `HookOutput.SnapshotPath/For` with `IdentityPresentationStore.FilePath/Read` | The path formula appears twice, and the version check only on the tray side. `Staleness` is now single-sourced (good) | ANALYSIS-003 |
| Simplification: leftovers | Searched callers of `StatusFor` and the status literals | `StatusFor(provider, identity)` ignores `provider` now that the Claude "unfinished" branch has been removed | ANALYSIS-004 |
| Simplification: status texts | Read `NativeNameControl.SetEnabled` and `Prepare` | Two "pending" texts for Claude depending on timing | ANALYSIS-005 |
| Simplification: ownership fields | Read `NativeNamePolicy.Ours/Published/Remember` | `NativeLastName` and `NativePendingName` are always added to `NativeRecentNames`. Still, `NativeLastName` covers identities written by the stable build and names evicted after four pending intents. Dropping it would pause resumed Codex sessions whose list is empty | No finding; keep as is |
| Positive simplification | Diff inspection | `SessionIdentity.Provenance` removes the inline provenance chain from `IdentityPresentationStore`. `UseBellTowerName` collapses to `SetEnabled(true)`. The `nativeSwitches` enablement and the `NotSupportedException` paths are gone | No finding |
| Architecture / layering (docs/development.md) | Checked layer placement | Shared rules sit in `Core` (`NativeName`, `Provenance`, recent names) and adapters in `Sessions/*Name*`. The snapshot reader for the hook lives in `BellTower.Protocol`, which ingress can link (AOT, no WinForms). `IO.IdentityPresentationStore` now references `Protocol.HookOutput` for a constant (see ANALYSIS-003) | No drift beyond ANALYSIS-003 and ANALYSIS-006 |
| Performance: ingress hot path | Read `Program.cs` and `HookOutput.For` | Non-Claude events and events that do not apply cost two JSON property lookups. A Claude `UserPromptSubmit` or `SessionStart` startup/resume costs one SHA-256 of the key, one file open, a `JsonDocument.Parse` of a small snapshot and a tiny `Utf8JsonWriter`. There is no lock, network access or tray wait | Performance hypothesis: well below 1 ms against an AOT process start of tens of ms. Not measured. Plan: run the field-acceptance `HookTiming` scenario for Claude `UserPromptSubmit` on baseline and target, one run each, and compare the medians. No finding |
| Ingress failure boundary | Read the exception filter in `HookOutput.For` and its call site at `Program.cs:55` | Every plausible failure (IO, access, JSON, format, invalid operation) returns `{}`. Path arguments were already validated by the spool write. A different exception type would land in `RecordRejection` after a durable capture. Not reachable with current inputs | No finding |
| Performance / threading: tray | Read `RefreshOverview` (UI thread, `async void`) | `Prepare` runs synchronously on the UI thread with a named-mutex wait (up to 5 s if contended) and a redundant second `identities.Get` | ANALYSIS-006 (hypothesis) |
| Tests | Read the new and changed tests against the project test rules | There is an overlapping mixed-provider test, a redundant Codex case in the process test, and a legacy-format test | ANALYSIS-007 |
| Parity | Matched both clients through the rule, controls, status and docs | Shared rule, ownership, controls and CLI for both clients. Remaining differences: confirmation guard (ANALYSIS-001), pending text (ANALYSIS-005), and pause under take-ownership (assessment) | Covered by findings |
| Format | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <35 changed .cs files>` | exit 0 | passed |
| Build / tests | not run | QA-R1 owns functional checks. Analysis did not need them | not performed |

## Findings

### ANALYSIS-001: Claude read-back confirms a paused session, so a paused or disabled session reports "synchronized"

- Severity: warning
- Related task / requirement: 2.3, 4.3; spec scenarios "User resumes or pauses synchronization" and "Bell Tower's own name is read back"
- Locations: `src/BellTower/Sessions/IdentityHistoryReader.cs:188-191`; `src/BellTower/Core/NativeNamePolicy.cs:41-55`; compare `src/BellTower/Sessions/CodexNameService.cs:83`
- Observation: The Codex adapter only confirms while sync is enabled (`value.NativeSyncEnabled && NativeNamePolicy.Confirm(...)`). The Claude history path calls `NativeNamePolicy.ConfirmRead` for any title that is `Ours`, with no enabled guard. `Confirm` then sets `NativeSyncStatus = "synchronized"` and clears `NativeSyncTakeOwnership`, while `NativeSyncEnabled` stays false. This is reachable in normal use. The probe ([evidence](../evidence/probe-claude-session-title.md)) records that Claude re-appends the current `custom-title` record as the conversation grows. After a user chooses **Pause native names** (status `disabled`), the next re-appended record of Bell Tower's last name flips the reported status to `synchronized`. The tray, `native-sync` and `list` then show a paused session as synchronized. The same happens when the user pauses while a publication is still pending and its record lands afterwards. No write happens (`Prepare` returns null while disabled), so only the reported status is wrong. The cause is the same shared rule enforced at different call sites per provider.
- Proposed improvement and benefit: Move the guard into the shared policy so both adapters have it. `Confirm` (and therefore `ConfirmRead`) returns false without changing state when `!identity.NativeSyncEnabled`, and the Codex call-site guard at line 83 drops to a plain `Confirm`. The history reader still treats the title as ours (ignored, not promoted), which is correct. About 2 lines changed, one guard removed.
- Behavior-preservation risks: For Codex the behavior is unchanged (the guard only moves). For Claude, a paused session keeps `disabled` or `paused`. Resuming goes through `SetEnabled(true)` → `pending` → `Prepare` → read-back, as before.
- Evidence type: source observation, plus the recorded probe fact that `custom-title` is re-appended
- Verification / measurement plan: one `IdentityHistoryTests` case. Record intent and read back A (synchronized), `SetEnabled(false)`, append the same title, tick, and assert that the status stays `disabled` and sync stays disabled. Acceptance criterion: the spec's pause scenario ("stops ... reported").
- Relationship: may overlap a QA-R1 correctness finding. If so, the orchestrator may treat QA's ID as canonical.

### ANALYSIS-002: Two pause sites for a foreign Claude title; the `Prepare` branch serves only identities stored before this build

- Severity: suggestion
- Related task / requirement: 4.1, 4.3; spec scenario "Existing native title at first synchronization"
- Locations: `src/BellTower/Sessions/ClaudeNameService.cs:25-29,50-54`; `src/BellTower/Sessions/IdentityHistoryReader.cs:191-192`; `tests/BellTower.Tests/Sessions/ClaudeNameTests.cs:58`
- Observation: Each tray refresh runs `history.Refresh` before `Prepare`. The history reader pauses on any title that is neither ours nor released while sync is enabled, and that includes the first-evaluation case of a fresh or resumed session, because the reader reads backward on bind. After that pass, a `NativeTitle` with sync enabled cannot exist for any title this build read. `SetEnabled(true)` releases the title. So `Prepare`'s `Conflict(identity, NativeTitle)` branch only fires for a `NativeTitle` stored with sync enabled by an earlier build. That makes two mechanisms with slightly different predicates (`Conflict` respects `NativeSyncTakeOwnership`, the history predicate does not). The only first-evaluation test (`ANativeTitleSetOutsideBellTowerAtFirstEvaluation...`) exercises the `Prepare` branch. The history-reader path, which handles the real first-evaluation case, has no direct test. `AClaudeRename...` records intent first, so it covers the "different name" case.
- Proposed improvement and benefit: Keep the history reader as the single Claude pause site, which mirrors Codex, where `Sync` is the single site. Remove the `Conflict` branch and the private `Pause` helper from `Prepare` (about 8 lines). Retarget the first-evaluation test to the history reader: bind a transcript that already has a foreign `custom-title` and no publication, tick, and assert paused with the title preserved. Net test count stays the same.
- Behavior-preservation risks: A Claude identity carried over from a pre-change build with a stored native title and sync enabled no longer flips to `paused`. Its name is already not written, because provenance `native-user` makes `NativeName` null. The exception is an identity that also has a Bell Tower manual name: that name would then be published over the user's earlier `/rename`. Sessions are restarted after an update, and this needs an old `/rename` plus a manual name, so a one-line known limitation fits the project's robustness scope. If the orchestrator prefers to keep the upgrade case, keep the branch and add only the history-reader first-evaluation test instead.
- Evidence type: source observation (call order in `TrayApplication.RefreshOverview` lines 354-362)
- Verification / measurement plan: the retargeted history-reader test, plus the existing `AClaudeRename...` test
- Relationship: none

### ANALYSIS-003: The presentation-snapshot contract is defined twice (path formula, version check)

- Severity: suggestion
- Related task / requirement: 4.1, 4.2
- Locations: `src/BellTower.Protocol/HookOutput.cs:15-33`; `src/BellTower/IO/IdentityPresentationStore.cs:11-13,37-41`
- Observation: `HookOutput.SnapshotPath` and the private `IdentityPresentationStore.FilePath` both build `presentations/<ContentHash(key)>.json`. The tray reader rejects `Version != 1` but the hook reader does not. `IO.IdentityPresentationStore.Staleness` now aliases `Protocol.HookOutput.SnapshotStaleness`, so the store's constant lives in a class named for hook output. Today the `HookOutputTests` round-trip through `Save` would catch a path divergence, so the risk is low.
- Proposed improvement and benefit: One rule. `FilePath(key) => HookOutput.SnapshotPath(paths.Root, key)` (1 line). Optionally add a `version == 1` check in `HookOutput.For` so both readers accept the same snapshots. No new type.
- Behavior-preservation risks: none. Same path and same staleness.
- Evidence type: source observation
- Verification / measurement plan: existing `HookOutputTests` and `ClaudeNameTests` round trips
- Relationship: none

### ANALYSIS-004: `NativeNamePolicy.StatusFor` keeps a provider parameter it no longer uses

- Severity: suggestion
- Related task / requirement: 2.3
- Locations: `src/BellTower/Core/NativeNamePolicy.cs:69`; callers `src/BellTower/Cli/NativeSyncCommand.cs:26`, `src/BellTower/Sessions/SessionCatalog.cs:36`, `src/BellTower/Tray/OverviewForm.cs:227`, plus test call sites
- Observation: This is a leftover of the removed Claude "unfinished" branch. The method now returns `identity.NativeSyncStatus` for both providers, so the parameter suggests a per-provider difference that no longer exists.
- Proposed improvement and benefit: Remove `StatusFor` and read `identity.NativeSyncStatus` at the three product call sites and in tests, or at least drop the `provider` parameter. That is 1 method and a handful of call-site edits.
- Behavior-preservation risks: none
- Evidence type: source observation
- Verification / measurement plan: build. Existing status assertions stay.
- Relationship: none

### ANALYSIS-005: Claude has two "pending" status texts depending on timing

- Severity: suggestion
- Related task / requirement: 2.3, design decision 5
- Locations: `src/BellTower/Sessions/NativeNameControl.cs:21`; `src/BellTower/Sessions/ClaudeNameService.cs:36-45`; `src/BellTower/Core/NativeNamePolicy.cs:6`
- Observation: `SetEnabled(true)` writes `pending` for both providers. The next tray refresh (about 2 s later) rewrites a Claude session to `pending: applies at the next prompt`. The CLI prints `pending` right after enabling, and `IdentityControlCliTests` asserts it. The overview shows the longer text moments later. This gives one state two texts and adds a status-rewrite block to the adapter. Codex keys its schedule on the literal `pending` (`CodexNameService.cs:50`).
- Proposed improvement and benefit: Pick one of two options. (a) Use the single `pending` text for both providers and keep the timing statement in diagnostics and the capability matrix, which already say "lands at the next of those events". That removes `ClaudePendingStatus` and the status block in `Prepare` (about 6 lines). (b) Have `SetEnabled` write the provider's pending text so the state has one text per provider. Option (a) differs from design decision 5's literal status text, so the orchestrator should decide.
- Behavior-preservation risks: (a) changes the visible Claude status text, and the spec's "report that a Claude name lands only at the next of those events" must still be met by diagnostics and docs. (b) none.
- Evidence type: source observation
- Verification / measurement plan: the existing CLI and `NativeNameTests` status assertions, adjusted to the chosen text
- Relationship: none

### ANALYSIS-006: Claude `Prepare` runs on the tray UI thread, and the identity is read a second time for no effect

- Severity: suggestion
- Related task / requirement: 4.1
- Locations: `src/BellTower/Tray/TrayApplication.cs:356-364`
- Observation: `RefreshOverview` is `async void` on the WinForms context. `history.Refresh` is offloaded with `Task.Run`, but `claudeNames.Prepare` runs synchronously on the UI thread for every live Claude session every 2 s. It takes a named mutex (`DataLock` waits up to 5 s when contended, for example by a concurrent `native-sync` CLI call) and reads, and sometimes writes, the identity file. Then `identities.Get` is called a second time. `Prepare` changes only the `Native*` fields, and none of them are in the snapshot projection (`Key`, `Name`, `Subject`, `Palette`, `Checkout`, `Provenance`), so the reload has no effect on `Save`.
- Proposed improvement and benefit: Run `Prepare` in the existing offload, for example `nativeName = await Task.Run(() => claudeNames.Prepare(session, git, process))`. The mutex is acquired and released on that one worker thread because `Prepare` has no await. Drop the second `identities.Get`. About 2 lines.
- Behavior-preservation risks: Intent is still recorded before `Save` in the same pass, so the decision 4 ordering is preserved.
- Evidence type: performance hypothesis (UI-thread blocking only under lock contention, otherwise sub-millisecond file I/O; not measured)
- Verification / measurement plan: none needed beyond existing tests. If wanted, log `Prepare` duration over one minute with two Claude sessions on baseline and target.
- Relationship: none

### ANALYSIS-007: Overlapping tests against the project's one-test-per-behavior rule

- Severity: suggestion
- Related task / requirement: 2.3, 4.1, 4.2, 5.1
- Locations: `tests/BellTower.Tests/Providers/HookOutputTests.cs:62-65` (InlineData `codex`); `tests/BellTower.Tests/Sessions/ClaudeNameTests.cs:46,70`; `tests/BellTower.Tests/Sessions/NativeNameTests.cs:189`; `tests/BellTower.Tests/Cli/IdentityControlCliTests.cs:104-109`
- Observation:
  - The process theory `TheIngressExecutablePrintsTheTitleForClaudeOnlyAndOtherwiseNeutral` starts the ingress for a Codex case. The in-process `AMissingSnapshot...("codex")` already proves that case. One process run (Claude) is enough to prove the stdout wiring, and project facts ask for minimal process tests.
  - `ClaudeAndCodexSessionsInOneRepository...` repeats what `PauseAndResumeActOnBothClientsForThatSessionOnly` already asserts: the theory pauses one provider's session and checks the other provider's session stays enabled. For Codex it calls `SessionPresentation.NativeName` directly, not the adapter. The only new assertion is "`Prepare` returns null when disabled".
  - `ASnapshotWrittenWithoutTheFieldReadsAsNoName` pins the System.Text.Json behavior that a missing optional field reads as null. That snapshot is only produced by a stable tray, which is switched together with the ingress, and any snapshot is stale after 30 s. Task 4.1 explicitly requested this test.
  - The CLI test asserts the Claude status values (`disabled`, `pending`), which repeats the policy checked in `NativeNameTests`. Task 5.1 only needs "no refusal" (exit code 0).
- Proposed improvement and benefit: Drop the Codex InlineData from the process theory (one process start less per run). Remove the mixed test or reduce it to the single disabled-`Prepare` assertion in another `ClaudeNameTests` fact. Leave the legacy-snapshot test and the CLI status values to the orchestrator, since tasks 4.1 and 5.1 ask for them.
- Behavior-preservation risks: none. Coverage of each behavior remains in one test.
- Evidence type: source observation
- Verification / measurement plan: test count and suite time before and after. No new tests.
- Relationship: none

## Re-verification

None (first analysis round).

## Assessment and limitations

- Overall, the change follows the intended architecture. One desired-name rule (`SessionPresentation.NativeName` over `SessionIdentity.Provenance`) and one ownership/pause policy (`NativeNamePolicy`) are shared by both clients. The adapters (`CodexNameService` runtime write, `ClaudeNameService` plus `HookOutput` hook title) differ only in transport. `WorkEvidence.Change` is always a change association, so the "fallback" provenance correctly covers directory, branch and ticket subjects. The ingress addition is small and keeps the failure boundary neutral. No blocking architectural drift was found.
- The one parity defect is ANALYSIS-001 (status-only, no wrong write). It comes from one shared guard being enforced at a per-provider call site. Everything else is a small simplification.
- A remaining semantic difference for the orchestrator, with no finding raised. After **Use Bell Tower name** (take-ownership), a *new* foreign Claude title read before the next hook pauses sync (history predicate). A new foreign Codex name in the same window is overwritten (`Conflict` respects take-ownership). Both are defensible, the window is at most one refresh or verify interval, and the single user is unlikely to hit it. If it should be unified, ANALYSIS-002's single pause site is the place to do it.
- A related timing edge for QA or docs, with no finding raised. Between a user's `/rename` and the next tray refresh (at most about 2 s), the snapshot still carries Bell Tower's name. A prompt submitted in that window would re-apply Bell Tower's title. This rare path fits a one-line known limitation, not code.
- Not performed: build, test suite, ingress timing measurement (hypotheses only, labeled as such), and any live-client check. No writes outside this report. The target identity was unchanged before and after.

```
status: done
role / client / model: code-analyzer / Claude Code 2.1.332 (subagent) / claude-opus-5-5
task / finding IDs: tasks 1.1-5.2; ANALYSIS-001 (warning), ANALYSIS-002..ANALYSIS-007 (suggestions); ANALYSIS-008..020 unused
changed or report paths: none written. Intended path D:\Code\ZeusApps.BellTower\openspec\changes\sync-native-session-titles\reports\analysis-001.md (write refused; report text is inline above)
checks: dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <35 changed .cs files> -> passed; build/tests -> not run (QA-R1 owns functional checks; not needed for analysis)
target identity: before Summary: head=0b207ae baseline=0b207ae files=35 diff=c29a03b5e941 untracked=6/1a894a6a28d5; after the same (identical)
limitations / decisions needed: the client refused the report write, so the orchestrator should save the text above to reports/analysis-001.md. Performance items are unmeasured hypotheses. Decisions: ANALYSIS-002 (drop the Prepare pause branch with a one-line limitation, or keep it), ANALYSIS-005 (one pending text or per-provider text versus design decision 5), ANALYSIS-007 (keep or drop the tests that tasks 4.1 and 5.1 asked for).
next: orchestrator triages ANALYSIS-001 (it may overlap a QA-R1 finding) and the suggestions; the developer fixes the accepted ones; a recheck goes in a new report.
```
