# Spec Delta

## MODIFIED Requirements

### Requirement: Conversation and running attachment identity
Bell Tower SHALL distinguish provider session identity from the current process attachment and terminal destination. Titles, working directories, branch names, and bare process IDs MUST NOT be the sole identity of a session. A hook capture that cannot identify its agent process SHALL NOT give a conversation a new identity: for both Claude Code and Codex, and for Bell Tower and plain launches alike, every such capture of one provider conversation SHALL resolve to the same stable placeholder attachment derived from the provider and its session, and SHALL claim no process, host, terminal or presentation.

#### Scenario: Identical titles in separate terminals
- **WHEN** two running sessions have the same title and working directory
- **THEN** Bell Tower tracks them separately and routes each focus request to its own registered attachment

#### Scenario: A process ID is reused
- **WHEN** an old attachment has ended and another process obtains its process ID
- **THEN** old events and focus targets are not associated with the new process merely because that ID matches

#### Scenario: No hook of a conversation finds its agent process
- **WHEN** a Claude Code or Codex conversation emits several hooks and none of them can identify the agent process
- **THEN** Bell Tower keeps one session on one placeholder attachment, applies every event to it, shows its waits, and does not record one attachment per hook

#### Scenario: Placeholders of separate conversations
- **WHEN** two conversations of the same or different providers both have only process-less captures, including in the same working directory
- **THEN** each conversation has its own placeholder and its own independent session state

### Requirement: Recoverable attachment health
Bell Tower SHALL expose verified-live, confirmed-ended and unverified attachment health separately. An incomplete managed provider attachment lacking a process SHALL be recaptured on later evidence; a durable verified launch-shell identity SHALL remain available independently of consumed palette metadata. Unowned/shared-runtime modes for both clients SHALL use the same safety policy without being mislabeled failed managed captures.

A conversation bound to a placeholder attachment SHALL be upgraded when a later capture of the same provider conversation proves a direct agent process. The upgrade SHALL rebind the session to that direct attachment while keeping its waits, turn, episode and tracked operations, and SHALL NOT need a new registration. A Bell Tower launch SHALL upgrade a session only after it passes the same launch proof that a first capture would need, and then SHALL apply that launch's name, change and palette unless the user has already set them for that conversation. A process-less capture for a conversation already bound to a direct attachment SHALL be applied to that attachment without changing its process, host or presentation. The exception is a registration that begins a new run (the conversation ended, or it is a resume), which SHALL bind to the placeholder like any registration, so that the new run's next identified hook upgrades it. A conversation bound to a proven shared backend SHALL NOT be upgraded by these rules.

An inherited launch identifier SHALL NOT, without process proof, give direct ownership to a capture that the shared adoption policy fails closed. A Bell Tower launch of a provider that cannot share a backend (today Claude Code) SHALL keep its launch identity when no process is found, as an incomplete managed attachment.

The rules SHALL be the same for Claude Code and Codex. They SHALL differ only by whether the provider can share a backend.

#### Scenario: Temporary capture failure
- **WHEN** a managed provider registration has no agent or shell identity and a later hook has valid ownership evidence
- **THEN** the same conversation is repaired without changing its palette or creating a new wait

#### Scenario: Bell Tower launch whose first hook misses the process
- **WHEN** a Bell Tower launched Claude Code or Codex conversation's first hook cannot identify the agent process and a later hook identifies it and passes the launch proof
- **THEN** the conversation is upgraded to the launch's attachment, keeps any wait already shown, applies every later prompt, permission request and completion, and shows the launch's name, change and palette

#### Scenario: Plain launch whose first hook misses the process
- **WHEN** a plain Claude Code or Codex conversation's first hook cannot identify the agent process and a later hook identifies a direct agent process
- **THEN** the conversation is upgraded to that process's own attachment and every later event is applied, with no launch name, change or palette

#### Scenario: Process-less hook after identification
- **WHEN** a conversation is bound to a direct attachment and a later hook of that conversation cannot identify the agent process
- **THEN** the event is applied to the existing attachment, and its process, terminal destination and presentation are unchanged

#### Scenario: Resume hook misses the process
- **WHEN** an ended or resumed Claude Code or Codex conversation's resume hook cannot identify the agent process and a later hook of the new run identifies it
- **THEN** the conversation is upgraded to the new run's attachment and its later events and waits are applied, and the previous run's state is not revived

#### Scenario: Unproven launch evidence
- **WHEN** a later hook carries an inherited Bell Tower launch identifier but its process fails the launch proof
- **THEN** the conversation is not given the launch's identity or presentation; it is upgraded only to that process's own direct attachment, if one is proven, and otherwise stays on its placeholder

#### Scenario: Proven shared backend
- **WHEN** a Codex conversation is bound to a proven shared backend and a later hook comes from a different process
- **THEN** the shared binding is not upgraded, and only a registration rebinds the conversation, as before

#### Scenario: Mixed providers with process-less starts
- **WHEN** Claude Code and Codex conversations, Bell Tower and plain launches, all start with process-less first hooks at the same time
- **THEN** each conversation is upgraded or kept independently, and none takes another's identity, palette, waits or terminal destination

#### Scenario: Replay of older observations
- **WHEN** the tray replays observations recorded by an older version that did not mark placeholder captures
- **THEN** those observations are applied with the earlier binding rule and no stored record is rewritten

#### Scenario: Verified shell exits
- **WHEN** a managed provider attachment has no agent identity but its durable owning shell is confirmed gone
- **THEN** the attachment is reconciled as ended

#### Scenario: No evidence after grace
- **WHEN** an incomplete managed provider attachment receives no fresh evidence for the configured grace, default ten minutes
- **THEN** it becomes unavailable and leaves actionable alerts without being falsely labeled confirmed-dead; restart preserves that status
