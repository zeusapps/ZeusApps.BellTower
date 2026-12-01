namespace BellTower.Tray.Shell;

public sealed class AboutViewModel(string version, string dataFolder) : PageViewModel(AppPage.About, "About")
{
    public string Version { get; } = version;
    public string DataFolder { get; } = dataFolder;
    public static string WindowTitle(string version) => "Bell Tower v" + version;
}
