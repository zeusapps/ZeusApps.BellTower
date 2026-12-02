using BellTower.Core;

namespace BellTower.Tray;

// One live session as the application window needs it: tracked state, identity, Git context and how navigation reaches it.
public sealed record SessionCard(string Key, SessionState State, SessionIdentity Identity, GitContext Git, string Navigation, ChangeProgress? Progress = null);
