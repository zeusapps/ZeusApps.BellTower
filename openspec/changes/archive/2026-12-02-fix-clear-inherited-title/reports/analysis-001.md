<!--
Saved by the orchestrator verbatim from the reviewer's returned text.
Reviewer: independent analyzer subagent (code-analyzer). Client: Claude Code 2.1.334, subagent in auto mode. Model: claude-opus-5-5.
Refusal: the client refused the analyzer's native write to reports/analysis-001.md (known client restriction, see docs/agent-workflow.md#known-client-restrictions).
-->

# Analysis report: fix-clear-inherited-title / round 1

## Review target

- Reviewer / role: independent analyzer subagent / code-analyzer
- Client / version / mode / model (resolved ID): Claude Code 2.1.334, subagent run in auto mode, `claude-opus-5-5`
- Date: 2026-12-02T19:32Z
- Change root / assignment: `openspec/changes/fix-clear-inherited-title`, code-analyzer assignment, round 1, reserved IDs ANALYSIS-001..ANALYSIS-020
- Task and requirement references: tasks 2.1, 2.2, 2.3, 3.1, 3.2, 3.3, 4.1 in [tasks.md](../tasks.md); requirement "Cleared conversations do not inherit a native user title" in [specs/session-identity/spec.md](../specs/session-identity/spec.md); design decisions 1 to 6 in [design.md](../design.md); [codex-probe.md](codex-probe.md)
- Scope and relevant neighboring paths: the diff over the baseline in `src/BellTower.Protocol/HookOutput.cs`, `src/BellTower/Core/{NativeNamePolicy,SessionIdentity,SessionPresentation}.cs`, `src/BellTower/Diagnostics/CapabilityMatrix.cs`, `src/BellTower/Providers/CaptureConsumer.cs`, `src/BellTower/Sessions/{CodexNameService,IdentityHistoryReader}.cs`, the four changed test files and two docs. Neighbors read for context: `src/BellTower/Sessions/ClaudeNameService.cs`, `src/BellTower/Core/HistoryState.cs`, `docs/development.md` (layer rules)
- Baseline commit: 7e3da0d
- Implementation identity (before): `./scripts/review-identity.ps1 -Baseline 7e3da0d -Paths src tests docs openspec/changes/fix-clear-inherited-title/reports/codex-probe.md` gave HEAD 7e3da0d3c20d, 14 modified files plus 1 untracked (`reports/codex-probe.md`, SHA-256 8ae4b234c772...), tracked diff SHA-256 ae8ee4669dc0551f80b6e3e439eb2c30f0beba99fda01259beee8907cfe0e9c7. Summary: `head=7e3da0d baseline=7e3da0d files=15 diff=ae8ee4669dc0 untracked=1/5e6b5886cc09`
- Before/after identity: after the analysis the same command printed `head=7e3da0d baseline=7e3da0d files=15 diff=ae8ee4669dc0 untracked=1/5e6b5886cc09`. It matches the identity before the analysis, so the target did not change.
- Prior reports / rechecked findings: none

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Complexity: tri-state `ClearedStart` | Traced every read and write of the marker (`MarkClearedStart`, `CloseStart`, `Inherit`, `Inherited`, `FallbackWriteAllowed`, CaptureConsumer, IdentityHistoryReader, CodexNameService) | `null` means not cleared. `open` gates the start window in three adapter sites. `open` or `closed` is still read after the window closes, by `FallbackWriteAllowed` (needed to tell a carried-over release from a **Use Bell Tower name** release) and by `Inherited` | Three states is the smallest shape that the fallback rule needs, so the shape gets no finding. One reader of "was cleared" (`Inherited`) is redundant (ANALYSIS-001). The Codex close transition can move (ANALYSIS-003) |
| Duplication: released-name rule | Compared `NativeNamePolicy.Inherited` with the ignore expression in `IdentityHistoryReader.Merge` | The same "equals `NativeTitleReleased`" rule is written twice, and only one copy has the extra `ClearedStart` guard | ANALYSIS-001 |
| Simplification: `FallbackWriteAllowed` | Walked the Claude (`ClaudeNameService.Prepare` → hook) and Codex (`Sync`) publish paths | `ClearedStart` and `NativeTitleReleased` are both needed. `!Published \|\| Ours(name)` is a little too broad, because `Ours` includes the four recent names | ANALYSIS-002 |
| Performance: 32 KB head read | Read `Refresh` and `ReadHead` | The read runs only on passes that get past the early return (file growth or unsatisfied recovery), and only while the identity is `open` and from Claude. It stops once the window closes (`IdentityHistoryReader.cs:59` checks the saved state). Each line is fully JSON-parsed without the `Relevant` prefilter, at most 32 KB per pass. The window closes on the first inherited title or the first user message inside 32 KB. Otherwise it stays open for the session's life | No measurement. Hypothesis and bounded fix in ANALYSIS-004 |
| Architecture: Core policy vs adapters | Checked layering against `docs/development.md` | The transitions (`Mark`, `Close`, `Inherit`) and the fallback exception are in Core. Claude decides by transcript position (Sessions adapter). Codex decides by the runtime read (Sessions adapter). `CaptureConsumer` (shared ingestion) has a `Provider == "codex"` branch for the prompt close | Acceptable. ANALYSIS-003 can remove that branch |
| Parity (Claude and Codex) | Compared the window-close semantics | Claude closes by position, which does not depend on timing. Codex closes on the first prompt observation, so whether a carried-over name pauses depends on whether a tray sync ran before the first prompt | Parity asymmetry covered by ANALYSIS-003. Codex carry-over itself is unverified, per the probe |
| Codex `Sync` branching | Read the new `starting` path | `desired ?? ""` schedule key and a second `desired is null` exit. These are needed so that a fallback-only cleared thread is read before any name can be written | No finding. ANALYSIS-003 reduces how often this path runs |
| Hook output | Diff inspection | One source value added to the `SessionStart` match. The test row for `clear` was flipped and a `compact` row added | No finding |
| Tests | Compared new tests with existing tests in the same classes | The `ordinary` half of the new recovery fact repeats existing coverage | ANALYSIS-005 |
| Format | `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <12 changed .cs files>` | exit 0 | passed |
| Build and tests | not run | QA owns functional checks. A build in the main checkout would also change the checkout's build output, which the assignment asks to keep unchanged | not performed |

## Findings

### ANALYSIS-001: The released-name rule is written twice, with different guards

- Severity: warning
- Related task / requirement: 2.2, 3.1, 3.3; design decision 2 ("the existing merge logic ignores repeats")
- Locations: `src/BellTower/Core/NativeNamePolicy.cs:50-51` (`Inherited`, used only by `Conflict` at line 15); `src/BellTower/Sessions/IdentityHistoryReader.cs:238` (inline `value.NativeTitleReleased is not null && IdentityText.Optional(title) == value.NativeTitleReleased`)
- Observation: Claude ignores a released title through the inline expression in `Merge`, with no `ClearedStart` guard. Codex ignores it through `Inherited`, which adds `ClearedStart is not null`. Both express one policy: a released name is not a user rename while it stays unchanged. The guard has no effect in practice. For Codex, `NativeTitleReleased` is set only by `Inherit`: Codex never promotes `NativeTitle`, so `UseBellTowerName` returns false for Codex. For Claude, `Conflict` receives `NativeTitle`, and `Merge` sets that to null whenever the title equals the released one.
- Proposed improvement and benefit: Keep one Core predicate, for example `NativeNamePolicy.Released(identity, name) => identity.NativeTitleReleased is not null && IdentityText.Optional(name) == identity.NativeTitleReleased`. Use it in `Conflict` and in `Merge` line 238, and drop the `ClearedStart` guard. The result is one rule for both providers, as decision 2 intends, and about one line less.
- Behavior-preservation risks: Without the guard, a released name would also be ignored by `Conflict` for an identity that was not cleared. Today no Codex path sets `NativeTitleReleased` outside `Inherit`, and Claude's `Conflict` input never equals it, so behavior does not change. If Codex later promotes runtime names to `NativeTitle`, the unified rule gives Codex the same **Use Bell Tower name** semantics Claude already has, which is the parity the project wants.
- Evidence type: source observation
- Verification / measurement plan: the existing theory `ACarriedOverNameIsInheritedRepeatsAreIgnoredAndALaterDifferentNamePauses` and `UseBellTowerNameWorksForBothClientsInAMixedPair` keep passing. No new test.
- Relationship: none

### ANALYSIS-002: `FallbackWriteAllowed` lets an earlier fallback through again via the recent-name list

- Severity: suggestion
- Related task / requirement: 2.3; scenario "Cleared conversation with only a fallback name" ("writes no further fallback names")
- Locations: `src/BellTower/Core/NativeNamePolicy.cs:55-56`; caller `src/BellTower/Core/SessionPresentation.cs:142-148`
- Observation: The conditions `ClearedStart is not null` and `NativeTitleReleased is not null` are both necessary. The first tells a carried-over release apart from a **Use Bell Tower name** release. The second means the carry-over actually happened. The last clause, `!Published(identity) || Ours(identity, name)`, needs only to keep the outstanding or confirmed fallback writable. `Ours` also matches the four `NativeRecentNames`, so a fallback published earlier becomes writable again after a different name. One example: the fallback `branch-a` is written, then change B is written, then the association is lost and the name falls back to `branch-a`, which is written again.
- Proposed improvement and benefit: `!Published(identity) || name == identity.NativeLastName || name == identity.NativePendingName`. It is the same size and makes "once" strict. The alternative is to leave the code and treat the path as too rare to matter, under the robustness scope. Either choice is acceptable. Do not add a test only for this path.
- Behavior-preservation risks: Claude moves the fallback from pending (`RecordIntent`) to last (`ConfirmRead`), and Codex moves it the same way (`RecordIntent`, then `Confirm`), so both stay writable between ticks. Check that nothing clears both fields while the fallback is still desired. `Pause` clears pending, but it also disables synchronization, so it does not matter here.
- Evidence type: source observation
- Verification / measurement plan: the existing theory `AClearedConversationWithAFallbackNameWritesItOnceInPlaceOfTheCarriedOverName` keeps passing for both providers.
- Relationship: none

### ANALYSIS-003: Closing the Codex start window at the first prompt adds a provider branch, repeated reads and a timing race

- Severity: suggestion
- Related task / requirement: 3.3; design decision 4; parity with design decision 3 ("position, not timing")
- Locations: `src/BellTower/Providers/CaptureConsumer.cs:72` (with its comment at lines 70-71); `src/BellTower/Sessions/CodexNameService.cs:45-78`
- Observation: The Codex window closes only when a `Prompt` observation is ingested. This causes three things. (a) The shared consumer has a `Provider == "codex"` policy branch. (b) A cleared Codex thread with no carried name, or with no desired name, reconnects to the runtime and reads the name every `VerifyEvery` (10 s) until the first prompt, because `Inherit` with an empty name leaves the window open. (c) If the first prompt is ingested before the first successful runtime read, a carried-over name goes through the first-synchronization pause. Claude avoids this timing dependency by design.
- Proposed improvement and benefit: In `Sync`, close the window after the first successful runtime read, whatever its result: `value => NativeNamePolicy.Inherit(value, current) | NativeNamePolicy.CloseStart(value)`. Then remove `CaptureConsumer.cs:70-72`. This removes the provider branch and the repeated reads, and makes the Codex rule "the name at the first read is the carried-over name". That matches Claude's "the title at the head is carried over". A failed or unavailable read leaves the window open, as today.
- Behavior-preservation risks: A Codex name that appears after the first read but before the first prompt would count as a user rename and pause. Codex carry-over is unverified ([codex-probe.md](codex-probe.md)), so neither variant is proven against a real carried name. Task 5.2 live acceptance should record which one holds. A `/rename` before the first read would count as carried over. Claude has the same behavior for a `/rename` before its first message.
- Evidence type: source observation; the 10 s re-read cost is a performance hypothesis (one loopback connection per 10 s per idle cleared Codex thread, before its first prompt)
- Verification / measurement plan: the existing Codex row of `ACarriedOverNameIsInheritedRepeatsAreIgnoredAndALaterDifferentNamePauses` and `AClearedConversationWithAFallbackNameWritesItOnceInPlaceOfTheCarriedOverName` keep passing. The Codex row of `CaptureTests.OnlyAClearRegistrationMarksTheIdentityAsStartedCleared` is unaffected, because it checks only the mark.
- Relationship: none

### ANALYSIS-004: The Claude head window never closes when no title and no user message appear within 32 KB

- Severity: suggestion
- Related task / requirement: 3.1; design decision 3
- Locations: `src/BellTower/Sessions/IdentityHistoryReader.cs:59-60`, `188-208` (`ReadHead`), `220-228`
- Observation: `Head.Ended` is true only when a user message record lies within the first `HeadBytes`. The window also closes when a title is inherited. If a cleared transcript carries no title, and its first person message lies beyond 32 KB (large head attachments, or a first record that `IsUserMessage` does not recognize), the identity stays `open` for its whole life. Every refresh pass that gets past the early return then reads and fully parses 32 KB again, skipping the `Relevant` prefilter. Any later `custom-title` within that region would also count as carried over. On a fresh pass, the head bytes are read a second time by the newest-chunk read when the file is under 256 KB. That cost is minor and needs no change.
- Proposed improvement and benefit: Treat the head as finished once the full region has been read: `return new(titles, length >= HeadBytes)` at the end of `ReadHead`, or the equivalent in `Merge`. Titles present at the head are still inherited on that pass, and the window then closes after at most one full 32 KB read. This is a one-expression change that bounds the cost and the open state.
- Behavior-preservation risks: A carried title placed after 32 KB would not be inherited. Claude writes it on the first line (design context), so that matches observed behavior. A transcript shorter than 32 KB keeps today's behavior.
- Evidence type: performance hypothesis plus source observation. The per-pass cost and the head size of real cleared transcripts were not measured.
- Verification / measurement plan: optional. During task 5.2 live acceptance, note the byte offset of the first `user` record in a real cleared transcript. If it is well under 32 KB, this finding can also be closed as accepted with no code change.
- Relationship: none

### ANALYSIS-005: The unmarked half of the new recovery test repeats existing coverage

- Severity: suggestion
- Related task / requirement: 3.1; project facts "one test per behavior"
- Locations: `tests/BellTower.Tests/Sessions/IdentityRecoveryPolicyTests.cs:138-169` (the `ordinary` binding, tick and the `Assert.Equal("change-a", Get(ordinary).NativeTitle)`); existing `AGeneratedClaudeTitleRecordIsNeverAUserTitleAndAnExplicitOneIs` (line 46)
- Observation: The second, unmarked identity checks that an explicit `custom-title` becomes the native user title. That pre-existing behavior is already covered at line 46. The marked half is the task 3.1 acceptance test and should stay.
- Proposed improvement and benefit: Drop the `ordinary` identity, about 4 lines, and the clause in the test name and comment. This removes a second fixture and a second history pass.
- Behavior-preservation risks: none for product code. The test then no longer shows that the mark is what makes the difference, but that contrast is implied by the existing explicit-title test.
- Evidence type: source observation
- Verification / measurement plan: the test suite passes after the removal.
- Relationship: none

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| none | n/a | n/a | not applicable (first round) |

## Assessment and limitations

- Overall the change follows the design. The policy transitions and the one-time fallback exception live in Core. The adapters only decide what "at the start" means (Claude by transcript position, Codex by the runtime read). It reuses `NativeTitleReleased` instead of adding a second "inherited" field. Nothing is duplicated between `ClaudeNameService` and `CodexNameService`. The tri-state marker is the minimal shape that both the window and `FallbackWriteAllowed` need.
- ANALYSIS-001 is the only finding that addresses duplicated per-provider policy. ANALYSIS-002 to ANALYSIS-004 are optional tightenings that keep the code the same size or smaller. ANALYSIS-005 is test hygiene. None blocks the change.
- Side note for QA, not raised as a finding: a cleared Codex thread with only a fallback name now reaches `opener.Select` before its first prompt. In `--no-daemon` or remote mode it can therefore record an `unavailable` status, where before this change a fallback-only session never touched the runtime. This is a status-display difference, not a policy defect.
- Not performed: build and test runs (QA owns them, and the main checkout's build output must stay unchanged), runtime measurement of the head read and of Codex reconnects, and live Claude or Codex trials. The checks covered both clients by source inspection only.
- Unexpected writes: none. The client refused the write of this report, so it is returned inline for the orchestrator to save.
