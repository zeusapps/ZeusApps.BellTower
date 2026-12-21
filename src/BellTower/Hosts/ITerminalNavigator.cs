using BellTower.Core;

namespace BellTower.Hosts;

public interface ITerminalNavigator
{
    string HostKind { get; }
    string Precision(Attachment attachment);
    Task<FocusResult> FocusAsync(Attachment attachment);

    /// <summary>The verified owning top-level window of the attachment, or null when it cannot be verified. Read only: nothing is activated.</summary>
    long? OwningWindow(Attachment attachment);
}
