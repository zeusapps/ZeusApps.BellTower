namespace BellTower.Tray.Shell;

public sealed class ShellViewModel : ObservableObject
{
    private PageViewModel current;

    public ShellViewModel(SessionsViewModel sessions, SoundViewModel sound, RemindersViewModel reminders, TerminalsViewModel terminals,
        UpdatesViewModel updates, AboutViewModel about)
    {
        Sessions = sessions;
        Pages = [sessions, sound, reminders, terminals, updates, about];
        current = sessions;
    }

    public SessionsViewModel Sessions { get; }
    public IReadOnlyList<PageViewModel> Pages { get; }
    public event Action? RaiseRequested;

    public PageViewModel Current
    {
        get => current;
        set
        {
            if (value is not null && Set(ref current, value))
            { value.OnShown(); }
        }
    }

    public PageViewModel PageOf(AppPage page) => Pages.Single(entry => entry.Page == page);

    public void Select(AppPage page)
    {
        var target = PageOf(page);
        if (ReferenceEquals(target, current))
        { target.OnShown(); }
        else
        { Current = target; }
    }

    // Sets the page's own status. With raise, the page is also selected and the window comes forward.
    public void Show(AppPage page, string message, bool raise = false)
    {
        PageOf(page).Status = message;
        if (raise)
        {
            Select(page);
            RaiseRequested?.Invoke();
        }
    }

    // Opens the window on a page (Sessions by default): tray item, double-click, update item.
    public void Open(AppPage page = AppPage.Sessions)
    {
        Select(page);
        RaiseRequested?.Invoke();
    }
}
