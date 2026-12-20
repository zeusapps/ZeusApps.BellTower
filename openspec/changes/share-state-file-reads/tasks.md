# Tasks

## 1. Implementation

- [x] 1.1 In `src/BellTower/IO/AtomicFile.cs`, make `Read` open the file with `FileShare.ReadWrite | FileShare.Delete` and decode it as UTF-8, keeping the 16 MiB limit and the missing-file result (design decision 1). Make `Write` use `File.Replace` when the target exists and `File.Move` when it does not (design decision 1a). Verify with one test in `tests/BellTower.Tests/IO/StorageTests.cs`. The test holds the file open the way `AtomicFile.Read` does, checks that `AtomicFile.Write` replacing it succeeds, and checks that a later `Read` returns the new content. It must fail with the old `File.Move` writer. Writing a file that does not exist yet must keep working; the existing storage tests cover that.
- [x] 1.2 In `src/BellTower/Tray/TrayApplication.cs`, add `UnauthorizedAccessException` to the `RefreshOverview` exception filter so it logs `overview-refresh-failed` like an I/O failure (design decision 2). Verify by reading the diff. No test is added: the method is `async void` tray glue, and the filter is the whole change.

- [x] 1.3 Review follow-ups, approved by the user on 2026-12-20 (ANALYSIS-001, ANALYSIS-002 and the snapshot-read question; design decision 3):
  - Remove `VsCodeNavigator.ReadRegistration` and read registrations with `AtomicFile.Read<HostRegistration>`. Point `RegistrationReaderCoexistsWithAWriterThatHoldsTheFile` at `AtomicFile.Read`, so it covers reader-side sharing.
  - Switch `ConfirmationEvidence.Read` and `CaptureHealthReporter.Lag` to `AtomicFile.Read`, keeping their existing results for missing, oversized or invalid files.
  - Add `UnauthorizedAccessException` to the `IdentityPresentationStore.Read` catch.

  Verify:
  - The coexistence test fails when `AtomicFile.Read` goes back to `File.ReadAllText` and passes with the fix.
  - The existing VS Code navigation, confirmation and capture-health tests pass.

## 2. Validation

- [x] 2.1 Run the full test suite and confirm it is green.
- [ ] 2.2 Installed check: run a dev build's tray with at least one Claude Code session and one Codex session whose status lines are active, for about 10 minutes. Confirm that no exception dialog appears, and check whether the local log has `overview-refresh-failed` entries. Record which providers were exercised. This is a field observation: the race is timing-dependent, so a clean run does not prove it is fixed, and the regression test is the proof.
