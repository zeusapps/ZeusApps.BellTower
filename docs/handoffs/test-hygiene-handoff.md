# Handoff: leaked test trays and load-sensitive test failures

Date: 2026-11-29. Worktree: `ZeusApps.BellTower-worktrees/test-hygiene`, branch `explore-test-hygiene`, from `main` `c66c388`.

## Why this session exists

This session does two things:
- It is half of the installed check for `simplify-c-session-identity` (task 5.3). The other half is a Codex session in its own worktree.
- It explores a real problem.

The trial:
1. Start with `/opsx:explore` on the topic below.
2. If the exploration lands on something concrete, propose a change with `/opsx:propose`.
3. The user then confirms that this session's chip shows its own change and this worktree, separately from the Codex session.

Dev build 0.1.9055 (`simplify-c-session-identity`) is installed and running. Don't install, switch or stop the tray from here: the orchestrating session in the main checkout owns that. Don't edit files in the main checkout either, because it has uncommitted work on `simplify-c-session-identity`.

## Topic: the .NET suite isn't reliable under load, and it leaks tray processes

What happened on 2026-11-29, in `simplify-b` and `simplify-c`:

- **Flaky failures.** Each full run of `dotnet test -c Release --no-build --no-restore` failed 1 to 3 tests, a different set each time, and each failing test passed when run alone. Seen in these classes:
  - `AudioQueueTests`
  - `CodexTransportTests`, for example `DefaultProvenanceRequiresTheCodexImageEvenWithASharedBackendCommandLine`, which returned Timeout instead of ImageMismatch
  - `NativeAdoptionReconcileTests`
  - `CodexSharedAccessTests`
  - `PowerShellModuleTests.SessionFunctionsLaunchNativeChildrenAndRestoreShellEnvironment`, which failed with "Bell Tower state is busy"
- **Leaked trays.** Some test leaves a `bell-tower tray --silent` process running on an `artifacts/unit-tests/...` data dir. One was alive during today's runs (PID 45156, started 20:04). Earlier ones blocked a Release build until the user stopped them by hand.
- **Current stopgap.** CI retries failed tests once (`scripts/test-with-retry.ps1`). `docs/follow-ups.md`, "0.1.11 release follow-ups", already lists the flakes and names the first candidates for deterministic timing.

Questions worth exploring:
1. **Which test leaks the tray?** Candidates that start trays: `Cli/CliTests.cs`, `Hosts/ManagementOwnershipProcessTests.cs`, `Hosts/ProviderTitleStateTests.cs`, `IO/TrayInvocationCommandTests.cs`, plus hook-start paths that can start a tray as a side effect. Is the leak a missing teardown, a hook-started tray (the smoke teardown race in follow-ups looks similar), or a test killed by a timeout before cleanup?
2. **Do leaked trays cause the flakes?** A leaked tray holds pipes, locks and state, and contention with it could explain "state is busy" and transport timeouts. A cheap probe: run the suite once with no stray trays, then once with a stray tray running.
3. **Is each test isolated?** Do the process tests share one data dir, pipe name or mutex name? Unique names per test would remove cross-test interference.
4. **Wall-clock budgets.** The project rule is "No wall-clock budgets: inject a clock". Which flaky tests still wait on real time, and can they use the injected clock?
5. **What is the smallest fix?** For example: a test-run-scoped job object or a fixture that kills any tray started under `artifacts/unit-tests`; unique pipe and lock names; and replacing the real-time waits in the named tests. Then `test-with-retry.ps1` can stay only as a CI safety net, or be removed.

## Rules to keep

- Read `AGENTS.md` and `.agents/workflows/openspec-delegation.md`. Exploration and proposal are planning only; an apply needs the user's explicit request and runs through the developer, QA and code-analyzer roles.
- `.agents/roles/project-facts.md`: "Scope of robustness" (single user, no overengineering) and "Tests" (one test per behavior, start processes only for OS integration).
- Never stop the user's real tray or agent sessions, and never use the default data dir. Stopping a leaked tray on an `artifacts/unit-tests` data dir is the user's call; ask first.
- The fix must keep Claude Code and Codex parity in any provider-specific test fixtures.

## Other open threads, for context only

- `simplify-c-session-identity` is awaiting this installed check, then a commit (main checkout, branch `simplify-c-session-identity`).
- `simplify-d-hook-start-and-doctor` is proposed, with 0 of 10 tasks done. It touches hook-started trays, which may relate to question 1.
- Deferred from simplify-c: write-only selection fields (`SelectionStore`, `SelectionOperation`, `SelectionReceipts`), and test duplicates in `IdentityHistoryTests` and `IdentityRecoveryPolicyTests`.
