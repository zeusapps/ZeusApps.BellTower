using BellTower.IO;

namespace BellTower.Tray.Shell;

// What the Updates page asks of the tray's update machinery. Messages are the plain result to show on the page.
public interface IUpdateActions
{
    string RunningVersion { get; }
    string SelectedVersion { get; }
    // The offered version while a compatible newer release is available.
    string? OfferedVersion();
    Task<string> CheckAsync();
    Task<string> InstallAsync();
}

public sealed class UpdatesViewModel : SettingsPageViewModel
{
    private readonly IUpdateActions actions;
    // Told every explicit result, success or failure, so the window can come forward as the former shared status did.
    private readonly Action<string>? outcome;
    private bool automatic;
    private string running = "";
    private string selected = "";
    private string offer = "";
    private bool busy;

    public UpdatesViewModel(ConfigStore store, Action configurationChanged, IUpdateActions actions, Action<string>? outcome = null) : base(AppPage.Updates, "Updates", store, configurationChanged)
    {
        this.actions = actions;
        this.outcome = outcome;
        CheckCommand = new RelayCommand(async () => await CheckAsync(), () => !Busy);
        InstallCommand = new RelayCommand(async () => await InstallAsync(), () => CanInstall);
        OnShown();
    }

    public RelayCommand CheckCommand { get; }
    public RelayCommand InstallCommand { get; }
    public string RunningVersion { get => running; private set => Set(ref running, value); }
    public string SelectedVersion { get => selected; private set => Set(ref selected, value); }
    public string Offer { get => offer; private set => Set(ref offer, value); }
    public bool CanInstall => !busy && offer.Length > 0;

    public bool Busy
    {
        get => busy;
        private set
        {
            if (Set(ref busy, value))
            { Changed(); }
        }
    }

    public bool AutomaticChecks
    {
        get => automatic;
        set
        {
            if (Set(ref automatic, value) && !Loading)
            { Write(config => config.Updates.Enabled = value); }
        }
    }

    public override void OnShown()
    {
        Loading = true;
        AutomaticChecks = Read().Updates.Enabled;
        Loading = false;
        Refresh();
    }

    public async Task CheckAsync() => await Run(actions.CheckAsync);
    public async Task InstallAsync() => await Run(actions.InstallAsync);

    private async Task Run(Func<Task<string>> action)
    {
        if (Busy)
        { return; }
        Busy = true;
        try
        {
            Status = await action();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or OperationCanceledException or System.ComponentModel.Win32Exception)
        {
            Status = "Update could not complete: " + error.Message;
        }
        finally
        {
            Busy = false;
            Refresh();
            outcome?.Invoke(Status);
        }
    }

    private void Refresh()
    {
        RunningVersion = actions.RunningVersion;
        SelectedVersion = actions.SelectedVersion;
        Offer = actions.OfferedVersion() is { } version ? version : "";
        Changed();
    }

    private void Changed()
    {
        Raise(nameof(CanInstall));
        CheckCommand.RaiseCanExecuteChanged();
        InstallCommand.RaiseCanExecuteChanged();
    }
}
