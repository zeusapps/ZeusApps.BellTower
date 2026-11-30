# Findings: verify-signed-releases-and-update-policy

Orchestrator-owned ledger. Reviewers write their assigned reports; developers write implementation. Preserve entries and dated history across rechecks, resumption, and archive.

## Current orchestrator

Advisory marker; resume and hand-off rules are in the [workflow](../../../../.agents/workflows/openspec-delegation.md#mixed-client-operation).

- Client / version: Claude Code 2.1.332
- Session identity: Claude Code session in the main checkout, branch `verify-signed-releases-and-update-policy`
- Since (UTC): 2026-11-30T17:10:00Z
- Previous owner: none

## Assignments and reservations

| Assignment | Role / owner | Client / model | Model override rationale | Task IDs / target | Report / evidence paths | Reserved new finding IDs | State |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEV-1 | developer | Claude Code 2.1.332 / role default | none: role default | 1.1, 1.2, 2.1, 3.1, 4.1, 4.2; baseline `ac87a86` | `evidence/full-run.md` | n/a | returned: done; `diff=86ab56717ce7` files=14 untracked=5/86f2346085eb; Release build 0 warnings, 1842/1842; openssl verify OK with throwaway key; `DiscoveryTests` request counts changed (third request for `.sig`) and `CapabilityMatrix` row changed to keep `CapabilityMatrixTests` agreeing with the docs: both accepted into scope by the orchestrator; real workflow run not performed (secret pending) |
| QA-1 | qa | Claude Code 2.1.332 / role default | none: role default | 1.1, 1.2, 2.1, 3.1, 4.1, 4.2; `diff=86ab56717ce7` | `reports/qa-001.md` | QA-001..QA-020 (all unused) | returned: no findings; 1842/1842, format and openssl DER check passed; identity unchanged; workflow reviewed from source only, tray click by source inspection |
| AN-1 | code-analyzer | Claude Code 2.1.332 / role default | none: role default | 1.1, 1.2, 2.1, 3.1, 4.1, 4.2; `diff=86ab56717ce7` | `reports/analysis-001.md` (saved by orchestrator; client refused the write) | ANALYSIS-001..ANALYSIS-020 (007-020 unused) | returned: 6 suggestions, no blocking issue; identity unchanged; two out-of-scope observations for triage |
| DEV-2 | developer | Claude Code 2.1.332 / role default | none: role default | real public key swap; capability row `unverified`; ANALYSIS-001..006; baseline `337b2fb` | `evidence/full-run.md` (update) | n/a | returned: done; `diff=1308c39cc133` files=11 untracked=0; ANALYSIS-001..006 applied, row `unverified`, key-change procedure documented; Release build clean; 1840/1841 with `CodexSharedRuntimeServiceTests` stall test load flake (untouched code, passed alone); key swap superseded: the user is regenerating the key pair, so the public key is swapped again before review; follow-up returned: regenerated key (DER SHA-256 `bc98d657...24b2`) in place, no stale key text outside reports, build clean, key-related tests 19/19; `diff=47126a9a2065` files=11 untracked=0 |
| QA-2 | qa | Claude Code 2.1.332 / role default | none: role default | light recheck ANALYSIS-001..006, key swap, capability row, docs + regression; `diff=47126a9a2065` | `reports/qa-002.md` | QA-021..QA-030 (022-030 unused) | returned: ANALYSIS-001..006 applied correctly; key fingerprint, procedure and row verified; 1841/1841; new QA-021 suggestion; identity unchanged |
| AN-2 | code-analyzer | Claude Code 2.1.332 / role default | none: role default | light recheck ANALYSIS-001..006 + regression of the round; `diff=47126a9a2065` | `reports/analysis-002.md` (saved by orchestrator; client refused the write) | ANALYSIS-021..ANALYSIS-030 (all unused) | returned: ANALYSIS-001..006 verified, no new findings; identity unchanged |

## Summary

| ID | Source report(s) | Task / requirement | Severity | Blocking decision | Status | Owner | Latest verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ANALYSIS-001 | [analysis-001](analysis-001.md) | 1.2 | suggestion | no | verified | DEV-2 | [qa-002](qa-002.md), [analysis-002](analysis-002.md) |
| ANALYSIS-002 | [analysis-001](analysis-001.md) | 1.1, 1.2 | suggestion | no | verified | DEV-2 | [qa-002](qa-002.md), [analysis-002](analysis-002.md) |
| ANALYSIS-003 | [analysis-001](analysis-001.md) | 2.1 | suggestion | no; conflicts with task 2.1 wording | verified | DEV-2 | [qa-002](qa-002.md), [analysis-002](analysis-002.md) |
| ANALYSIS-004 | [analysis-001](analysis-001.md) | 2.1 | suggestion | no | verified | DEV-2 | [qa-002](qa-002.md), [analysis-002](analysis-002.md) |
| ANALYSIS-005 | [analysis-001](analysis-001.md) | 4.1 | suggestion | no | verified | DEV-2 | [qa-002](qa-002.md), [analysis-002](analysis-002.md) |
| ANALYSIS-006 | [analysis-001](analysis-001.md) | 1.2 (pre-existing) | suggestion | no | verified | DEV-2 | [qa-002](qa-002.md), [analysis-002](analysis-002.md) |
| QA-021 | [qa-002](qa-002.md) | 1.1 (tasks wording) | suggestion | no | verified | orchestrator | tasks.md reworded by the orchestrator (planning artifact) |

## History

- 2026-11-30: Plan rescoped with the user (ECDSA P-256, tray checkbox, feed-only signatures, key change by release). Real key not provided yet; 1.1 uses a placeholder public key, to be replaced before the first signed release.
- 2026-11-30: DEV-1 returned done; two out-of-task edits (DiscoveryTests request counts, CapabilityMatrix row) accepted into scope. QA-1: no findings. AN-1: ANALYSIS-001..006, all suggestions; by the severity gate none gets a fix round, so the cleanup round is offered to the user. AN-1 observations triaged by the orchestrator: (a) until the first signed release, a build from this branch reports "Release is not signed." on Check for updates and `update --check` exits non-zero, because the latest feed release 0.1.11 has no `.sig`; affects only dev builds before that release, recorded as a known limitation; (b) the capability row says supported while the key is a placeholder and no real signed release exists; offered to the user with the cleanup round.
- 2026-11-30: User generated the release key pair, stored the private key as `RELEASE_SIGNING_KEY` in the new `release` environment (tag rule `v*`, created by the orchestrator at the user's request) and supplied the public key (P-256, DER SHA-256 `8b683ca840e90d4075443dddb8fb8c7a1cbcce75bb42234a07728bd91156fbee`). User asked for the cleanup round: ANALYSIS-001..006 assigned to DEV-2 together with the key swap and marking the capability `unverified` until the first signed release. ANALYSIS-003 accepted against the original task 2.1 wording; tasks 2.1 and the design Verification bullet updated.
- 2026-11-30: The user deleted the first private key without a backup and regenerated the pair before any release used it; new public key DER SHA-256 `bc98d65780fa0a68a5f09ee31a5c1a82fd7fd0754d9b959af25daf3d2c4224b2`, secret updated 18:23:53Z. DEV-2 swapped it in. ANALYSIS-001..006 awaiting verification by QA-2 and AN-2.
- 2026-11-30: QA-2 returned: ANALYSIS-001..006 applied without unexpected behavior change; QA-021 (stale placeholder wording in task 1.1) fixed by the orchestrator in tasks.md.
- 2026-11-30: AN-2 verified ANALYSIS-001..006 with no new findings; QA-2 confirmed no regression (1841/1841). All findings verified. Remaining before archive: none in code; the capability stays `unverified` until the first signed release is published.
- 2026-11-30: Archived at the user's request. The live tray check of the automatic-check toggle was offered and not run (source inspection only); "Publisher-signed updates" stays `unverified` until the first signed release (0.1.12) publishes through the workflow. Delta specs synced into `openspec/specs/application-distribution/spec.md`.
