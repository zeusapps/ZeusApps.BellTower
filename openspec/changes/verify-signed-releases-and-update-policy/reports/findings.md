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
| DEV-2 | developer | Claude Code 2.1.332 / role default | none: role default | real public key swap; capability row `unverified`; ANALYSIS-001..006; baseline `337b2fb` | `evidence/full-run.md` (update) | n/a | assigned |

## Summary

| ID | Source report(s) | Task / requirement | Severity | Blocking decision | Status | Owner | Latest verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| ANALYSIS-001 | [analysis-001](analysis-001.md) | 1.2 | suggestion | no | assigned | DEV-2 | n/a |
| ANALYSIS-002 | [analysis-001](analysis-001.md) | 1.1, 1.2 | suggestion | no | assigned | DEV-2 | n/a |
| ANALYSIS-003 | [analysis-001](analysis-001.md) | 2.1 | suggestion | no; conflicts with task 2.1 wording | assigned | DEV-2 | n/a |
| ANALYSIS-004 | [analysis-001](analysis-001.md) | 2.1 | suggestion | no | assigned | DEV-2 | n/a |
| ANALYSIS-005 | [analysis-001](analysis-001.md) | 4.1 | suggestion | no | assigned | DEV-2 | n/a |
| ANALYSIS-006 | [analysis-001](analysis-001.md) | 1.2 (pre-existing) | suggestion | no | assigned | DEV-2 | n/a |

## History

- 2026-11-30: Plan rescoped with the user (ECDSA P-256, tray checkbox, feed-only signatures, key change by release). Real key not provided yet; 1.1 uses a placeholder public key, to be replaced before the first signed release.
- 2026-11-30: DEV-1 returned done; two out-of-task edits (DiscoveryTests request counts, CapabilityMatrix row) accepted into scope. QA-1: no findings. AN-1: ANALYSIS-001..006, all suggestions; by the severity gate none gets a fix round, so the cleanup round is offered to the user. AN-1 observations triaged by the orchestrator: (a) until the first signed release, a build from this branch reports "Release is not signed." on Check for updates and `update --check` exits non-zero, because the latest feed release 0.1.11 has no `.sig`; affects only dev builds before that release, recorded as a known limitation; (b) the capability row says supported while the key is a placeholder and no real signed release exists; offered to the user with the cleanup round.
- 2026-11-30: User generated the release key pair, stored the private key as `RELEASE_SIGNING_KEY` in the new `release` environment (tag rule `v*`, created by the orchestrator at the user's request) and supplied the public key (P-256, DER SHA-256 `8b683ca840e90d4075443dddb8fb8c7a1cbcce75bb42234a07728bd91156fbee`). User asked for the cleanup round: ANALYSIS-001..006 assigned to DEV-2 together with the key swap and marking the capability `unverified` until the first signed release. ANALYSIS-003 accepted against the original task 2.1 wording; tasks 2.1 and the design Verification bullet updated.
