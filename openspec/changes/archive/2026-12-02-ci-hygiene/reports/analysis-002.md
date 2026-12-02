<!--
Saved by the orchestrator from the reviewer's returned text (the orchestrator asked for it inline).
Reviewer: code-analyzer subagent; client: Claude Code 2.1.334; mode: subagent, auto mode; model: claude-opus-5-5.
-->

# Analysis report: ci-hygiene / R2 (recheck)

## Review target

- Date: 2026-12-02 (UTC)
- Assignment: ANALYSIS-R2, recheck of ANALYSIS-001, -003, -004, -005 after DEV-003 (ANALYSIS-002 deferred); IDs ANALYSIS-020 to ANALYSIS-029
- Baseline commit: `0c5abba`
- Implementation identity (before and after): `Summary: head=0c5abba baseline=0c5abba files=6 diff=6968de84666b untracked=2/babfc1bfd387` (tracked diff SHA-256 `6968de84666b7ca40c16e1fc80ba5063165bd4db629972a7893aa4cce6d923c0`). Unchanged; the build wrote only ignored outputs.
- Prior reports: [analysis-001](analysis-001.md)

## Analysis performed

| Area | Method / command | Evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-001 | diff; `grep Patient\|Quick\|Responsive\|budget:` | one `Responsive` budget (`StandIns.Deadline`), used by `Opener`; `Patient`, `Quick` and the parameter are gone | verified |
| Regression | `dotnet build -c Release --no-restore`; class filter test | 0 errors; 19/19 once, no load | passed; full suite not run |
| ANALYSIS-003 | diff; design decision 3 | renamed `TheConfiguredSharedBudgetIsBelowTheCallersThreeSecondLiteral`; comment says it does not observe the runtime order; limitation in design | verified |
| ANALYSIS-004 | diff of the workflow file | Completion clause removed; record sentences merged; opening "Both Claude Code and Codex orchestrators follow the same merge rule:" remains | partly verified |
| ANALYSIS-005 | diff of `docs/releases.md:93` | one sentence, no literal log strings, fail-loud rule and `-BaselineArchive` kept | verified |
| Artifacts vs code | design, proposal, tasks, evidence | design agrees; tasks 1.1, 3.2 and the proposal Impact line do not | ANALYSIS-020 |
| Format | `dotnet format ... --include <test file>` | exit 0 | passed |

## Findings

### ANALYSIS-020: Tasks 1.1 and 3.2 and the proposal's Impact line still describe the pre-revision plan

- Severity: warning (task checkboxes are judged against this text)
- Locations: `tasks.md` lines 5 and 15; `proposal.md` line 33
- Observation: task 1.1 asks for a Completion clause that revised decision 4 dropped; task 3.2 says the timeout tests keep production budgets, but they use the short `Stalled` budget with a frozen clock; Impact lists "(Commits, Completion)".
- Proposed improvement: align both tasks with the revised decisions and change Impact to "(Commits)". Text only.

## Re-verification

| Finding ID | Corrected target | Independent evidence | Outcome |
| --- | --- | --- | --- |
| ANALYSIS-001 | `diff=6968de84666b untracked=2/babfc1bfd387` | one `Responsive` budget; class 19/19; format passed | verified |
| ANALYSIS-003 | same | name and comment describe a configured-value check; limitation in design | verified |
| ANALYSIS-004 | same | Completion clause removed, sentences merged; the opening naming both clients remains | partly verified; orchestrator decision |
| ANALYSIS-005 | same | one sentence, no duplicated log strings | verified |

## Assessment and limitations

No code regression. `evidence/flakes-001.md` records no test run after DEV-003; this recheck's single class run is the only one known to the reviewer. The full suite was not run (QA-R2 covers it).
