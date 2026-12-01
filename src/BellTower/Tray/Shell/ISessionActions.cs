namespace BellTower.Tray.Shell;

// What the Sessions page asks of the tray. Both clients go through the same calls; the implementation decides per client.
public interface ISessionActions
{
    // Go to session from the window: marks the wait viewed like a chip click.
    void Navigate(string key);
    void Configure(string key, string? checkout, string? color, bool reset);
    void Rename(string key, string? name, string? change);
    void SetNativeSync(string key, bool enabled);
    void UseBellTowerName(string key);
}
