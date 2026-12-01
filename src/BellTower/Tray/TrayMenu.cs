namespace BellTower.Tray;

// The tray's short context menu: Open Bell Tower (default), an update item while an offer exists, Mute, Test sound and Exit.
// Everything else lives on the application window's pages.
internal sealed class TrayMenu
{
    private readonly ToolStripMenuItem update = new() { Available = false };
    private readonly ToolStripMenuItem mute = new("Mute") { CheckOnClick = true };
    private readonly Func<string?> offer;
    private readonly Func<bool> muted;

    public TrayMenu(Action open, Action openUpdates, Func<string?> offer, Func<bool> muted, Action<bool> setMuted, Action testSound, ToolStripMenuItem exit)
    {
        this.offer = offer;
        this.muted = muted;
        var openItem = new ToolStripMenuItem("Open Bell Tower") { Font = new Font(SystemFonts.MenuFont!, FontStyle.Bold) };
        openItem.Click += (_, _) => open();
        update.Click += (_, _) => openUpdates();
        mute.Click += (_, _) => setMuted(mute.Checked);
        Menu.Items.AddRange([openItem, update, new ToolStripSeparator(), mute, new ToolStripMenuItem("Test sound", null, (_, _) => testSound()), new ToolStripSeparator(), exit]);
        Menu.Opening += (_, _) => Refresh();
    }

    public ContextMenuStrip Menu { get; } = new();

    // Reads the current update offer and mute state; the menu calls it each time it opens.
    public void Refresh()
    {
        var version = offer();
        update.Available = version is not null;
        update.Text = version is null ? "" : "Update " + version + " available";
        mute.Checked = muted();
    }
}
