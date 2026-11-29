# Implementation 001

Tasks 1.1, 2.1, 3.1, 4.1, 4.2 implemented; 5.1 checks run. Baseline `c66c388`.

## Decisions

- Decision 1: `ChangeOrigin` keeps `user` and `launch`. `WorkSubject` is `PinnedChange ?? ActiveWork`.
- Decision 2: `IdentityInheritance` and all fork paths of the history reader are gone, including the Codex first-line proof read and the `thread_settings_applied` boundary.
- Decision 3: no `WorkFloorAt`, `WorkBranch`, `Retained` tier, `Release`, `Describe` or `RetainedAsync`. `CheckoutPolicy.ApplyBranch` is deleted outright instead of reduced: the resolver already records `ObservedBranch`, so a branch-observing method would be an empty wrapper. `WorkClear` had only the history scope left, so the enum is gone and `WorkPolicy.Clear(identity)` is the history restart.
- Removed field `CheckoutWork` (it only served the retained rule) and `ChangeSource` markers other than `user` and `launch`.
- `[JsonExtensionData]` on `SessionIdentity` would carry the removed fields through every save. `SessionIdentity` now implements `IJsonOnDeserialized`: on read it removes the removed field names from `AdditionalData` (`ForkParent`, `ForkInheritedFrom`, `ForkBoundaryOffset`, `WorkFloorAt`, `WorkBranch`, `ChangeSourceValue`, `Role`, `CheckoutWork`), drops a `Change` without a `user` or `launch` origin, and reads a `retained` checkout source as `launch`. Other unknown fields still survive.
- `CapabilityMatrix` (and so `doctor` and `docs/compatibility.md`): the fork row is now supported for both providers, the "Branch-change checkout retention" row is removed, the live-checks row no longer lists a fork parity gap (release-readiness delta).
- Weak evidence now fills only while there is no pin and no active work (`PinnedChange is null && ActiveWork is null`), in `WorkPolicy` and `OpenSpecSelectionObserver`.

## Tests

Matched `[Theory]` over the provider (Claude Code and Codex):
- `AUserPinAndALaunchChangeWinOverWorkEvidence` (user pin and launch change win over work)
- `StoredFieldsOfEarlierBuildsAreIgnoredAndDroppedOnTheNextSaveAndWorkEvidenceThenSetsTheChange` (no-origin change is not a pin; work sets the change; removed fields dropped, unknown field kept)
- `AForkIsANewSessionWithItsOwnPaletteThatResolvesTheChangeOfItsCopiedHistory`
- `ABranchSwitchKeepsTheChangeUntilNewerEvidenceSelectsAnother` (history) and `ABranchSwitchKeepsTheWorkAndTheCheckoutUntilNewerWorkSelectsAnotherChange` (real worktrees: switch keeps A and the checkout, next work shows B, a provider-cwd worktree keeps its checkout)
- `RecoveryAfterAMonitoringResetPicksTheNewestStrongEvidence`
- the checkout order test `PriorityIsUserPinThenVerifiedProviderEvidenceThenUniqueWorkThenLaunch` is unchanged and still covers pin > provider cwd > unique work > launch.

No mixed-provider test was added: no state is shared between the providers in these rules. Existing mixed tests remain.

Other test edits: tests that set `Change` directly now use `ChangeOrigin.Pin`; the unread-role assertions were removed with the field; `ClearCheckoutOnAnUnpinnedRetainedRow...` and `NoRoleIsShownOrSpoken...` (twin of the speech theory) were deleted. Sizes are in `test-size.md`.

## Docs (4.2)

`docs/session-identity.md` (work rule, checkout order, forks, stored fields), `docs/compatibility.md` (fork row, history native-title row, retention row removed, three fork evidence entries removed, new "Known limitations of session identity"), `docs/follow-ups.md` (ANALYSIS-300 entry removed; the file had no other entry about forks or branch invalidation). `docs/release-notes-0.1.11.md` is a historical release note and was left unchanged.

## Checks (5.1)

| Check | Result |
| --- | --- |
| `dotnet build -c Release --no-restore` | passed, 0 warnings, 0 errors |
| `dotnet test -c Release --no-build --no-restore` | passed, 1898 of 1898 (an earlier run had two load-sensitive failures, `CodexTransportTests.ASupersedingListener...` and `PowerShellModuleTests.SessionFunctions...`, both known flaky per `docs/follow-ups.md`; both pass alone and in the final run) |
| `node --test vscode/service.test.js vscode/focus.test.js` | passed, 39 of 39 |
| `dotnet format ZeusApps.BellTower.slnx --no-restore --verify-no-changes --include <changed .cs files>` | passed |
| `npx openspec validate simplify-c-session-identity --strict` | valid |

Not performed: 5.3 installed check (needs the user's authorization). No live Codex or Claude Code fork capture was made; the fork scenario uses the committed fixtures.
