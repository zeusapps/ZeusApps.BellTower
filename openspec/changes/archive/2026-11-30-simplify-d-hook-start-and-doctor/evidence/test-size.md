# Test and product code size (task 4.1)

Lines of C# under each tree, excluding `bin` and `obj`: `find <tree> -name '*.cs' | xargs cat | wc -l`.

| Point | `tests/` | `src/` |
| --- | --- | --- |
| `main` at `1c3c499` (as given in the task) | about 35,200 | about 21,700 |
| Baseline `d358079` (measured by the orchestrator) | 29,463 | 20,672 |
| After this change (working tree, after fix round 1) | 28,501 | 20,102 |

Notes:

- `tests/` fell by 962 lines against the baseline and `src/` by 570.
- `HookTrayStartTests` went from 965 to 553 lines. The tests of the scheduled task, the job guard, the environment-marker block copy, the reparse-point launcher cases, the bucketed attempt claim and the linked-token sign-in selection are gone with their code. The failed-start test stays a theory over Claude Code and Codex. The provider-independent gates (running tray, user stop, pending and stale update marker, missing launcher record) are one table theory over `TryStart` with an injected shell, the launcher record checks test `LauncherProblem` directly, and one process test keeps the hook output `{}` under a user stop. The fix round also removed `DeleteLegacyRecords` with its test.
- `CapabilityMatrixTests` went from 344 lines to 134: it checks states, one-sentence reason length, the doc rows and the per-provider states, not prose.
- `tools/` is outside this count: `tools/BellTower.Ingress.Bench` (353 lines) and `ProductionSnapshot` (182 lines) are deleted there. The fix round also deleted the harness's scheduled-task sweep and `schtasks` tool and folded `tools/Shared/HookTiming.cs` into the harness project.
