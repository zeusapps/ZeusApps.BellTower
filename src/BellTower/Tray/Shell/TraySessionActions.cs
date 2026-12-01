using BellTower.Core;
using BellTower.IO;
using BellTower.Sessions;

namespace BellTower.Tray.Shell;

// The window's session actions over the same catalog calls the overview made. The native-name switch runs off the UI thread as before.
public sealed class TraySessionActions(DataPaths paths, Func<string, SessionState?> find, Action<string> navigate) : ISessionActions
{
    public void Navigate(string key) => navigate(key);
    public void Configure(string key, string? checkout, string? color, bool reset) => new SessionCatalog(paths).Configure(key, checkout, color, reset);
    public void Rename(string key, string? name, string? change) => new SessionCatalog(paths).Rename(key, name, change);
    public void UseBellTowerName(string key) => new SessionCatalog(paths).UseBellTowerName(key);

    public void SetNativeSync(string key, bool enabled)
    {
        if (find(key) is not { } session)
        { return; }
        _ = Task.Run(() =>
        {
            try
            {
                NativeNameControl.SetEnabled(paths, session, enabled);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or NotSupportedException)
            {
                new LocalLog(paths).Write("native-name-control-failed");
            }
        });
    }
}
