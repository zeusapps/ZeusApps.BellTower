using BellTower.Core;
using BellTower.IO;

namespace BellTower.Tray.Shell;

// Reminder on/off applies at once (as the tray menu item did); the timing and count values, with the in-place values, are validated and stored together by Save.
public sealed class RemindersViewModel : SettingsPageViewModel
{
    public const int MinutesMaximum = 1440;
    public const int CountMaximum = 10;
    public const int RecentInputMaximum = 60;
    private bool enabled;
    private string initial = "";
    private string idle = "";
    private string repeat = "";
    private string maximum = "";
    private string escalation = "";
    private string recentInput = "";
    private string heldBackDelay = "";
    private string error = "";

    public RemindersViewModel(ConfigStore store, Action configurationChanged) : base(AppPage.Reminders, "Reminders", store, configurationChanged)
    {
        SaveCommand = new RelayCommand(Save);
        OnShown();
    }

    public RelayCommand SaveCommand { get; }

    public bool Enabled
    {
        get => enabled;
        set
        {
            if (Set(ref enabled, value) && !Loading)
            { Write(config => config.Reminders.Enabled = value); }
        }
    }

    public string InitialDelay { get => initial; set => Set(ref initial, value); }
    public string IdleThreshold { get => idle; set => Set(ref idle, value); }
    public string RepeatInterval { get => repeat; set => Set(ref repeat, value); }
    public string MaxPerEpisode { get => maximum; set => Set(ref maximum, value); }
    public string EscalationAfter { get => escalation; set => Set(ref escalation, value); }
    public string RecentInputMinutes { get => recentInput; set => Set(ref recentInput, value); }
    public string HeldBackDelayMinutes { get => heldBackDelay; set => Set(ref heldBackDelay, value); }
    public string Error { get => error; private set => Set(ref error, value); }

    public override void OnShown()
    {
        var settings = Read().Reminders;
        Loading = true;
        Enabled = settings.Enabled;
        Loading = false;
        InitialDelay = settings.InitialDelayMinutes.ToString();
        IdleThreshold = settings.IdleThresholdMinutes.ToString();
        RepeatInterval = settings.RepeatIntervalMinutes.ToString();
        MaxPerEpisode = settings.MaxPerEpisode.ToString();
        EscalationAfter = settings.EscalationAfterReminder.ToString();
        var inPlace = Read().InPlace;
        RecentInputMinutes = inPlace.RecentInputMinutes.ToString();
        HeldBackDelayMinutes = inPlace.HeldBackDelayMinutes.ToString();
        Error = "";
    }

    public void Save()
    {
        Error = "";
        if (Parse(initial, "First reminder after", MinutesMaximum, "minutes") is not { } first ||
            Parse(idle, "Keyboard and mouse inactivity", MinutesMaximum, "minutes") is not { } inactivity ||
            Parse(repeat, "Repeat interval", MinutesMaximum, "minutes") is not { } interval ||
            Parse(maximum, "Maximum reminders per episode", CountMaximum, "reminders") is not { } max ||
            Parse(escalation, "Escalation after reminder number", CountMaximum, "reminders") is not { } escalate ||
            Parse(recentInput, "Recent input window", RecentInputMaximum, "minutes") is not { } recent ||
            Parse(heldBackDelay, "Held-back delay", MinutesMaximum, "minutes") is not { } held)
        { return; }
        if (escalate > max)
        {
            Error = "The escalation reminder number cannot exceed the per-episode reminder limit.";
            return;
        }
        var edited = new ReminderSettings
        {
            Enabled = enabled,
            InitialDelayMinutes = first,
            IdleThresholdMinutes = inactivity,
            RepeatIntervalMinutes = interval,
            MaxPerEpisode = max,
            EscalationAfterReminder = escalate
        };
        if (Write(config =>
        {
            ApplySettings(config, edited);
            config.InPlace ??= new();
            config.InPlace.RecentInputMinutes = recent;
            config.InPlace.HeldBackDelayMinutes = held;
        }))
        { Status = "Reminder settings saved."; }
    }

    // Copies the edited values onto the latest stored settings, so fields this build does not know are kept.
    public static void ApplySettings(AppConfig value, ReminderSettings edited)
    {
        value.Reminders ??= new();
        value.Reminders.Enabled = edited.Enabled;
        value.Reminders.InitialDelayMinutes = edited.InitialDelayMinutes;
        value.Reminders.IdleThresholdMinutes = edited.IdleThresholdMinutes;
        value.Reminders.RepeatIntervalMinutes = edited.RepeatIntervalMinutes;
        value.Reminders.MaxPerEpisode = edited.MaxPerEpisode;
        value.Reminders.EscalationAfterReminder = edited.EscalationAfterReminder;
    }

    private int? Parse(string text, string label, int maximumValue, string unit)
    {
        if (int.TryParse(text.Trim(), out var value) && value >= 1 && value <= maximumValue)
        { return value; }
        Error = $"{label} must be a whole number of {unit} from 1 to {maximumValue}.";
        return null;
    }
}
