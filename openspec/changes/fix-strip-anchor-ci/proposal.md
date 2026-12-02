# Proposal

## Why

The 0.2.0 release is blocked by CI. In Validate run 46867133784, `StripWindowTests.ABottomRightAnchoredStripKeepsItsCornerWhenChipsAreAdded` failed on both attempts on the GitHub `windows-latest` runner. After the strip grows from 2 to 4 chips, its right edge is at -19191 where -19000 is expected. The test passes locally at 150 % display scaling. The `attention-notifications` requirement "Position persistence and display recovery" says the anchored corner stays fixed when the strip's size changes. This applies to Claude Code and Codex chips alike, because both use the same strip. So the failure may be a real drift at 100 % scaling, or a test that reads the window bounds before the window has its new size. We don't know which yet.

`AudioQueueTests.NormalAndReminderLikeMixedProviderAggregatesUseSharedPolicy(reminderLike: False)` also failed once in the same run and passed on the rerun. The test releases the sink before it queues the three items, so playback can start before all three are queued. The release workflow reruns the same validation on the tag, so both failures block publication.

## What Changes

- Find the cause of the strip failure under the runner's conditions, 100 % scaling in particular. The first strip placement and the placement after growth are compared using the window's real pixel bounds.
- If the anchored corner drifts in the product, fix the strip's placement so the corner stays put once the new size is applied. This is shared code for both clients. The existing requirement then holds as written, and its scenario "Strip near the right edge grows" gets a regression test that passes at 100 % and at 150 % scaling.
- If the drift comes only from the test, for example because it reads the bounds of a hidden window before the new size is applied, fix the test so it checks the corner after the size change through the same path the product uses. Do not weaken the assertion.
- Make the audio aggregation test deterministic. All three items must be queued before playback can pick the first one. No product behavior changes. A test seam is added only if the test cannot be made deterministic otherwise, and then it is reported.
- No requirement changes, so `skip_specs` is set. The behavior is already specified.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

None. The fix restores conformance to the existing `attention-notifications` requirement "Position persistence and display recovery".

## Impact

- Possibly `src/BellTower/Tray/StripWindow.xaml.cs` and `src/BellTower/Tray/NonActivatingWindow.cs`, only if the cause is a product defect.
- `tests/BellTower.Tests/Tray/StripWindowTests.cs` and `tests/BellTower.Tests/Tray/AudioQueueTests.cs`.
- CI: a green Validate run on the fix branch is the acceptance. Pushing the branch needs the user's authorization. After merge, `release-0-2-0` resumes at task 4.1.
- Both providers: the strip and the audio queue are shared policy and presentation, so the fix applies to Claude Code and Codex alike, and to mixed strips.
