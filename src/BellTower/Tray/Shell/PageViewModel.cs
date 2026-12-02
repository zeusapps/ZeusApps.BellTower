namespace BellTower.Tray.Shell;

// One navigation entry. Status is the page-local result or error message; a message for one page never touches another page.
public abstract class PageViewModel(AppPage page, string title) : ObservableObject
{
    private string status = "";
    public AppPage Page { get; } = page;
    public string Title { get; } = title;

    // Segoe Fluent Icons glyph of the page's navigation entry.
    public string Glyph { get; } = GlyphOf(page);

    public string Status
    {
        get => status;
        set => Set(ref status, value);
    }

    private static string GlyphOf(AppPage page) => page switch
    {
        AppPage.Sessions => "",
        AppPage.Sound => "",
        AppPage.Reminders => "",
        AppPage.Strip => "",
        AppPage.Terminals => "",
        AppPage.Updates => "",
        _ => ""
    };

    // Called whenever the page is shown, so values changed elsewhere (the CLI, the tray's Mute item) are current.
    public virtual void OnShown()
    {
    }
}
