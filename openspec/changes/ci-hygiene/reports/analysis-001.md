<!--
Saved by the orchestrator from the reviewer's returned text (write fallback).
Reviewer: code-analyzer subagent; client: Claude Code 2.1.334; mode: subagent, auto mode; model: claude-opus-5-5.
Refusal message: "Subagents should return findings as text".
-->

# Analysis report: ci-hygiene / R1

## Review target

- Date: 2026-12-02 (UTC)
- Assignment: ANALYSIS-R1 (task 4.1, reviewing 1.1, 2.1, 2.2, 3.1, 3.2); IDs ANALYSIS-001 to ANALYSIS-019
- Scope: `.agents`, `.github`, `docs`, `tests/BellTower.Tests/Sessions`, `openspec/changes/ci-hygiene/evidence`. Neighbors read: `src/BellTower/Providers/ICodexTransport.cs`, `src/BellTower/Providers/CodexSharedAccess.cs`, `src/BellTower/Sessions/CodexNameService.cs`, `src/BellTower/Sessions/CodexPermissionPump.cs`, `src/BellTower/Core/NativeNameSchedule.cs`, `tests/BellTower.Tests/Providers/CodexSharedAccessTests.cs`, `tests/BellTower.Tests/Providers/CodexTransportTests.cs`, `tests/BellTower.Tests/Testing/StandIns.cs`, `scripts/update-acceptance.ps1`, `.agents/templates/findings.md`
- Baseline commit: `0c5abba`
- Implementation identity (before and after): `Summary: head=0c5abba baseline=0c5abba files=6 diff=21541321c399 untracked=2/3aebd8c025a4` (tracked diff SHA-256 `21541321c3997d5539134719a57f1cda9d61afdd7edd21538e383e617f3f785b`). Unchanged; no writes.

## Analysis performed

| Area | Method / command | Evidence | Outcome |
| --- | --- | --- | --- |
| Test budgets | Read the test class, all `Opener(` call sites, neighboring provider tests | `Quick` (2 s) and `Patient` (25 s) both bound a responsive stand-in. No test still expects `Quick` to expire. `Patient` covers 1 of 12 exposed tests. `Patient` also exists in `CodexSharedAccessTests.cs:18` and `CodexTransportTests.cs:11` | ANALYSIS-001, ANALYSIS-002 |
| Necessity of `Patient` | 3 s caller cap (`CodexNameService.cs:62`); evidence | at most 1 s headroom over `Quick`; flake 0 of 25 loaded runs (0.3 to 0.7 s) | ANALYSIS-001 |
| `StalledAccess` / `Stalled` | helper, `CodexSharedAccess.OpenAsync`, `NativeNameSchedule` | frozen clock removes the backoff expiry; 0.3 s removes the caller-token race (cancellation is deliberately not recorded) | simple and justified |
| Budget-property test | test vs `ICodexTransport.cs:55-59` and caller literals | guards only the `Shared` side, holds its own 3 s copy, restates the XML doc; the DEV-002 failure shows the 0.5 s margin does not guarantee the order under load | ANALYSIS-003 |
| `validate.yml` baseline step | lines 49-73, `update-acceptance.ps1` | correct and fail-loud; minor double parse of the tag is consistent (anchored regex); a rewrite would be churn | no finding |
| `docs/releases.md` vs workflow | `docs/releases.md:93` | third copy of the rule, including literal log strings | ANALYSIS-005 |
| Workflow rule text | `.agents/workflows/openspec-delegation.md:75-87` | names both clients only here; rule repeated in Completion; run ID and SHA recorded in two sentences | ANALYSIS-004 |
| Other docs | `grep` | `docs/hook-ingress.md:85` is a dated historical record | no finding |
| Parity / architecture | inspection | test-only and CI/docs; `src/` unchanged; rule in the shared file | no drift |
| Format | `dotnet format ... --verify-no-changes --include <test file>` | exit 0 | passed |

## Findings

### ANALYSIS-001: `Quick` and `Patient` are two budgets for one job, and `Patient` covers only one exposed test

- Severity: suggestion. Task 3.2; design decision 3.
- Locations: `CodexSharedRuntimeServiceTests.cs:19-21`, `:57-58` (`Opener` optional `budget`), `:358`.
- Observation: since DEV-002 no test expects `Quick` to expire. Other answer tests through `Opener(home)` (name write, pause, permission status, elevated, mismatch, observer theory) have the same exposure `Patient` was added for, but only the refusal test got it. Task 3.2 asks for a patient budget for "the refusal and answer tests".
- Proposed improvement: one budget for responsive stand-ins. Give `Quick` the `StandIns.Deadline` values (or rename it), delete `Patient` and the `budget` parameter, and restore `:358` to `Opener(home)`. Alternative: drop `Patient` and record a known limitation (does not satisfy task 3.2 as written).
- Risks: none found; a hanging uncapped test fails after 25 s instead of 2 s.
- Verification: the class once and the full suite once.

### ANALYSIS-002: The responsive budget is copied in three test classes

- Severity: suggestion. Task 3.2.
- Locations: `CodexSharedRuntimeServiceTests.cs:21`, `CodexSharedAccessTests.cs:18`, `CodexTransportTests.cs:11`, `StandIns.cs:12`.
- Proposed improvement: define it once in `StandIns` next to `Deadline`. Optional; depends on ANALYSIS-001.

### ANALYSIS-003: The budget-property test catches only one side of the invariant

- Severity: suggestion. Tasks 3.1, 3.2.
- Locations: `CodexSharedRuntimeServiceTests.cs:365-376`; `ICodexTransport.cs:55-59`; `CodexNameService.cs:62`; `CodexPermissionPump.cs:121`.
- Observation: it catches `Shared` raised to 3 s or more, which nothing else now catches. It cannot catch a lowered caller timeout (own literal), and its name and comment claim a runtime order that the 0.5 s margin does not guarantee under load.
- Proposed improvement: keep the test, make the comment say it checks configured values, and record the unguarded caller side and the load-dependent margin as a known limitation. A shared caller-timeout constant would be a later product change.

### ANALYSIS-004: The merge rule names both clients and is stated twice

- Severity: suggestion. Task 1.1; design decision 4.
- Locations: `openspec-delegation.md:83` (Commits), `:87` (Completion).
- Proposed improvement: in Commits use "After the change commit on its branch, ask to push it, wait for Validate on that commit, and merge into the default branch only after it passes."; keep the red-run and no-retry sentences; merge the two record sentences into "Record the commit SHA and the Validate run ID in the ledger's completion assessment." Drop the Completion clause (design decision 4 asked for it, so this is the orchestrator's call).

### ANALYSIS-005: `docs/releases.md` restates the workflow step, including its literal log strings

- Severity: suggestion. Task 2.2.
- Location: `docs/releases.md:93`.
- Proposed improvement: shorten step 3 to one or two sentences pointing at Validate's "Previous published baseline" step, the compiled-fixture fallback and `-BaselineArchive` for local runs.

## Re-verification

None (first round).

## Assessment and limitations

All five findings are optional simplifications; none is blocking. The baseline step and `StalledAccess` are minimal. Load comparability of the 10-run series does not matter for the stalled tests, whose fixes remove each cause by construction (frozen clock, 0.3 s versus 3 s, `SpinUntil`); ten passes would not prove a fix even at equal load. It matters only for `Patient`, which supports ANALYSIS-001. No build or tests were run (QA owns functional checks).
