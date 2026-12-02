# Tasks

## 1. Diagnosis

- [x] 1.1 Reproduce the strip test at 100 % scaling (96 DPI) using design decision 1. Record `PixelScale`, `DesiredPixelSize` and `PixelBounds` after the 2-chip and 4-chip placement, for a hidden window and for a shown window (`Present()`), and at 150 % for comparison. Save the results as `evidence/diagnosis-001.md`. Verify that the evidence states the cause and classifies it as product or test. If local reproduction fails, stop and report, because the diagnostic branch push needs user authorization.

## 2. Fix

- [x] 2.1 Apply the fix that matches the classification (design decision 2), shared for both clients. Verify that `StripWindowTests` pass at 96 DPI and at the local scaling, and that the corner assertion is not weakened.
- [x] 2.2 Make `AudioQueueTests.NormalAndReminderLikeMixedProviderAggregatesUseSharedPolicy` deterministic (design decision 3), with no product change unless reported. Verify by running the theory 20 times in a loop with no failure.

## 3. Review and CI

- [x] 3.1 QA and code-analysis reviews. Verify that both reports exist and every finding is triaged.
- [x] 3.2 With the user's authorization, push the fix branch. Verify that the Validate run on the branch passes, then merge into `main`. Release `release-0-2-0` resumes at task 4.1.
