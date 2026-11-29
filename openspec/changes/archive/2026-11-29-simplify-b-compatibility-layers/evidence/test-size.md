# Test size (lines of .cs)

Measured with `cat <dir>/*.cs | wc -l` per directory (all test files of the directory are at its top level).

| Directory | Before (baseline 758464d) | After | Change |
| --- | --- | --- | --- |
| tests/BellTower.Tests/Core | 3198 | 3120 | -78 |
| tests/BellTower.Tests/IO | 3109 | 2197 | -912 |
| tests/BellTower.Tests/Providers | 6864 | 6444 | -420 |

After counts updated by DEV-002 and DEV-003 (same method; DEV-003 removed two uncalled capture helpers from BoundedStateTests, IO -17). Core grew by 5 lines because the Codex continuing-status step stays a separate test and the merged theory carries the Codex runtime confirmation; IO shrank by the backlog test, the duplicate config assertions and the inline capture.
