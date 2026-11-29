# Test size (task 4.1)

Line counts of all `*.cs` files per directory under `tests/BellTower.Tests`. "Before" is measured at baseline `c66c388` (`git show c66c388:<file> | wc -l`, summed), "after" on the working tree of implementation 002 (Core recounted per file; Sessions unchanged by the fix round).

| Directory | Before | After | Change |
| --- | ---: | ---: | ---: |
| `Sessions` | 3411 | 2210 | -1201 |
| `Core` | 3120 | 3075 | -45 |
| `Providers` | 6444 | 6444 | 0 |

Deleted: the fork, legacy-tier, branch-floor and retained-checkout tests, plus the unreachable `codex-rollout-0.164.0-fork.jsonl` fixture. Added: one theory (provider as data) per new scenario, in `IdentityRecoveryPolicyTests` and `CheckoutResolutionTests`. `Providers` has no test of a removed concept, so it is unchanged.
