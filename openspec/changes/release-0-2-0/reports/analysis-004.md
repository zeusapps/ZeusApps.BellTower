<!--
Saved by the orchestrator from the reviewer's returned text (write fallback).
Reviewer: code-analyzer subagent; client: Claude Code; mode: subagent; model: claude-opus-5-5.
The client refused the reviewer's write of this file.
-->

# Analysis report: release-0-2-0 / ANALYSIS-R4

## Review target

- Date: 2026-12-02T14:44:44Z (start)
- Assignment: ANALYSIS-R4 (light docs review, task 5.1), IDs ANALYSIS-040 to ANALYSIS-049
- Scope: `docs/compatibility.md`, `docs/releases.md`, `docs/handoffs/post-0.2.0-handoff.md`. Neighbors read: `docs/release-notes-0.2.0.md`, `src/BellTower/Diagnostics/CapabilityMatrix.cs`, `tests/BellTower.Tests/Diagnostics/CapabilityMatrixTests.cs`, `.github/workflows/release.yml`, `.github/workflows/validate.yml`, `tests/BellTower.Tests/Sessions/CodexSharedRuntimeServiceTests.cs`, [findings.md](findings.md)
- Baseline commit: `4741020`
- Implementation identity (before and after): `Summary: head=4741020 baseline=4741020 files=3 diff=8877ad15efaa untracked=1/65678fdeabf3`. Unchanged. `reports/qa-004.md` appeared during the review from the parallel QA.

## Analysis performed

| Area | Method / command | Evidence | Outcome / limitation |
| --- | --- | --- | --- |
| Compatibility row vs doctor | `CapabilityMatrix.cs` line 76; `dotnet test -c Release --no-build --no-restore --filter "FullyQualifiedName~CapabilityMatrixTests"` (the test reads `docs/compatibility.md` at run time) | `EverySurfaceIsARowOfTheCompatibilityDocumentWithTheSameStates` fails: expected `unverified`, actual `supported`; 7 of 8 passed | ANALYSIS-040 |
| Row vs release notes and evidence | inspection | date, `Verified OK`, isolated `update --check`, unsigned `update --from`/`use`, 0.1.11 hash-only all match | consistent |
| releases.md vs notes and evidence | diff | limitation removed; bootstrap limit names 0.2.0 as first signed release | consistent |
| Key-change procedure | inspection; `release.yml` lines 45-60 | steps do not depend on whether a signed release exists | reads correctly |
| Evidence path durability | `grep` of `openspec/changes/` paths in `docs/` | other rows cite `openspec/changes/archive/<date>-<change>/...`; the new row cites the unarchived path | ANALYSIS-041 |
| Handoff facts | `gh release view v0.2.0`; `gh run view 46899090995` / `46903865714`; `git show 4714f79 -- .github/workflows/validate.yml`; `grep SpinUntil` | release and runs match; sibling `SpinWait.SpinUntil` exists (line 376); the CI test retry was removed in `4714f79` | ANALYSIS-042 |
| Handoff concision | inspection | pointers only | no finding |
| Parity | inspection | both provider cells and both matrix rows use `Same(...)` | covered for both clients |

## Findings

### ANALYSIS-040: The compatibility row now disagrees with doctor's capability matrix and fails the document-agreement test

- Severity: critical
- Related task: 5.1, 5.2 (Validate must pass on the pushed commit)
- Locations: `docs/compatibility.md` line 94; `src/BellTower/Diagnostics/CapabilityMatrix.cs` line 76; `tests/BellTower.Tests/Diagnostics/CapabilityMatrixTests.cs` lines 43-51
- Observation: the row leads both cells with `supported`, but `CapabilityMatrix.cs` still prints `Same("Publisher-signed updates", Unverified, "implemented with the release key provisioned; no signed release published yet; ...")`. The agreement test fails against the edited document (`Expected: "unverified"`, `Actual: "supported"`). Pushing as task 5.2 would fail Validate, and `doctor` would still say "no signed release published yet" for both clients.
- Proposed improvement: change line 76 to `Same("Publisher-signed updates", Supported, "<short reason, e.g. signed since 0.2.0; verified before the descriptor is read; update --from and use stay unsigned>")`, at most 200 characters. This widens the docs-only task 5.1.
- Behavior-preservation risks: doctor's state and reason for this surface change for both providers; nothing else.
- Evidence type: measured result
- Verification plan: rebuild; `CapabilityMatrixTests` pass; Validate on the pushed commit.

### ANALYSIS-041: The row's evidence path goes stale when the change is archived

- Severity: suggestion
- Location: `docs/compatibility.md` line 94 (`openspec/changes/release-0-2-0/evidence/publication-001.md`); compare lines 5, 11, 88 and `docs/follow-ups.md` line 60
- Observation: other evidence paths name the archived location. After archive the cited path no longer exists. `docs/follow-ups.md` line 60 already has this problem for `validate-next-release-field-acceptance`.
- Proposed improvement: rewrite the path at archive time, or cite the change and file by name now, as `docs/releases.md` line 9 does.
- Behavior-preservation risks: none.
- Evidence type: source observation

### ANALYSIS-042: The handoff says CI retries failed tests once, but that stopgap was removed

- Severity: warning
- Location: `docs/handoffs/post-0.2.0-handoff.md` line 14; `.github/workflows/validate.yml` lines 34-35; commit `4714f79`
- Observation: "CI retries failed tests once as a stopgap." Commit `4714f79` removed `scripts/test-with-retry.ps1`; Validate runs `dotnet test -c Release --no-build --no-restore` directly, so a load flake fails Validate.
- Proposed improvement: "CI runs the tests once, with no retry, so a flake fails Validate." Optionally tag QA-020 as `release-0-2-0`.
- Behavior-preservation risks: none.
- Evidence type: source observation

## Re-verification

None assigned.

## Assessment and limitations

- `releases.md` edits and the key-change procedure are correct; the handoff is concise and its release facts match GitHub.
- ANALYSIS-040 is critical: as written, task 5.2 would push a commit that fails Validate.
- The capability test ran from the existing Release build without a rebuild (product sources unchanged from `4741020`; the test reads the document at run time). No full test run, build or format check.
