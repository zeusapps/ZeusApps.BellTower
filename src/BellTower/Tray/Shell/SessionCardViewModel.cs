using BellTower.Core;

namespace BellTower.Tray.Shell;

public sealed class SessionCardViewModel : ObservableObject
{
    private string name = "";
    private string client = "";
    private string accent = "";
    private string foreground = "";
    private string headline = "";
    private string git = "";
    private string folder = "";
    private string navigation = "";
    private bool unverified;
    private ProgressDisplay progress = ProgressDisplay.None;
    private SessionGroup group;

    public SessionCardViewModel(SessionCard source, DateTimeOffset now, Action<string> go, Action<string> details)
    {
        Key = source.Key;
        GoCommand = new RelayCommand(() => go(Key));
        DetailsCommand = new RelayCommand(() => details(Key));
        Update(source, now);
    }

    public string Key { get; }
    public SessionCard Source { get; private set; } = null!;
    public DateTimeOffset? WaitingSince { get; private set; }
    public RelayCommand GoCommand { get; }
    public RelayCommand DetailsCommand { get; }

    public SessionGroup Group
    {
        get => group;
        private set => Set(ref group, value);
    }

    public string Name
    {
        get => name;
        private set => Set(ref name, value);
    }

    public string Client
    {
        get => client;
        private set => Set(ref client, value);
    }

    public string Accent
    {
        get => accent;
        private set => Set(ref accent, value);
    }

    public string Foreground
    {
        get => foreground;
        private set => Set(ref foreground, value);
    }

    public string Headline
    {
        get => headline;
        private set => Set(ref headline, value);
    }

    public bool Unverified
    {
        get => unverified;
        private set => Set(ref unverified, value);
    }

    public string Git
    {
        get => git;
        private set
        {
            if (Set(ref git, value))
            { Raise(nameof(HasGit)); }
        }
    }

    public ProgressDisplay Progress
    {
        get => progress;
        private set => Set(ref progress, value);
    }

    public bool HasGit => git.Length > 0;

    public string Folder
    {
        get => folder;
        private set => Set(ref folder, value);
    }

    public string Navigation
    {
        get => navigation;
        private set => Set(ref navigation, value);
    }

    public void Update(SessionCard source, DateTimeOffset now)
    {
        Source = source;
        var identity = source.Identity;
        Name = identity.Name;
        Client = SessionPresentation.ProviderLabel(source.State.Provider);
        Accent = identity.Palette.Accent;
        Foreground = identity.Palette.Foreground;
        Group = SessionPresentation.GroupOf(source.State, now);
        WaitingSince = SessionPresentation.WaitingSince(source.State, now);
        Headline = SessionPresentation.Headline(source.State, now);
        Unverified = !source.State.RequiresAttention(now) && source.State.PossiblyWaiting(now);
        Git = SessionPresentation.GitLine(source.Git);
        Folder = identity.Checkout(source.State.Directory);
        Navigation = SessionPresentation.CardNavigation(source.Navigation);
        Progress = ProgressDisplay.From(source.Progress);
    }
}
