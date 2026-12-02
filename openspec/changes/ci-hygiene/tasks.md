# Tasks

## 1. Workflow rule

- [x] 1.1 Add the branch-Validate-before-merge rule once, to `.agents/workflows/openspec-delegation.md` "Commits" (design decision 4, revised). Verify that the text covers both clients through the shared file, keeps push behind user authorization, and treats a red run as a finding.

## 2. Published baseline

- [x] 2.1 Change Validate's "Previous published baseline" step to select the newest published stable release with a version lower than the built version (design decision 1), log the choice, and fail on API or download errors. Verify locally by running the step's PowerShell against the real repository with built version 0.2.0 (expects `v0.1.11`), 0.2.1 (expects `v0.2.0`) and 0.0.1 (expects the fixture message).
- [x] 2.2 Update the doc text that describes the update-acceptance baseline (`docs/releases.md` or `docs/development.md`), if any. Verify that no doc still says the baseline is only the latest release.

## 3. Deterministic Codex shared-runtime tests

- [x] 3.1 Wait for the stand-in's accept count in `AStalledSharedBackendBacksOffThePermissionPumpForTheWholeHome` (design decision 2). Verify that the class passes 10 times in a row under artificial CPU load.
- [x] 3.2 Apply revised design decision 3. Tests that expect an answer from a responsive stand-in share one deadline-valued budget. The stalled-backend tests use a frozen clock and the short `Stalled` budget. A configured-value test checks `CodexTransportBudget.Shared` against the 3 s caller literal. Reproduce the "did not answer in time" failure under load before the fix if possible, and record whether it reproduced. Verify that the class passes 10 times in a row under load, and that no behavioral assertion is weakened.

## 4. Review and CI

- [x] 4.1 QA and code-analysis reviews. Verify that both reports exist and every finding is triaged.
- [x] 4.2 With the user's authorization, push branch `ci-hygiene`. Verify that its Validate run passes and logs `Baseline: published v0.1.11`, the newest published release below the built 0.2.0. Then merge into `main`.
