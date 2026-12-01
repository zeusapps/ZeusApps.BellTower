using BellTower.Core;
using BellTower.IO;

namespace BellTower.Tray.Shell;

// A page over the existing configuration store. It reads the stored values whenever it is shown and writes through ConfigStore.Update,
// the same calls the former tray menu items made, then raises ConfigurationChanged so the tray re-reads its configuration.
public abstract class SettingsPageViewModel(AppPage page, string title, ConfigStore store, Action configurationChanged) : PageViewModel(page, title)
{
    protected bool Loading { get; set; }
    protected AppConfig Read() => store.Read();

    // Returns false and shows the error on the page when the value could not be stored.
    protected bool Write(Action<AppConfig> update)
    {
        try
        {
            store.Update(update);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException)
        {
            Status = "The setting could not be saved: " + error.Message;
            return false;
        }
        configurationChanged();
        return true;
    }
}
