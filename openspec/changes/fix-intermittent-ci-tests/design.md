# Design

## Context

See proposal.md for the failure table. `fix-test-tray-leaks-and-timing` (archived 2026-11-29) removed the CI retry and fixed leaked trays, half-isolated provider homes, and real-time budgets for expected success (`StandIns.Deadline`, 25 s). The remaining failures follow different patterns: a read that races a writer in another process, a worker that starts before a test finishes its setup, and one unexplained Codex connection failure.

## Goals / Non-Goals

**Goals:**

- Each of the three open failures is fixed at its cause and cannot recur under CI load.
- The same patterns elsewhere in the suite are found and fixed.

**Non-Goals:**

- No CI retry and no `[Retry]` attributes.
- No general rework of the test harness. Only real instances are fixed (single-user project; no harness rigor beyond the failures).
- No product changes without the user's decision.

## Decisions

1. **PID file handshake.** The helper script writes `owned-pid.txt` atomically: it writes a temporary name and renames it. The test waits for the final name. This is simpler and more honest than a read retry, and the same helper pattern is reused if the sweep finds other cross-process handshakes.
2. **Audio test ordering.** The test holds the sink, or otherwise gates the worker, until all three items are queued. It then releases, so the first played item is the aggregate. The test asserts the same behavior as now. If gating needs a test seam in `AudioQueue`, a constructor parameter that exists only for tests is acceptable; the queue's behavior does not change.
3. **Codex shared-runtime failure.** Investigate before fixing:
   - Find every path that yields `CodexAccessStatus.ConnectionFailed`, and which budget or token can expire in the observer read on the shared path.
   - Reproduce under load, for example by running the test class repeatedly with CPU stress.
   - If the cause is in the test, such as a stand-in server not yet listening or a fixed short token, fix the test.
   - If it is product behavior, report it with evidence and stop for the user's decision.
   - **Outcome (user decision, 2026-12-08):** the services' fixed 3 s caller token is the only observed shared-path route to the failing status. The limit becomes an optional constructor parameter that defaults to 3 s, so production behavior is unchanged, and the tests of responsive stand-ins pass `StandIns.Deadline`. Raising the production limit was rejected: there is no evidence that it is needed. With the cause removed, the exception trace added during the investigation is not kept.
4. **Sweep.** Search for `File.Exists` followed by a read of a file another process writes, `Single()` or `First()` on collections a background worker fills, and `Stopwatch` or `DateTime.UtcNow` budgets that decide an outcome. Fix only instances that can race. Record the rest as checked.
5. **Verification.** Each fixed test runs 50 times in a loop under parallel CPU load locally, with zero failures. Then the full Release suite runs once, and one green Validate run follows. No repeated full CI runs.

## Risks / Trade-offs

- [The Codex cause cannot be reproduced locally] → Record the investigation and the most likely cause. Add diagnostics to the failure message, for example the elapsed time and the failing stage, so the next CI failure is actionable. Do not mark it fixed.
- [The sweep turns up many candidates] → Fix the ones that can race. List the others in the report rather than expanding scope.
