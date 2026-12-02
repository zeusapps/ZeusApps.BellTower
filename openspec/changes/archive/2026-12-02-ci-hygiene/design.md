# Design

## Context

- **Baseline step today.** Validate's "Previous published baseline" step (`.github/workflows/validate.yml` lines 49-67) reads `releases/latest` and downloads it only when its version is lower than `Directory.Build.props`. Otherwise it sets no output, and `scripts/update-acceptance.ps1` compiles the current source as fixture 0.1.7 (lines 7-11). Run 46910923780 on `main` at 0.2.0 shows `old 0.1.7`. The Release workflow calls Validate. At tag time `latest` is still the previous release, so the tag run already used 0.1.11.
- **Accept-count flake.** `CodexSharedRuntimeServiceTests.AStalledSharedBackendBacksOffThePermissionPumpForTheWholeHome` asserts `server.Accepted == 1` right after `RefreshAsync`. The stand-in counts the accept on its own thread, and under load that lags the client's timeout. The sibling at line 376 already waits with `SpinWait.SpinUntil(..., StandIns.Deadline)`. Recorded twice: release QA-020 and fix-strip QA-001.
- **Refusal flake.** `AConversationTheTrayHomeBackendDoesNotHostIsRefusedAndNeverWritten` once reported "did not answer in time" instead of "rejected the request" (release QA-002, run 2). The test opener uses `Quick`, a 2 s transport budget, and the name service caps the call at 3 s (`CodexNameService.cs:62`). A busy machine can exceed 2 s before the responsive stand-in answers.
- **Workflow file.** `.agents/workflows/openspec-delegation.md` "Commits" says push needs separate authorization, but nothing ties a merge to CI.

## Goals / Non-Goals

**Goals:**
- Validate always tests the update from a real published release when one older than the build exists.
- The two known flakes become deterministic without weakening what they assert.
- Both orchestrators follow one merge-after-green rule.

**Non-Goals:**
- No retry wrapper in CI. No change to production transport budgets. No product code.
- No branch protection or GitHub settings changes. The repository is single-maintainer, and the rule lives in the workflow.
- No fix for the local `SwitchProcessTests` packaging-output limitation.

## Decisions

1. **Baseline selection.**
   - List releases with `gh release list --exclude-drafts --exclude-pre-releases --json tagName --limit 100`.
   - Keep tags matching `^v\d+\.\d+\.\d+$` whose version is lower than the built version, and take the highest by `[version]` comparison, not by date.
   - Download its ZIP as now, and print `Baseline: published <tag>`, or `Baseline: none older than <version>; compiled fixture` when none qualifies.
   - A failed list or download still fails the step: an API error must not quietly fall back to the fixture.
   - Alternative rejected: bumping `main` to the next version right after each release. That depends on discipline and still leaves the fixture fallback silent.
2. **Accept-count flake.** Wait with `SpinWait.SpinUntil(() => server.Accepted == 1, StandIns.Deadline)` before the first `Accepted` assertion, exactly like the sibling test. The later "no new connection" assertions keep their exact counts.
3. **Stall and refusal flakes** (*revised 2026-12-02 after DEV-001/DEV-002; QA-001*).
   - The two stalled-backend tests use a frozen clock, so the backoff window cannot expire, and a short `Stalled` budget (0.3 s per phase). That keeps them clear of the 3 s caller tokens, where a cancellation is deliberately not recorded as a failure.
   - The production-budget property they used to exercise by timing becomes a deterministic test: `CodexTransportBudget.Shared` connect plus handshake is below the 3 s caller timeout. Limitation: the test holds its own copy of the 3 s caller literal, so it guards only the `Shared` side (ANALYSIS-003, QA-002).
   - Tests that expect an answer from a responsive stand-in share one deadline-valued budget (ANALYSIS-001). The refusal flake never reproduced under load; the larger budget is a precaution.
   - No product timing changed.
4. **Workflow rule.** Add a short paragraph to "Commits":
   - After the change commit on its branch, ask to push the branch.
   - Wait for Validate on that commit, record the run ID in the ledger, then merge into the default branch.
   - A red run is a finding.

   *Revised 2026-12-02 (ANALYSIS-004): the rule lives once, in "Commits".* The spec requirement lives in `repository-agent-workflow`.

## Risks / Trade-offs

- **[Rate or API failures in `gh release list`]** → the step fails loudly and a rerun fixes it. Failing loudly beats silently testing from compiled source.
- **[Test budgets hide a real slowness]** → the deadline-valued `Responsive` budget applies only to tests that expect an answer. The stalled tests use a short budget to test the backoff behavior, and the production `Shared` budget is guarded only by the configured-value test (design decision 3). Product timing is unchanged.
- **[One extra CI wait per change]** → about 10 minutes per change, accepted by the user's decision on 2026-12-02 to run CI for every change.
