# Before Crew: manifest

This folder keeps the files that the change `adopt-crew` replaces or deletes. Each copy is the committed file at commit `93af759` (tag `pre-crew`), written as bytes, so line endings are kept and the SHA-256 of the copy equals the hash below.

Files marked `listed` are generated OpenSpec files. They are not copied: OpenSpec rewrites them and the tag holds them. `.agents/skills/install-dev-build/` and `.claude/skills/install-dev-build/` stay as they are and are not listed.

To restore a file: `git checkout pre-crew -- <path>`, or copy the file from this folder back to `<path>`.

| Path | SHA-256 | Status |
| --- | --- | --- |
| `.agents/roles/code-analyzer.md` | `6a80accaeafc8ce3cdb8c95762eca7bffd4ccfed6578239105086898def90fce` | copied |
| `.agents/roles/developer.md` | `1375110e09ab3e69aee370d5b765f5635a3814bf8067934e3660da467de4af79` | copied |
| `.agents/roles/project-facts.md` | `1c60b796c1d24f3a5bb12cf8327e10eead570e540962b5c70f9280da771123b9` | copied |
| `.agents/roles/qa.md` | `4108d78386765091dd86a4115753a3f03cce33becf04a0aa0ff59565eef1745e` | copied |
| `.agents/skills/.openspec-target` | `243b0dc9b847e66c440dca985e10fe0ce9e29c379b018ddd5747ba8948f84cc8` | listed |
| `.agents/skills/openspec-apply-change/SKILL.md` | `27862569fe0094adf569d505598f48f78107e1c7efe4f8147a2913913c18e5e7` | listed |
| `.agents/skills/openspec-archive-change/SKILL.md` | `a6fdb8a1dee75270e8948228e70524de1a95f7c54acc7e3921f725b3ab696614` | listed |
| `.agents/skills/openspec-bulk-archive-change/SKILL.md` | `a7ca5de5fdd259c12e6e3a1f889182bc666be5c8e3d4b77c3baa3d88c6abddbb` | listed |
| `.agents/skills/openspec-continue-change/SKILL.md` | `26aef24de1fb98840176f8d7b22b6159ea2def662c1cee2f5478a3e4c78138c2` | listed |
| `.agents/skills/openspec-explore/SKILL.md` | `125d99cc4c4b4e78c5b1e7af689d41d01164b853d7372aa57e3697945e9a8011` | listed |
| `.agents/skills/openspec-ff-change/SKILL.md` | `f9ca54446185b2895eb4f5a0e4f7a889d1dd95e5cd925c0fc90deff9aa89a4be` | listed |
| `.agents/skills/openspec-new-change/SKILL.md` | `52382f0e22c21f718bec40bafa0896e8a92ae3cdf7a9740349c65c74e3f2da8f` | listed |
| `.agents/skills/openspec-onboard/SKILL.md` | `500b347a9d69db2b30f7a7fad2644ad8fa6a9d8b31eaf5b25391293b38f982d7` | listed |
| `.agents/skills/openspec-propose/SKILL.md` | `58d0180986389fc8a2b679a82eac2468ec9e0c67fd93e391e3f6fb15dd6c9cd7` | listed |
| `.agents/skills/openspec-sync-specs/SKILL.md` | `5e6e70f71768b0c87c1ec1f7413a4709a93bef4f4a3a72fab9775d955ed739e8` | listed |
| `.agents/skills/openspec-update-change/SKILL.md` | `06143c47129b92732f02f163d7554bbb45c3df65bda0ac922116fc434b70a1b5` | listed |
| `.agents/skills/openspec-verify-change/SKILL.md` | `604f6e155f3170a706f1fbc30aa53cbe430c09b7f8b5e84fcc582740cb93ed93` | listed |
| `.agents/templates/analysis-report.md` | `ded62cac12483a5cefc562f3d1e7aa18faee9d51694771c9cd6b9de8d0dc3d7f` | copied |
| `.agents/templates/findings.md` | `62af2da98d962968931e027f672789408dd406ef5d0615a82a1d5117498d66f8` | copied |
| `.agents/templates/qa-report.md` | `44ad2086d614f50a1a14fe05a2b9c509f67f3ec456cf9c8754e8f8e7fad4facc` | copied |
| `.agents/workflows/openspec-delegation.md` | `d29b4838ec84a646f7a8ee4ea8f7c3f129f0a50a2c0d37e5d3bcba8335c4badc` | copied |
| `.claude/agents/code-analyzer.md` | `150679d7ea55b85132d56f839d3a0d19a5bba171a69dc279ba24384b8e039be0` | copied |
| `.claude/agents/developer.md` | `69b1b966b4d8d8d0b66e30d06af66387a0d8671cd2bba86a178c087d755fe196` | copied |
| `.claude/agents/qa.md` | `9dea9aa5cf20345f0339ba6941b629d2684491885eaa0df47014cd4284ffb633` | copied |
| `.claude/commands/opsx/apply.md` | `edbc3eb123db1de1421c72ca117378b9aaac9b866276b33cefba7af110f1fdd3` | copied |
| `.claude/commands/opsx/archive.md` | `7fc851f11ec9120889b34ec74ad3afe3af1da56a9a375957ffbc076e2b83c4b4` | copied |
| `.claude/commands/opsx/bulk-archive.md` | `4a71faec7173b915a5a6a07271c51fa365303a1957cebb8afb47afc9e1769048` | copied |
| `.claude/commands/opsx/continue.md` | `48e9b539c11ebf1eb01b9e170a18c78b95c9103d5282a0f158a4a86f08d47754` | copied |
| `.claude/commands/opsx/explore.md` | `00430ea52c82ba535ec111eef1e8e96bb442d75ea34b4e032e5f0cf467dc16c1` | copied |
| `.claude/commands/opsx/ff.md` | `e469bdf50846fa9c89cbf48f93980ae53ac2c2764a600db220ce34fca2dcd83b` | copied |
| `.claude/commands/opsx/new.md` | `c62afc397efe319eec0432dd8c3fd22502ce543d181e45c1baa8ab6f11cde6d7` | copied |
| `.claude/commands/opsx/onboard.md` | `e85c203168fe6b7ff2dd6b05dce376b7b51a4bb5ad341fd8d61619de052a8798` | copied |
| `.claude/commands/opsx/propose.md` | `6cb69de2ff28d549ca6a49b0783dcf8013fc33ee42b8962b89f61c65d01ff027` | copied |
| `.claude/commands/opsx/sync.md` | `a946e1a29b7421e1a6fd1fe1008f23c8b3739b8345f8487bbe1ffcf934fd0bec` | copied |
| `.claude/commands/opsx/update.md` | `ab2066155d0156d96d04563242a92896672b71e422d5935c1003043f821a6f2d` | copied |
| `.claude/commands/opsx/verify.md` | `9436ac3cab2ccfbe469d01d59215e715ef7f28d4187d8901a40c2ee01344223c` | copied |
| `.claude/skills/openspec-apply-change/SKILL.md` | `f35768125764ed64c428cd7c2cf8b94a3137d7b951cc71141d17e43f2d231219` | listed |
| `.claude/skills/openspec-archive-change/SKILL.md` | `9bd2d9f51514cbc4dc92afeae0e6e42f4d9743a115914c7210d1ce237a1e6846` | listed |
| `.claude/skills/openspec-bulk-archive-change/SKILL.md` | `a7ca5de5fdd259c12e6e3a1f889182bc666be5c8e3d4b77c3baa3d88c6abddbb` | listed |
| `.claude/skills/openspec-continue-change/SKILL.md` | `7a87ea57e2d65998ebd8e618d7721a9e48a07de24db4abb793192657a63051c4` | listed |
| `.claude/skills/openspec-explore/SKILL.md` | `4ad21330349c035f13e665fc1debcece02282c869a54ea7f28bdc6b6e11a6319` | listed |
| `.claude/skills/openspec-ff-change/SKILL.md` | `a91e27ac52623c70500d6d810137922c4263233b3f2f329b0f4928d7dd816099` | listed |
| `.claude/skills/openspec-new-change/SKILL.md` | `52382f0e22c21f718bec40bafa0896e8a92ae3cdf7a9740349c65c74e3f2da8f` | listed |
| `.claude/skills/openspec-onboard/SKILL.md` | `1bd725a290ac36eb3cb4a8a5e9121314d09d13ed54967c621e42e5ef337a3cf1` | listed |
| `.claude/skills/openspec-propose/SKILL.md` | `73274cc31b0a1f39cf0a819d74cf05ef3fb76cf59b52582bde253db626d5996e` | listed |
| `.claude/skills/openspec-sync-specs/SKILL.md` | `f5d42f3103f06df44d214a207f88a1c550c6a98d47b45a063d10e4bda947e287` | listed |
| `.claude/skills/openspec-update-change/SKILL.md` | `778e1ab7dc1fb6660693d08a1ed731c09a61e7cb1584a8252d4f5a0ed6dfb55f` | listed |
| `.claude/skills/openspec-verify-change/SKILL.md` | `0344e5451150c57b1dca7f083e9dff0a2f035b64276ae28890c0684e36777616` | listed |
| `.codex/agents/code-analyzer.toml` | `f8411c02d14b83a18beb3d412640cc45314cc158fd1266305cb31bf0583296fc` | copied |
| `.codex/agents/developer.toml` | `8b8bd4ae4b4cd8b75f56f943cfab95a51c635a1de52f29a95aa78b5e64825a7f` | copied |
| `.codex/agents/qa.toml` | `37faf4f09f90b1089ca0e7289bc593f577e20d90a8dd58638f035fc7dadf7b69` | copied |
| `AGENTS.md` | `13278a3dbd8eb4e11d9afbcea4f6641a3f74a0ca317fcbc263834093dd3d47bf` | copied |
| `docs/agent-workflow.md` | `20ff3521e707e38f6c70677e250ef77672fb6573e7e3811d9d0f78a77f3fb14d` | copied |
| `docs/development.md` | `a533f465f6935a2b3075909379630ff2ce4a6dec7c47552069f220d22f73a85e` | copied |
| `openspec/config.yaml` | `2a791b0ccc50e2c2ebbb3ba28692a4ad0e4b6ab94ed2151375ac404d7056e89a` | copied |
| `openspec/changes/reassert-session-background/reports/findings.md` | `55a58122f221c1ed2069ef78a1f11526172f20ea76af101c996d9ed3deb9e5bc` | copied |
| `openspec/changes/release-0-2-2/reports/findings.md` | `370ec7a50b6f1135a969b4a0df86d1d7f1a348df3085db26a191ec9e450c950e` | copied |
| `openspec/changes/share-state-file-reads/reports/findings.md` | `bf5fb68800425b899c3d557dcb5a4c90e57bcfecf93770035ae72e471a22ca41` | copied |
