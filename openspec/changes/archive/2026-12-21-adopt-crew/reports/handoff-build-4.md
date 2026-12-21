# Handoff: Build 4 (fix round 1)

- Start identity: `files=81 diff=c425154ad989 untracked=19/8c989cdd2875` (matched).
- ANALYSIS-001 / QA-004: Commands now reads "Interface tests (VS Code extension): `node --test vscode/service.test.js vscode/focus.test.js`", run from the repository root.
- ANALYSIS-004: removed the profile intro paragraph; merged the two parity lines of Product rules into one (keeps "parity", the AGENTS.md link, the matched-scenario and mixed-session rules); removed the second "not performed" sentence from Safety (Tests keeps it).
- QA-002: copied the three `reports/findings.md` files from `93af759` as bytes under `before-crew/openspec/changes/<change>/reports/findings.md`; added three rows to `before-crew/manifest.md`. The hashes equal `git show 93af759:<path> | sha256sum` (55a58122..., 370ec7a5..., bf5fb688...).
- ANALYSIS-005: not received; not included.
- `crew check`: no problems.
- End identity: `files=84 diff=01cbe1379781 untracked=22/92debfb92fb6`.
- Not committed; no boxes ticked. Writes: `.agents/profile.md`, `before-crew/`, this file.
