# Codex hook trust probe (task 1.1)

**Result: keyed on the command text: stable file path.** Decision 4 of the design takes its main branch (stable ingress file). The launcher fallback is not used.

Codex CLI `0.172.0` (the CI-pinned `@openai/codex` version), Windows, disposable `CODEX_HOME`, disposable data. Nothing in the user profile or the real installation was touched.

## Source reference

openai/codex at tag `rust-v0.172.0`, `codex-rs/hooks/src/engine/discovery.rs`:

- `hook_hash(event_name, matcher, group, normalized_handler)` builds a `NormalizedHookIdentity { event_name, group }`, where the group carries the matcher and the handler config (type, command text, timeout and the other handler fields). It serializes that to TOML and returns `version_for_toml(..)`, a `sha256:` string. Its doc comment says it hashes "a normalized, config-derived identity instead of source text".
- `hook_trust_status(.., current_hash, trusted_hash)` returns `Trusted` only when the stored `hooks.state.<key>.trusted_hash` equals that hash, `Modified` when a stored hash differs, `Untrusted` when none is stored.
- Nothing in this path reads the bytes of the file a command runs. TUI trust writes (`codex-rs/tui/src/hooks_rpc.rs`) store exactly `current_hash` under `hooks.state`.

## Probe

A throwaway Node script (not committed) drove Codex's real components:

1. Disposable `CODEX_HOME` with a `config.toml` pointing the model provider at a local fake Responses endpoint (the approach `ProviderHookProbe` uses, but without `--dangerously-bypass-hook-trust`), `hooks.json` with one `SessionStart` command that runs `hook.exe` and appends its output to a marker file.
2. `hook.exe` starts as one executable (bytes A).
3. `codex app-server` over stdio: `hooks/list` reports the hook; `config/batchWrite` on `hooks.state` trusts it with the reported `currentHash` (what the TUI `/hooks` screen does); `hooks/list` again.
4. `codex exec` runs the hook through Codex's real hook runner.
5. `hook.exe` is replaced at the same path by a different executable (bytes B). `hooks/list` and `codex exec` again.
6. Control: the command text gets one extra trailing space, then `hooks/list`.

## Observed

| Step | trustStatus | currentHash (prefix) | Hook ran? |
| --- | --- | --- | --- |
| Before trust | `untrusted` | `sha256:a17160dedb226` | No (marker absent after `codex exec`) |
| After trust, bytes A | `trusted` | `sha256:a17160dedb226` | Yes (marker holds bytes A's output) |
| Same path, bytes B | `trusted` | `sha256:a17160dedb226` (unchanged) | Yes (marker now also holds bytes B's output) |
| Control: command text changed by one space | `modified` | `sha256:de99ebd23652a` | not run |

Replacing the file at an unchanged path keeps the hook trusted and runs the new bytes. Changing the command text invalidates trust. Both Claude Code and Codex hook commands name the stable path in the same way, so the stable-file design needs no re-trust after an update.

## Limitation

The probe covers the hook definition and trust model of Codex 0.172.0 only. A later Codex version that starts hashing the referenced file would break the stable-path design, and doctor's `mismatch` fact is the signal that something differs.
