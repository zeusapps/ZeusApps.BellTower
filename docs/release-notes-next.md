# Bell Tower release notes (pending entries)

Status: draft entries for the next release, collected as changes land. Nothing is published.

## One switching path, a stable ingress path, no legacy badge import

For Claude Code and Codex alike:

- `bell-tower update --from PACKAGE.zip` installs a local package, `bell-tower use VERSION` selects any installed version (newer or older). Automatic cleanup is the only payload removal: it keeps the selected version, the newest installed stable release and versions in use, so `use` can always return to the stable release. `scripts/install-dev.ps1` is now a thin wrapper over them. There is no separate rollback: go back with `bell-tower use VERSION`.
- Provider hooks name one stable ingress file in the data directory. Updates and switches replace its bytes, so a switch changes no hook command, needs no setup rerun and asks Codex for no new trust, and sessions that were already running use the selected version's ingress from their next event. Monitoring state may start empty after a switch and refills from the next hooks and transcripts; configuration, manual names, pinned colors and setup ownership are kept.
- `bell-tower import` (the legacy badge import) is removed.

### One-time step after upgrading to this release

1. Rerun `bell-tower setup --host-bridge --apply` once. It rewrites the owned hook commands of both clients to the stable path and removes the old per-hash images.
2. Trust the changed hooks once in Codex `/hooks`.
3. Restart the Claude Code and Codex sessions that were started before the rerun.

Until you do, `doctor` reports `hookStart.ingressImage` as `per-hash (run setup once)` for the provider whose hooks still name an old image.

### Known limitation

`bell-tower use` for a version built before the stable path existed runs that version's own coordinator, which does not replace the stable ingress file. The newer ingress stays in place (both speak capture-v1) and `doctor` reports `mismatch`.
