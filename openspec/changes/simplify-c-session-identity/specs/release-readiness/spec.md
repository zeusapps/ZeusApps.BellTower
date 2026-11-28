## MODIFIED Requirements

### Requirement: Honest silent acceptance evidence
Automated acceptance SHALL use isolated data/settings/transcripts, disposable controlled hosts, silent sinks, fake microphone/idle observations and disposable update fixtures. User-confirmed historical behavior, retained fixture evidence, desktop probes and new live acceptance SHALL be recorded separately; unavailable authenticated or RDP evidence SHALL NOT be represented as passed.

#### Scenario: No external test credentials
- **WHEN** authenticated provider sessions are unavailable
- **THEN** fixture verification proceeds and the remaining live prerequisites are explicitly recorded without reading production secrets or sending alerts

#### Scenario: Candidate publication readiness
- **WHEN** all automated checks pass but a required field acceptance remains unobserved
- **THEN** the release evidence remains incomplete until that acceptance is obtained or the user explicitly revises the release requirement

#### Scenario: Identity changes archived before live acceptance
- **WHEN** the shipped session-title and badge-identity changes are archived with user-approved transfer of their unfinished checks
- **THEN** provider hook captures, the two-session desktop trial and the five-conversation identity/worktree trial remain required and unverified in the release gate until evidence is obtained
- **AND** forks are treated as new conversations for both providers, so no fork-time identity inheritance exists to verify, and the capability matrix states that rule instead of a parity gap
