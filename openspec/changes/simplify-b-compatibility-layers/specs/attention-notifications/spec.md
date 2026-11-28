## MODIFIED Requirements

### Requirement: Shared human-wait confirmation policy
Claude and Codex SHALL normalize their supported approval signals into the same provisional, confirmed, resolved and unverified states. Provider adapters SHALL retain exact attachment/turn targeting and evidence freshness. Observations and snapshots SHALL be read only in the shape the running version writes; observations from older hook images and wait snapshots written by other versions SHALL NOT be re-derived or migrated, and historical timing-only behavior SHALL NOT be kept as an exception to the shared feature.

#### Scenario: Matched approval lifecycle
- **WHEN** equivalent confirmed human waits and automatically resolved requests occur in both clients
- **THEN** the shared policy produces equivalent actionable outcomes with only evidenced source-timing differences

#### Scenario: Late confirmation
- **WHEN** a prompt notification or runtime result arrives after the supported wait or turn resolved
- **THEN** it does not recreate the old episode

#### Scenario: Restart
- **WHEN** confirmed attention is restored after a tray restart of the same version
- **THEN** each provider restores it silently without inventing a new wait
