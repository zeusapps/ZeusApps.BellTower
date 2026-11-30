# Session Tracking

## Purpose

Track running Claude Code and Codex sessions consistently while keeping foreground attention, background activity, and terminal ownership independent.

## Requirements

### Requirement: Agent-independent event tracking
Bell Tower SHALL accept lifecycle and attention events from bundled Claude Code and Codex integrations and expose their provider, running status, attention reason, and observation capability. Unsupported observations SHALL be reported as unavailable instead of being presented as confirmed working or waiting.

#### Scenario: Both providers are running
- **WHEN** a Claude Code session and a Codex session emit supported events
- **THEN** both appear in the tray overview under their respective providers with independently maintained states

#### Scenario: A required observation is unavailable
- **WHEN** the installed provider cannot expose a question-wait event
- **THEN** Bell Tower reports that limitation and continues processing supported activity and attention events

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

### Requirement: Attention independent of background work
Bell Tower SHALL maintain foreground attention separately from active background tasks. A confirmed permission wait, question wait, or terminal failure SHALL remain actionable while background agents work. Completion SHALL remain suppressed while known background tasks of type subagent, workflow, or monitor continue; shell tasks alone SHALL NOT suppress completion.

#### Scenario: A question arrives during background work
- **WHEN** a foreground session requests an answer while a subagent remains active
- **THEN** the session requires attention for the question and retains its background activity information

#### Scenario: A foreground stop leaves background work
- **WHEN** the foreground stops without an attention request and a known subagent remains active
- **THEN** Bell Tower does not create a completion alert until that work ends and the session is otherwise eligible for completion

### Requirement: Correlated attention transitions
Bell Tower SHALL clear the applicable wait on a new user prompt or evidence that its blocked operation resumed or resolved. Unrelated parallel tool completions and delayed events from an older turn or attachment SHALL NOT clear a current wait or recreate a resolved wait. Recoverable tool errors SHALL NOT automatically become terminal session failures. Interruption SHALL NOT make a session eligible for completion when background work later ends.

#### Scenario: Approval resolves
- **WHEN** an approved operation resumes or its correlated tool result arrives
- **THEN** its permission wait clears even if that tool subsequently reports a recoverable error

#### Scenario: An unrelated tool completes
- **WHEN** a session awaits permission for one tool while a different parallel tool completes
- **THEN** the outstanding permission wait remains active

#### Scenario: A delayed completion arrives
- **WHEN** a completion event from the previous turn arrives after the next prompt has begun
- **THEN** the current session does not acquire a completion wait from that event

### Requirement: Lifecycle reconciliation and restart
Bell Tower SHALL reconcile persisted conversation observations, runtime evidence and terminal attachments independently at startup and during operation. A lack of recent activity alone SHALL NOT prove that a conversation or attachment ended. A confirmed ended terminal attachment SHALL lose its navigation and presentation destination; its running overview entry and attention SHALL be removed only when conversation-ending evidence also establishes that its work ended or no independent verified conversation evidence remains. A terminal disconnect SHALL NOT mark a shared-backend conversation ended when fresh exact-conversation runtime evidence confirms continuing work. A loaded-thread listing alone SHALL NOT prove that a terminal is open or work is active. Incomplete managed provider attachments SHALL become unavailable after a configurable evidence grace, and only fresh verified evidence SHALL restore their live status. Unowned modes for either provider SHALL receive the same evidence-based capability classification and honest unavailable status. An alive idle directly attached agent SHALL never expire solely because it emits no hooks. After a compatible application update, Bell Tower SHALL restore live sessions from the same data directory, consume events queued while the tray was stopped, and reconnect to verified existing authenticated runtime endpoints without creating replacement agent sessions. Reconciliation SHALL preserve session identity, attachment ownership, palette, attention episodes, wait timestamps, acknowledgment and viewed state, and the existing silent-restoration/grace rules. Incompatible state or runtime contracts SHALL prevent activation rather than corrupting records or marking live sessions ended.

#### Scenario: A waiting session is quiet
- **WHEN** a registered directly attached process remains alive without new events while waiting for input
- **THEN** Bell Tower retains its wait instead of expiring it by inactivity

#### Scenario: A session crashes without an end hook
- **WHEN** Bell Tower confirms that the registered directly attached agent no longer exists and no independent continuing runtime is verified
- **THEN** the session leaves the running overview and any stale attention chip is removed

#### Scenario: Bell Tower restarts
- **WHEN** persisted state refers to live conversations, ended conversations and disconnected terminal attachments
- **THEN** Bell Tower restores independently verified live conversations, excludes confirmed ended work and does not restore stale terminal destinations

#### Scenario: Restart with stale unknown attachment
- **WHEN** a persisted incomplete managed provider attachment is already beyond its grace
- **THEN** restart retains unavailable terminal health instead of displaying it as verified

#### Scenario: Quiet verified agent
- **WHEN** a verified directly attached agent remains alive longer than the evidence grace without emitting hooks
- **THEN** its session and unresolved wait remain live

#### Scenario: Events arrive during a version change
- **WHEN** hooks publish activity or attention events while the tray is stopped for a compatible update
- **THEN** the restarted tray consumes those events idempotently, reconciles the live attachments, and preserves the resulting attention state without playing catch-up sound for already-due waits

#### Scenario: Existing authenticated Codex runtime survives
- **WHEN** the new tray finds a live managed Codex session and its compatible verified runtime record
- **THEN** it reconnects using the existing endpoint and credential, preserves manual/native naming ownership, and resumes supported permission/name verification without restarting the runtime or agent

#### Scenario: Mixed versions cannot share state safely
- **WHEN** the candidate version cannot safely read and coexist with records written by still-running helpers
- **THEN** activation is deferred with compatibility guidance and the current monitoring installation remains selected

#### Scenario: Terminal closes while backend work continues
- **WHEN** a terminal disconnects and fresh runtime evidence for its exact conversation confirms active work
- **THEN** Bell Tower retains that conversation's activity and supported attention while disabling the closed terminal destination

#### Scenario: Backend retains an idle thread
- **WHEN** a thread remains loaded after all terminal clients disconnect but there is no fresh active-work or unresolved-attention evidence
- **THEN** Bell Tower does not infer an open terminal or a working session from the loaded-thread record alone

#### Scenario: Runtime observation fails
- **WHEN** independent runtime evidence becomes stale and no other live conversation evidence is available
- **THEN** Bell Tower exposes uncertainty through the shared evidence policy without guessing a terminal or declaring the provider permanently unsupported

### Requirement: Stage-independent command correlation
For supported shell and patch command hooks, Bell Tower SHALL correlate command content across approval, operation-start and result observations despite approval-only descriptions or execution options. For arbitrary tools, descriptions that are actual arguments SHALL remain part of correlation. Ambiguous parallel operations SHALL NOT be resolved without matching evidence.

#### Scenario: Approval includes an extra description
- **WHEN** a permission observation adds a human-readable description to the same command seen in operation hooks
- **THEN** the correlated resumption or result clears that permission wait

### Requirement: Durable provider hook ingress
Hook capture for both providers SHALL atomically record a bounded event and verified launch/process evidence before returning a neutral response. It SHALL remain available while the tray is stopped or restarting and SHALL NOT require starting the full desktop application or stable application launcher for each event. Accepted events SHALL survive consumer crashes and be consumed at most once by envelope identity.

#### Scenario: Tray is stopped
- **WHEN** either provider delivers a supported hook while monitoring is stopped
- **THEN** capture persists the event without starting an agent or losing it, and monitoring later consumes it

#### Scenario: Consumer crashes after commit
- **WHEN** a committed envelope remains in the inbox after a crash
- **THEN** replay preserves the already-applied effect and safely removes the envelope

#### Scenario: Malformed input
- **WHEN** input is malformed or oversized
- **THEN** the hook returns neutral output with a bounded sanitized reason and does not alter provider approvals

### Requirement: Causally ordered provider observations
Both providers' observations SHALL retain ingress time, available provider/source ordering and operation identity separately from processing time. Given the same causal/source-order metadata, replay order and duplicate envelope delivery SHALL NOT change the final session, operation or attention state. A resolved operation or ended attachment SHALL NOT be reopened by its delayed start or registration. An approval request SHALL be resolved only by its correlated result, resumption, stop or end; a start of the same operation delivered after the request, including under asynchronous hook execution, SHALL NOT resolve it.

#### Scenario: Result arrives before start
- **WHEN** a tool result is consumed before its causally earlier start
- **THEN** the operation remains completed when the start arrives

#### Scenario: Delayed registration after exit
- **WHEN** an earlier registration arrives after the same attachment's end
- **THEN** the session remains ended

#### Scenario: Post-tool selection without pre receipt
- **WHEN** a supported successful main-session tool result supplies sufficient unambiguous change evidence but no pre receipt exists
- **THEN** the result can establish its metadata association without a synthetic attention event

#### Scenario: Shuffled delivery
- **WHEN** a fixture's prompt, approval, result, stop and end envelopes are replayed in differing orders with their source metadata intact
- **THEN** the same final state, palette and notification receipts are obtained

#### Scenario: Approval request delivered before its tool start
- **WHEN** asynchronous hooks deliver a provider's approval request before the start of the same operation, for either client
- **THEN** the request stays pending under the shared human-wait policy until its correlated resolution, and the late start does not clear it

### Requirement: Bounded installed hook latency
The installed hook path for each provider SHALL be measured through its real provider shell and packaged ingress. On the representative loaded Windows field setup its median ingress completion SHALL be below 300 milliseconds. Tests SHALL independently verify durable completion within a three-second budget; asynchronous timeout suppression alone SHALL NOT count as meeting the latency requirement.

#### Scenario: Installed performance trial
- **WHEN** at least 100 supported hooks are measured through the installed command under representative parallel-session load
- **THEN** the record reports median and tail latency, durable event counts and the complete process path, with median below 300 milliseconds

### Requirement: Provider parity for fast hook delivery in session-tracking
This feature SHALL be available for both Claude Code and Codex by default through shared product policy, configuration meaning and controls, with provider adapters for supported mechanisms. Any exception SHALL identify the exact feature, provider version and mode, verified hard restriction, evidence and honest fallback. Missing implementation or verification SHALL NOT count as a restriction.

#### Scenario: Matched provider capability
- **WHEN** equivalent supported feature inputs occur in either client or mixed simultaneous sessions
- **THEN** the common policy produces equivalent user-facing behavior and independent per-conversation state

#### Scenario: Claimed provider restriction
- **WHEN** an adapter cannot deliver an operation
- **THEN** its version/mode evidence and fallback are recorded, or the feature remains incomplete for release rather than silently excluded

### Requirement: One product with shared provider features
Bell Tower SHALL maintain one feature model and shared identity, lifecycle, attention and configuration policies for Claude Code and Codex. New features SHALL include both integrations by default. Provider-specific code SHALL translate capabilities and observations rather than duplicate product policy or freeze one integration's feature set. Compatibility SHALL preserve user data and safe runtime ownership while extending features.

#### Scenario: A feature originates in one provider report
- **WHEN** a field defect or feature request is first observed in Claude or Codex
- **THEN** its plan and acceptance include both providers, with exclusions permitted only for evidenced hard restrictions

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

### Requirement: Provider parity for attachment health and title refresh in session-tracking
This feature SHALL be available for both Claude Code and Codex by default through shared product policy, configuration meaning and controls, with provider adapters for supported mechanisms. Any exception SHALL identify the exact feature, provider version and mode, verified hard restriction, evidence and honest fallback. Missing implementation or verification SHALL NOT count as a restriction.

#### Scenario: Matched provider capability
- **WHEN** equivalent supported feature inputs occur in either client or mixed simultaneous sessions
- **THEN** the common policy produces equivalent user-facing behavior and independent per-conversation state

#### Scenario: Claimed provider restriction
- **WHEN** an adapter cannot deliver an operation
- **THEN** its version/mode evidence and fallback are recorded, or the feature remains incomplete for release rather than silently excluded

### Requirement: Provisional and confirmed provider approval correlation
Both providers' provisional requests and confirmed human-wait observations SHALL be scoped to the live attachment and turn. Where the provider omits operation IDs, correlation SHALL preserve ambiguity instead of resolving unrelated parallel waits. Confirmations SHALL persist without replaying restored sound, and cleared waits SHALL retain enough receipts to reject stale confirmation.

#### Scenario: Two parallel approvals
- **WHEN** one of two provisional requests resolves before an uncorrelated prompt notification arrives
- **THEN** the resolved request remains resolved and only supported current human-wait evidence can alert

#### Scenario: Restart during confirmed wait
- **WHEN** the tray restarts with an already-due confirmed provider wait
- **THEN** the chip restores silently and no new approval episode is invented

#### Scenario: Approval flow for a pending question tool
- **WHEN** a provider approval-flow observation matches a pending question-tool wait by tool name and input fingerprint or by prompt scope
- **THEN** it is recorded as provisional/confirming evidence for that question wait rather than as a new permission wait

### Requirement: Provider parity for human-wait attention in session-tracking
This feature SHALL be available for both Claude Code and Codex by default through shared product policy, configuration meaning and controls, with provider adapters for supported mechanisms. Any exception SHALL identify the exact feature, provider version and mode, verified hard restriction, evidence and honest fallback. Missing implementation or verification SHALL NOT count as a restriction.

#### Scenario: Matched provider capability
- **WHEN** equivalent supported feature inputs occur in either client or mixed simultaneous sessions
- **THEN** the common policy produces equivalent user-facing behavior and independent per-conversation state

#### Scenario: Claimed provider restriction
- **WHEN** an adapter cannot deliver an operation
- **THEN** its version/mode evidence and fallback are recorded, or the feature remains incomplete for release rather than silently excluded

### Requirement: Bounded monitoring state retention
Monitoring state SHALL stay bounded for both providers by retaining a limited number of ended sessions for a limited age, removing the oldest first. For an ended session that has stayed quiet for the settle interval, Bell Tower SHALL keep only what it needs to display it, to keep it ended, and to order observations delivered after its end; it SHALL NOT keep its replay history. Retention SHALL NOT remove a live session, reopen an ended session from a delayed earlier event, or prevent a resumed session from being tracked. A monitoring state file that cannot be read SHALL be replaced by empty state; Bell Tower SHALL NOT keep or restore backup copies of it. A refresh failure SHALL be logged when its reason changes, with a reason of bounded length, and not once per tick. Doctor SHALL report state size, live and ended session counts, and whether refresh is currently failing and since when.

#### Scenario: Ended session is compacted after it settles
- **WHEN** a Claude Code or Codex session ends and no further event for it arrives during the settle interval
- **THEN** its retained record no longer carries replay history, it remains ended, and its displayed identity is unchanged

#### Scenario: Delayed earlier event after compaction
- **WHEN** an event causally earlier than a compacted session's end arrives, for either provider
- **THEN** the session remains ended and no attention is raised

#### Scenario: Resumed session after compaction
- **WHEN** a compacted ended session is resumed by its provider with a later registration
- **THEN** it becomes live and its later events are tracked and ordered as for any live session

#### Scenario: Many ended sessions
- **WHEN** more ended sessions accumulate than the retained count, from either or both providers
- **THEN** the oldest ended sessions are removed and live sessions are unaffected

#### Scenario: Unreadable state file
- **WHEN** the tray starts and `state.json` is corrupt or was written in a shape this version does not read
- **THEN** the tray starts with empty monitoring state, consumes queued captures for both providers, and sessions reappear by their next hooks with their stored names, colors and change associations

#### Scenario: Repeated refresh failure
- **WHEN** the same refresh failure repeats on every tick
- **THEN** it is logged once until its reason changes or refresh succeeds, and doctor reports it as failing since its first occurrence

### Requirement: Hook-triggered adoption of native sessions
After user-level integration is installed and trusted, Bell Tower SHALL discover Claude Code and Codex conversations from supported hooks when the user starts the original client command without a Bell Tower launch function or dedicated terminal profile. Adoption SHALL reuse the shared identity, attention and replay policy. A missing SessionStart SHALL NOT prevent a later valid lifecycle event from establishing the conversation. Capture SHALL remain neutral, bounded and independent of tray availability: a hook SHALL persist its capture whether or not the tray is running, and SHALL NOT wait for the tray. After persisting a capture, the ingress SHALL start a stopped tray through the recorded stable launcher, unless the user stopped the tray in the current Windows sign-in session or an update or switch is pending.

#### Scenario: Native commands in ordinary terminals
- **WHEN** native Claude Code and Codex sessions emit valid hooks from ordinary local terminals
- **THEN** Bell Tower discovers separate conversations without requiring launcher metadata or a project-specific profile

#### Scenario: No tray is running when a hook arrives
- **WHEN** a native Claude Code or Codex session emits a hook after Windows started and no tray is running
- **THEN** the hook persists its capture, returns its neutral output without waiting, and the tray is started once in the background, then consumes the queued captures and shows the session

#### Scenario: User stopped the tray
- **WHEN** the user chose Exit in the tray and a hook of either provider arrives in the same Windows sign-in session
- **THEN** the hook persists its capture and does not start the tray; after the user starts the tray or signs in again, hooks start it when it is not running

#### Scenario: Several hooks arrive while the tray is stopped
- **WHEN** hooks from several sessions of both providers arrive at the same time with no tray running
- **THEN** at most one start is attempted per bounded interval, exactly one tray runs, and the started tray does not inherit a provider's environment or hold the hook's output open

#### Scenario: First observation arrives after startup
- **WHEN** the provider delivers the first accepted lifecycle event only after initial user input or the startup event was missed
- **THEN** Bell Tower establishes the conversation from available evidence without inventing earlier activity or a terminal destination

#### Scenario: Managed and native launches run together
- **WHEN** native and Bell Tower launched sessions of both providers run simultaneously, including duplicate names and working directories
- **THEN** each retains independent identity, palette, attention, runtime access and terminal evidence without inheriting another launch's metadata

### Requirement: Non-owning access to existing provider runtimes
Bell Tower SHALL distinguish access to an existing provider runtime from ownership of that runtime. Runtime reads and supported native metadata operations SHALL address the exact conversation and obey existing user controls. Observation SHALL NOT resume a conversation, subscribe as its approval handler, or start a model turn merely to inspect status. Bell Tower shutdown, setup removal, detach and update SHALL NOT stop, restart or reconfigure an unowned provider runtime.

#### Scenario: Shared Codex runtime is available
- **WHEN** a native Codex conversation can be verified in its existing local shared backend
- **THEN** Bell Tower can read its runtime state without creating a replacement backend or claiming a terminal binding

#### Scenario: Provider runtime access is unavailable
- **WHEN** either provider lacks a verified connection for a runtime operation
- **THEN** Bell Tower reports that operation as unavailable or unverified while preserving independently supported hook tracking

#### Scenario: Bell Tower exits during shared work
- **WHEN** Bell Tower stops while native provider work remains active
- **THEN** only Bell Tower owned observer connections and helpers are closed and the provider work continues

### Requirement: Hook tray start from the user's shell
When a hook starts a stopped tray, Bell Tower SHALL create it as a child of the verified desktop shell of the same sign-in session, with no inherited handles, so the tray receives the shell's jobs, token and environment and never the provider's. If no shell can be verified or the shell start fails, it SHALL start nothing, keep the capture queued, and let a later hook try again after the retry interval. There SHALL be no second start route. **Exit** SHALL record the logon session of its own token, and hooks SHALL NOT start a tray while that record matches the hook's own logon session; `bell-tower start` or a new sign-in SHALL clear it. At most one start attempt SHALL be made per retry interval, and the tray-instance mutex SHALL keep a second tray from running. Hooks SHALL NOT start a tray while an update or switch is pending. The behavior SHALL be identical for Claude Code and Codex.

#### Scenario: First hook after a restart
- **WHEN** the first Claude Code or Codex hook after sign-in runs with no tray running and no user stop recorded
- **THEN** exactly one tray starts as a child of the desktop shell, it consumes the queued captures, and doctor records that the hook started it

#### Scenario: Elevated hook
- **WHEN** a hook from an elevated terminal starts the tray
- **THEN** the tray runs with the shell's non-elevated token

#### Scenario: Shell start unavailable
- **WHEN** no desktop shell can be verified or the shell start fails
- **THEN** nothing starts, doctor states why, the capture stays queued, and a hook after the retry interval tries again

#### Scenario: Exit suppresses hook start
- **WHEN** the user chooses Exit in the tray and a Claude Code or Codex hook runs later in the same sign-in
- **THEN** no tray starts until the user runs `bell-tower start` or signs in again

#### Scenario: Exit and hook at different elevation
- **WHEN** Exit and a later Claude Code or Codex hook run at different elevation levels in the same sign-in
- **THEN** the user stop does not match, a hook may start the tray again, and this is a documented known limitation

### Requirement: Confirmed waits from provider evidence
A provisional permission wait SHALL become a confirmed human wait only when the session's provider evidence shows that a human must decide: for Codex the approval reviewer setting or an approval record in its transcript, for Claude Code its existing confirmation. A wait SHALL clear when the evidence shows the decision was made, including a declined prompt detected from a bounded read of the end of the transcript. Timing alone SHALL NOT confirm a wait. One shared rule SHALL apply to both providers, with thin provider adapters.

#### Scenario: Real Codex approval
- **WHEN** a direct `codex --no-daemon` session holds an operation for human approval
- **THEN** Bell Tower raises a confirmed waiting alert with sound and the Sessions window shows the session as needing permission

#### Scenario: Automatically reviewed Codex operation
- **WHEN** Codex reviews an operation automatically
- **THEN** no confirmed wait or sound is raised

#### Scenario: Declined Claude prompt
- **WHEN** the user declines a Claude Code permission prompt
- **THEN** the waiting state clears shortly after the decline, without waiting for the next prompt
