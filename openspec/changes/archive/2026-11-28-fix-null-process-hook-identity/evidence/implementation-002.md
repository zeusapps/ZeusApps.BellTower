# Implementation 002: fix-null-process-hook-identity (correction to DEV-001)

Same tasks as implementation-001.md (left as it is). Nothing is committed. Baseline `b187a3f`.

Review identity (`./scripts/review-identity.ps1 -Baseline b187a3f -Paths src tests tools docs`):
`Summary: head=b187a3f baseline=b187a3f files=25 diff=07fc9657fa2b untracked=5/9594d2f9a421`

## Correction applied

Limitation 3 of implementation-001 (a Bell Tower Claude Code launch with no process lost its launch palette and its launch-shell ending) was a regression the design caused. Fixed per the amended design decision 1 and task 1.1.

- `NativeAdoption.IsPlaceholder` now also requires that the identifier varies between hooks of one conversation: the fail-closed shared-shaped identifier (`<provider>-session-<24 hex>`), or a random 32-hex identifier whose producer ownership is not `managed`. A capture with a launch identifier that the shared policy keeps direct (`Apply` reports it dedicated, which today is a Bell Tower launch of a provider that cannot share a backend, so Claude Code) is not a placeholder. It keeps `att-`, its launch palette, recapture on later evidence and ending with its verified launch shell. The provider difference is only the existing `MayShareBackend` fact inside `Apply`; there is no provider branch in the policy. A Codex Bell Tower launch with no process still fails closed to the shared shape, is a placeholder, upgrades after the launch proof and then gets the launch presentation (unchanged).
- Reverted `PrelaunchPresentationTests`, `PowerShellModuleTests` and `LaunchConsumptionAllocationTests` to the baseline (`git checkout`). They pass unchanged with a process-less agent, including in a run detached from any provider ancestor (the earlier CI-like failure mode).
- Added matched tests: `PlaceholderClassificationTests.AClaudeBellTowerCaptureWithNoProcessKeepsItsLaunchIdentifierAndACodexOneBecomesAPlaceholder`, and `PlaceholderAdoptionTests.AClaudeBellTowerLaunchWithNoProcessIsNotAPlaceholderAndKeepsItsLaunchIdentity` (both ingestion paths: stays on `att-`, launch name and palette at creation, same attachment repaired by the identifying hook, session never moves). The Codex Bell Tower tests (placeholder, upgrade, launch presentation once, user values kept, nested agent, unproven launch) now run for Codex only; Claude Bell Tower is not a placeholder. The mixed test expects the Claude launch on `att-` from its first hook and every other conversation on its placeholder.
- Docs and diagnostics updated where they described the Claude managed case as a placeholder: capability matrix row (Claude and Codex text), `docs/compatibility.md`, `docs/architecture.md`, `docs/distribution-validation.md`. Doctor labels only real placeholders (the attachment-health text needed no change).

## Recorded deviation (accepted): presentation from a `LaunchPresentationPending` mark

The launch name, change and palette at an upgrade are applied from `SessionIdentity.LaunchPresentationPending`, set when a placeholder capture creates the identity, not from reducer state, because `HookIngestor` has no tray state. It gives "once" on both ingestion paths. Consequence: an identity created before this change (an open 0.1.11 conversation) has no mark, so its session is upgraded and recovers at its next identified hook, but no launch name, change or palette is applied to it. The palette guard uses the optional `PaletteOrigin` (an identity without it keeps its palette).

## Harness (limitation 1 of DEV-001, accepted in principle)

Not re-run, as instructed. The one run in implementation-001 (173 of 177 passed; the 4 failures were the Codex `upgrade/` and `reupgrade/` `wait-plain` expected failures that no longer occur) predates this correction. The correction only changes Claude Bell Tower process-less captures back to the baseline behavior, which the harness `ghost` and `heal` conversations (Bell Tower-launched Claude Code) exercise; those checks were not re-run, so QA's single run on the final target is what verifies them. The harness edits from DEV-001 stay as they were.

## Checks

- `dotnet build -c Release --no-restore` -> passed (0 warnings, 0 errors).
- Affected tests (`Placeholder*`, `CapabilityMatrix`, `LaunchConsumption`, `PowerShellModuleTests` launch tests, `PrelaunchPresentationTests`) -> passed.
- Full .NET suite via `scripts/test-with-retry.ps1`, detached from any provider ancestor -> passed (exit 0, 2337 tests). Two flakes failed first and passed on retry: `WindowsUserIdleSourceTests.PlaybackFreshRequestJoinsAnOlderPollThenRequiresASecondObservation`, `WindowsUserIdleSourceTests.QueryFailureSettlesToUnknownWithoutEscapingTheObserver`. An earlier full run of this correction (before the final classification fix) failed the reverted Claude launch tests and `AudioQueueTests.ResolvedReminderDuringAggregateToneCancelsAggregateSpeech` (a flake; passed on retry); that run led to the random-identifier-with-managed-ownership rule above, because Bell Tower launch identifiers are themselves 32-hex GUIDs.
- `dotnet format --verify-no-changes --include <changed .cs files>` -> passed (after running the formatter on my files, which changed whitespace only; the Placeholder and CapabilityMatrix tests were re-run afterwards and passed, the full suite was not repeated for that whitespace-only step).
- Node tests, task 6.3, harness -> not run.

## Pending release notes

Unchanged from implementation-001, with one clarification: a Bell Tower-launched Claude Code conversation whose hooks do not find the agent process is unaffected by this fix (it keeps its managed launch attachment); the placeholder applies to plain Claude Code and to Codex.
