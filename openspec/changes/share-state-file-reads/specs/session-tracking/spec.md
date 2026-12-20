# Spec Delta

## ADDED Requirements

### Requirement: Local state survives concurrent readers
Bell Tower SHALL be able to replace any of its local state files while another Bell Tower process, such as a Claude Code or Codex status line or a hook, has that file open for reading. A reader SHALL see either the complete earlier content or the complete new content, never a partial file. When writing a regenerated file fails because something outside Bell Tower holds it, the tray SHALL log the failure, keep running and try again on a later refresh. That failure SHALL NOT show an error dialog or end the tray.

#### Scenario: Snapshot replaced while a status line reads it
- **WHEN** the tray rewrites a Claude Code or Codex session's presentation snapshot while that provider's status line has the snapshot open for reading
- **THEN** the rewrite succeeds and the status line reads a complete snapshot, either the earlier one or the new one

#### Scenario: Snapshot held by another program
- **WHEN** a program outside Bell Tower holds a session's presentation snapshot so that the tray cannot replace it
- **THEN** the tray logs `overview-refresh-failed`, shows no error dialog, keeps tracking Claude Code and Codex sessions, and writes the snapshot on a later refresh after the file is released
