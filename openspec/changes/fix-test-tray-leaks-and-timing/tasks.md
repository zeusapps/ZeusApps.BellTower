# Tasks

Read first: `proposal.md`, `design.md` and `.agents/roles/project-facts.md` ("Scope of robustness" and "Tests"). This change edits tests, test helpers, CI and docs only. If a fix seems to need a product change, stop and report it.

Never stop the user's real tray or sessions, and never use the default data dir. Kill only processes whose `--data-dir` is a workspace root under `artifacts/unit-tests`.

## 1. Leak sweep

- [x] 1.1 In `TestWorkspace.Dispose`, before deleting `Root`, kill and wait for every `bell-tower` process whose parsed `--data-dir` equals `Paths.Root` (design decision 1). Remove the tray-teardown `finally` blocks in:
  - `CliTests.LaunchForwardsAgentArgumentsAndKeepsOwnMetadataSeparate`;
  - `CliTests.DetachedTraySurvivesStartingProcessAndManagementIsScoped`, which keeps its own assertion that `exit` stops the tray;
  - `PowerShellModuleTests.SessionFunctionsLaunchNativeChildrenAndRestoreShellEnvironment`.

  Verify with one test: start a detached tray with `bell-tower start --silent` on a workspace, dispose the workspace, and assert that no process names that data dir. Also assert that a `bell-tower` process on a sibling data dir sharing the path prefix survives.

## 2. Provider home isolation

- [x] 2.1 Make `StandIns.ScrubEnvironment` take the workspace and set `CLAUDE_CONFIG_DIR` and `CODEX_HOME` under `<Root>/home`, unless the caller already set them. Route `CliTests.Run` and the PowerShell test's shell start through it (design decision 2). Verify that the suite passes. Also verify with an existing provider theory, not a new test, that a tray started by `CliTests` resolves both provider config paths inside the workspace: check `provider-titles.json` keys or doctor output.

## 3. Deterministic timing

- [x] 3.1 In `CodexTransportTests` and `CodexSharedAccessTests`, give every test that asserts a non-timeout failure or a success a generous budget. Keep `Quick` only where Timeout is the asserted outcome. Replace elapsed wall-clock assertions with the injected schedule or clock, or remove them where the outcome assertion covers the behavior (design decision 3). Verify that `DefaultProvenanceRequiresTheCodexImageEvenWithASharedBackendCommandLine` still asserts ImageMismatch and that both classes pass.
- [x] 3.2 In `AudioQueueTests` and `WindowsUserIdleSourceTests`, change waits for expected events to `StandIns.Deadline`. Replace fixed `Thread.Sleep` calls with fake-clock advances or events. Verify that both classes pass, including `NativeProbeExceptionReturnsUnknownInsteadOfEscapingDoctor` and `ResolvedReminderDuringAggregateToneCancelsAggregateSpeech`.
- [x] 3.3 In the PowerShell test, wait (with `Deadline`) for the launched tray to be running before reading state, and retry the final `Drain` until `Deadline` instead of failing on the first "state is busy". Change its other 10–12 s waits to `Deadline`. Verify that all 8 theory rows pass.
- [x] 3.4 Run `NativeAdoptionReconcileTests` as part of one full suite run and record which assertion fails, if any, in `evidence/native-adoption.md`. If the cause is a real-time wait, apply design decision 3. If no failure appears, record that and change nothing. If the cause is not timing, report it instead of fixing it.

## 4. Remove the retry stopgap

- [x] 4.1 Run `dotnet test -c Release --no-build --no-restore` once over the full suite, then list `bell-tower` processes whose command line names an `artifacts/unit-tests` data dir. Record both results in `evidence/full-run.md`. The run must have zero failures and zero leftover processes. A failure gets a fix within the rules above, followed by one new run.
- [x] 4.2 Replace the `./scripts/test-with-retry.ps1` step in `.github/workflows/validate.yml` with `dotnet test -c Release --no-build --no-restore`, and delete `scripts/test-with-retry.ps1`. Update `docs/follow-ups.md`: remove the load-sensitive-failures entry, and leave the handoffs alone, since they are history. Verify that `grep -r test-with-retry` finds only `docs/handoffs`, the archive and this change.
