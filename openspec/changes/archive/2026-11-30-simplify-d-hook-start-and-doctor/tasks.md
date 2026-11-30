# Tasks

Read first: `proposal.md`, `design.md`, the delta spec, and `.agents/roles/project-facts.md` ("Scope of robustness" and "Tests"). This is change 4 of 4. Before starting, check that `simplify-c-session-identity` is implemented on the base branch (`IdentityInheritance` no longer exists). If it isn't, stop and report.

## 1. One hook start route

- [x] 1.1 Remove the scheduled-task route (`HookStartTask`, the task paths in `HookTrayStart` and `HookStartReporter`) and the tray's job check (`TrayJobGuard`, `tray-job.txt`, `JobRefusalRecord`). Reduce `HookStartTaskSetup` to removing a leftover task during setup apply and remove (design decision 1). Verify with tests, one theory over Claude Code and Codex: a failed shell start leaves the capture queued and starts nothing, and setup removes a leftover task.
- [x] 1.2 Simplify the user stop (no linked token), the attempt record (one `last-attempt.txt`) and the launcher record check (design decisions 2 and 3). Leftover `attempt-*.lock` and `tray-job.txt` files are left alone (design, Migration Plan). Verify with tests that map to the spec scenarios: first hook after sign-in, Exit suppresses until `start`, at most one attempt per interval, and no start while an update is pending. Use both providers as theory data.

## 2. Doctor

- [x] 2.1 Turn `CapabilityMatrix`, the long strings in `DiagnosticsReporter` and the other reporters into short facts (design decision 4), delete `IdentityHistoryReader.Capabilities`, which repeated matrix rows, and make each surface name match a row in `docs/compatibility.md`. Rewrite the tests that pin text so they check states and reasons. Verify that `bell-tower doctor` against disposable data prints no line longer than about 200 characters in its capability section, and that every surface appears in `docs/compatibility.md`.

## 3. Dead code and harness

- [x] 3.1 Delete the dead members of ANALYSIS-005 and use `IdentityPath` (ANALYSIS-006), each with its own tests. Verify that the build and the suite pass.
- [x] 3.2 Delete `tools/BellTower.Ingress.Bench`, `ProductionSnapshot` and `ProductionSnapshotTests`, and simplify the run control and `RunControlTests` (design decision 5). Verify that the harness unit tests pass and that `--list` still shows `five-conversations` and `packaged-hook-benchmark`.

## 4. Tests and docs

- [x] 4.1 Apply the "Tests" rules to `HookTrayStartTests` and the diagnostics tests. Delete the duplicates and merge twins into theories. Verify that the suite passes, and record the line counts of `tests/` and `src/` before and after in `evidence/test-size.md`, also against `1c3c499` (tests 35.2k, src 21.7k).
- [x] 4.2 Docs:
  - `docs/hook-ingress.md`: one route, the user stop and the elevated-Exit limitation;
  - `docs/compatibility.md`: the hook-start rows, and the surface names doctor uses;
  - delete `docs/handoffs/next-release-plan.md` and `docs/handoffs/claude-field-reports-0.1.8.md`;
  - remove the 0.1.8 history in `docs/distribution-validation.md`;
  - delete `docs/follow-ups.md` entries whose code no longer exists;
  - in `docs/handoffs/post-0.1.11-handoff.md`, section F: mark the simplification done.

  Verify that no doc describes the scheduled task or the job check as current.

## 5. Acceptance

- [x] 5.1 Run the Release build, the full .NET suite, the VS Code tests, format verification and `openspec validate simplify-d-hook-start-and-doctor --strict`, and record the results.
- [x] 5.2 One QA review and one code-analyzer review of the stable implementation target. Fix blocking findings, and record suggestions as deferred.
- [x] 5.3 Installed check with the user's explicit authorization, on a dev build of this change:
  1. Quit the tray with Exit, and confirm that a Claude Code hook doesn't start it.
  2. Run `bell-tower start`, quit with Exit again, run `bell-tower start` to clear the stop, and end the tray process without Exit (Exit would record a new stop).
  3. Confirm that the next Codex hook after the stop was cleared starts the tray.

  Record the result, or "Not performed".
