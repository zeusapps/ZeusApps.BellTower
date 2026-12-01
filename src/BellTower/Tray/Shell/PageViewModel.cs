namespace BellTower.Tray.Shell;

// One navigation entry. Status is the page-local result or error message; a message for one page never touches another page.
public abstract class PageViewModel(AppPage page, string title) : ObservableObject
{
    private string status = "";
    public AppPage Page { get; } = page;
    public string Title { get; } = title;
    public string Status
    {
        get => status;
        set => Set(ref status, value);
    }

    // Called whenever the page is shown, so values changed elsewhere (the CLI, the tray's Mute item) are current.
    public virtual void OnShown()
    {
    }
}
