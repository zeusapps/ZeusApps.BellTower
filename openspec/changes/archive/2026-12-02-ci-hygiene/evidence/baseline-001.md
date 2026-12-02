# Baseline selection check (task 2.1)

Check: the "Previous published baseline" step's PowerShell was extracted from `.github/workflows/validate.yml` unchanged and run locally with `pwsh` against the real repository (read-only `gh` calls), in a scratch directory whose `Directory.Build.props` carried the built version under test. `GITHUB_OUTPUT` pointed at a scratch file. The YAML parses (`yaml.safe_load`).

Published stable releases at check time (newest first): v0.2.0, v0.1.11, v0.1.9, v0.1.8.

| Built version | Expected | Log line | Step output |
|---|---|---|---|
| 0.2.0 | v0.1.11 | `Baseline: published v0.1.11` | `archive=artifacts/update-acceptance/published/bell-tower-0.1.11-win-x64.zip` |
| 0.2.1 | v0.2.0 | `Baseline: published v0.2.0` | `archive=artifacts/update-acceptance/published/bell-tower-0.2.0-win-x64.zip` |
| 0.0.1 | fixture | `Baseline: none older than 0.0.1; compiled fixture` | none |

All three runs exited 0 and the archives downloaded. The list and download failure paths throw (`Release list failed.`, `Previous release download failed.`) and are not exercised here.
