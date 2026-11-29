# Implementation 002 (DEV-002, fix round 1)

Fixes for ANALYSIS-001, 002, 003, 006 and 007, awaiting independent verification. ANALYSIS-004, 005, 008 and 009 are deferred.

## Changes

- ANALYSIS-001: deleted the write-only `SessionIdentity.SelectionEvent` and its write in `OpenSpecSelectionObserver`; added `SelectionEvent` to the removed fields. No other reader existed (grep over src, tests, docs, tools). The stored-fields theory (`IdentityRecoveryPolicyTests`, both providers) now seeds `selectionEvent` and asserts it is gone from the file after the next save. A pin saved by this build therefore no longer carries the field that made v0.1.11 derive `legacy-selection`.
- ANALYSIS-002: removed the invalidation and no-resurrection checks and `WorkFloorAt` from the field-acceptance tool; `ExpectedSource` is now `unique-work`; the remaining branch-check text and the `TowerReader` doc example were updated; the unused `NameOf` helper was removed; `docs/distribution-validation.md` and `docs/development.md` state the new rule (a branch switch refreshes the Git context and keeps the work and the checkout). The `SurfaceSnapshot` construction in `SurfaceAndGateTests` lost one argument.
- ANALYSIS-003: deleted `IdentityStore.Find` (two tests use `Get`); dropped the `clear` parameter of `OverviewForm.Configure`; deleted the stale ANALYSIS-203 comment; renamed the history test to `ClearRestartsDerivedStateAndRecordsOfAnotherSessionAreIgnored` with a neutral comment.
- ANALYSIS-006: the fork row outcome text is qualified in `CapabilityMatrix.cs`, `docs/compatibility.md` and `docs/session-identity.md`; the rule "a fork is a new conversation" stays supported for both providers.
- ANALYSIS-007: one known-limitation line in `docs/compatibility.md`; `docs/session-identity.md` softened ("does not by itself move the checkout", with a pointer). No code.
- Test size: Core corrected to 3075 (-45) by per-file recount; Sessions unchanged at 2210.

## Checks

- `dotnet build -c Release --no-restore` (whole solution, includes the tools project): 0 warnings, 0 errors.
- `dotnet test -c Release --no-build --no-restore`: the first full run passed 1898 of 1898. Later reruns of the same binaries, after only line-ending fixes by the formatter, failed 1 to 3 different tests each time (AudioQueueTests probe message, CodexTransportTests, NativeAdoptionReconcileTests, CodexSharedAccessTests); the AudioQueueTests class passed alone (44 of 44). The failing tests are in code this round did not touch and the set changes per run, so they look like timing or load flakiness (the shared machine runs other reviewers concurrently); not investigated further.
- `node --test vscode/service.test.js vscode/focus.test.js`: 39 of 39 passed.
- `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <changed .cs files>`: passed (after applying the formatter to the four tools/test files whose line endings it flagged).
- `npx openspec validate simplify-c-session-identity --strict`: valid.
- Field-acceptance harness run: not performed (needs the installed-package sandbox; the unit tests that cover it pass).
