# Spec Delta

## ADDED Requirements

### Requirement: Branch validation before merge
The orchestrator, in Claude Code or Codex, SHALL merge a change into the default branch only after the Validate workflow has passed on the change's pushed branch at the commit being merged. Pushing the branch SHALL still need the user's authorization. A failing run SHALL be triaged as a finding of the change. A failure unrelated to the change SHALL be reported to the user as a decision. A failure SHALL NOT be retried until green or merged around.

#### Scenario: Change ready to merge
- **WHEN** a change's completion criteria hold and its commit is on the change branch
- **THEN** the orchestrator asks to push the branch, waits for Validate on that commit, and merges into the default branch only after it passes, recording the run in the ledger

#### Scenario: Validate fails on the branch
- **WHEN** Validate fails on the change branch
- **THEN** the change is not merged, and the failure is triaged and fixed within the change or reported to the user as a decision

#### Scenario: Both clients follow the same rule
- **WHEN** the orchestrator is Claude Code or Codex
- **THEN** it reads the rule from the shared delegation workflow file, and neither client has a separate merge policy
