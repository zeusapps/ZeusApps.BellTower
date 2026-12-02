using System.Text.Json;
using BellTower.Core;

namespace BellTower.Tray.Shell;

public sealed class SwatchViewModel(string accent, string foreground) : ObservableObject
{
    private bool selected;
    public string Accent { get; } = accent;
    public string Foreground { get; } = foreground;
    public bool IsSelected
    {
        get => selected;
        set => Set(ref selected, value);
    }
}

// The detail view of one session. The live part is replaced on every refresh; the draft part is changed only by the user, Save, Revert or
// Reset pins, so a refresh never overwrites what is being typed.
public sealed class SessionDetailViewModel : ObservableObject
{
    private const string Random = "random";
    private readonly ISessionActions actions;
    private readonly Action<string> report;
    private string savedName = "";
    private string savedChange = "";
    private string savedCheckout = "";
    private string savedColor = "";
    private string draftName = "";
    private string draftChange = "";
    private string draftCheckout = "";
    private string draftColor = "";
    private bool ended;
    private bool resetPending;
    private string title = "";
    private string client = "";
    private string accent = "";
    private string foreground = "";
    private string headline = "";
    private string health = "";
    private string navigation = "";
    private string git = "";
    private string checkout = "";
    private string checkoutSource = "";
    private ProgressDisplay progress = ProgressDisplay.None;
    private bool nativeSupported;
    private string nativeStatus = "";
    private bool canUseBellTowerName;
    private string checkoutError = "";
    private string colorError = "";
    private string generalError = "";

    public SessionDetailViewModel(SessionCard source, DateTimeOffset now, ISessionActions actions, Action<string> report)
    {
        Key = source.Key;
        this.actions = actions;
        this.report = report;
        Swatches = Palette.Series.Select(entry => new SwatchViewModel(entry.Accent, entry.Foreground)).ToArray();
        SaveCommand = new RelayCommand(Save, () => CanSave);
        RevertCommand = new RelayCommand(Revert, () => IsDirty);
        GoCommand = new RelayCommand(GoToSession, () => !Ended);
        SelectColorCommand = new RelayCommand<SwatchViewModel>(swatch => DraftColor = swatch.Accent);
        RandomColorCommand = new RelayCommand(() => DraftColor = Random);
        ResetPinsCommand = new RelayCommand(ResetPins, () => !Ended);
        UseDetectedCheckoutCommand = new RelayCommand(() => DraftCheckout = "");
        UseNativeNameCommand = new RelayCommand(() => SetNative(true), () => !Ended);
        PauseNativeNamesCommand = new RelayCommand(() => SetNative(false), () => !Ended);
        UseBellTowerNameCommand = new RelayCommand(UseBellTowerName, () => !Ended);
        Update(source, now);
        Revert();
    }

    public string Key { get; }
    public IReadOnlyList<SwatchViewModel> Swatches { get; }
    public RelayCommand SaveCommand { get; }
    public RelayCommand RevertCommand { get; }
    public RelayCommand GoCommand { get; }
    public RelayCommand<SwatchViewModel> SelectColorCommand { get; }
    public RelayCommand RandomColorCommand { get; }
    public RelayCommand ResetPinsCommand { get; }
    public RelayCommand UseDetectedCheckoutCommand { get; }
    public RelayCommand UseNativeNameCommand { get; }
    public RelayCommand PauseNativeNamesCommand { get; }
    public RelayCommand UseBellTowerNameCommand { get; }

    // Live part.
    public bool Ended
    {
        get => ended;
        private set
        {
            if (Set(ref ended, value))
            {
                Raise(nameof(CanSave));
                Raise(nameof(NotEnded));
                RaiseCommands();
            }
        }
    }

    public bool NotEnded => !Ended;
    public string Title { get => title; private set => Set(ref title, value); }
    public string Client { get => client; private set => Set(ref client, value); }
    public string Accent { get => accent; private set => Set(ref accent, value); }
    public string Foreground { get => foreground; private set => Set(ref foreground, value); }
    public string Headline { get => headline; private set => Set(ref headline, value); }
    public string Health { get => health; private set => Set(ref health, value); }
    public string Navigation { get => navigation; private set => Set(ref navigation, value); }
    public string Git { get => git; private set => Set(ref git, value); }
    public string Checkout { get => checkout; private set => Set(ref checkout, value); }
    public ProgressDisplay Progress { get => progress; private set => Set(ref progress, value); }
    public string CheckoutSource { get => checkoutSource; private set => Set(ref checkoutSource, value); }

    // Native title. Supported comes from the shared capability, not from a client check.
    public bool NativeSupported
    {
        get => nativeSupported;
        private set
        {
            if (Set(ref nativeSupported, value))
            { Raise(nameof(NativeUnsupported)); }
        }
    }

    public bool NativeUnsupported => !NativeSupported;
    public string NativeCaption { get; private set; } = "";
    public string NativeStatus { get => nativeStatus; private set => Set(ref nativeStatus, value); }
    public bool CanUseBellTowerName
    {
        get => canUseBellTowerName;
        private set => Set(ref canUseBellTowerName, value);
    }

    // Draft part.
    public string DraftName
    {
        get => draftName;
        set => Edited(ref draftName, value);
    }

    public string DraftChange
    {
        get => draftChange;
        set => Edited(ref draftChange, value);
    }

    public string DraftCheckout
    {
        get => draftCheckout;
        set
        {
            if (Edited(ref draftCheckout, value))
            { CheckoutError = ""; }
        }
    }

    public string DraftColor
    {
        get => draftColor;
        set
        {
            if (Edited(ref draftColor, value))
            {
                ColorError = "";
                foreach (var swatch in Swatches)
                { swatch.IsSelected = string.Equals(swatch.Accent, draftColor, StringComparison.OrdinalIgnoreCase); }
                Raise(nameof(RandomSelected));
            }
        }
    }

    public bool RandomSelected => draftColor == Random && !resetPending;
    // A draft choice like the others: the pins are cleared by Save and cleared again from the draft by Revert.
    public bool ResetPending => resetPending;
    public string CheckoutError { get => checkoutError; private set => Set(ref checkoutError, value); }
    public string ColorError { get => colorError; private set => Set(ref colorError, value); }
    public string GeneralError { get => generalError; private set => Set(ref generalError, value); }

    public bool IsDirty => resetPending || draftName != savedName || draftChange != savedChange || draftCheckout != savedCheckout || draftColor != savedColor;
    public bool CanSave => IsDirty && !Ended;

    // Replaces the live part. A draft field that was not edited follows the saved value; an edited one is left alone. A null card means
    // the session ended: the view says so and keeps the draft.
    public void Update(SessionCard? source, DateTimeOffset now)
    {
        if (source is null)
        {
            Ended = true;
            Headline = "This session ended.";
            return;
        }
        Ended = false;
        var identity = source.Identity;
        var state = source.State;
        Title = identity.Name;
        Client = SessionPresentation.ProviderLabel(state.Provider);
        Accent = identity.Palette.Accent;
        Foreground = identity.Palette.Foreground;
        Headline = SessionPresentation.Headline(state, now);
        Health = SessionPresentation.HealthText(state.AttachmentHealth);
        Navigation = SessionPresentation.CardNavigation(source.Navigation);
        Git = SessionPresentation.GitLine(source.Git);
        Checkout = identity.Checkout(state.Directory);
        Progress = ProgressDisplay.From(source.Progress);
        CheckoutSource = SessionPresentation.CheckoutSourceText(identity);
        var support = NativeNameCapability.For(state.Provider);
        NativeSupported = support.Supported;
        NativeStatus = NativeNameCapability.Status(state.Provider, identity);
        NativeCaption = support.Caption ?? "";
        Raise(nameof(NativeCaption));
        CanUseBellTowerName = support.Supported || identity.NativeTitle is not null;
        Follow(ref savedName, identity.ManualName ?? "", ref draftName, nameof(DraftName));
        Follow(ref savedChange, identity.PinnedChange ?? "", ref draftChange, nameof(DraftChange));
        Follow(ref savedCheckout, identity.CheckoutPin ?? "", ref draftCheckout, nameof(DraftCheckout));
        var followed = draftColor == savedColor;
        Follow(ref savedColor, identity.Palette.Accent, ref draftColor, nameof(DraftColor));
        if (followed)
        { MarkSwatches(); }
        Raise(nameof(IsDirty));
        Raise(nameof(CanSave));
        RaiseCommands();
    }

    public void Revert()
    {
        resetPending = false;
        Raise(nameof(ResetPending));
        draftName = savedName;
        draftChange = savedChange;
        draftCheckout = savedCheckout;
        draftColor = savedColor;
        Raise(nameof(DraftName));
        Raise(nameof(DraftChange));
        Raise(nameof(DraftCheckout));
        Raise(nameof(DraftColor));
        MarkSwatches();
        CheckoutError = ColorError = GeneralError = "";
        Raise(nameof(IsDirty));
        Raise(nameof(CanSave));
        RaiseCommands();
    }

    // Configure validates the checkout and color before it writes, so it goes first; Rename follows. This is two writes, not one
    // transaction: when Rename fails after Configure succeeded, the color and checkout stay saved and the message says so.
    public void Save()
    {
        if (!CanSave)
        { return; }
        CheckoutError = ColorError = GeneralError = "";
        if (resetPending)
        {
            if (!Attempt(() => actions.Configure(Key, null, null, true)))
            { return; }
            // The stored identity has no pins now; what is left in the draft is compared with that cleared state.
            savedName = savedChange = savedCheckout = "";
            savedColor = Random;
            resetPending = false;
            Raise(nameof(ResetPending));
        }
        var checkoutChanged = draftCheckout != savedCheckout;
        var colorChanged = draftColor != savedColor;
        try
        {
            if (checkoutChanged || colorChanged)
            {
                actions.Configure(Key, checkoutChanged ? draftCheckout : null, colorChanged ? draftColor : null, false);
                savedCheckout = draftCheckout;
                savedColor = draftColor;
            }
        }
        catch (Exception error) when (error is ArgumentException or IOException or UnauthorizedAccessException)
        {
            if (error is ArgumentException && error.Message.StartsWith("Checkout", StringComparison.Ordinal))
            { CheckoutError = error.Message; }
            else if (colorChanged && error is ArgumentException)
            { ColorError = error.Message; }
            else
            { GeneralError = error.Message; }
            Changed();
            return;
        }
        try
        {
            var nameChanged = draftName != savedName;
            var changeChanged = draftChange != savedChange;
            if (nameChanged || changeChanged)
            {
                actions.Rename(Key, nameChanged ? draftName : null, changeChanged ? draftChange : null);
                savedName = draftName;
                savedChange = draftChange;
            }
        }
        catch (Exception error) when (error is ArgumentException or IOException or UnauthorizedAccessException or JsonException)
        {
            GeneralError = "The name and change could not be saved" + (checkoutChanged || colorChanged ? "; the color and checkout were saved" : "") + ": " + error.Message;
            Changed();
            return;
        }
        report("Saved");
        Changed();
    }

    public void GoToSession()
    {
        if (!Ended)
        { actions.Navigate(Key); }
    }

    // A draft choice: the draft shows the cleared values and a new color is picked on Save, which clears the pins first.
    private void ResetPins()
    {
        resetPending = true;
        draftName = draftChange = draftCheckout = "";
        draftColor = Random;
        Raise(nameof(ResetPending));
        Raise(nameof(DraftName));
        Raise(nameof(DraftChange));
        Raise(nameof(DraftCheckout));
        Raise(nameof(DraftColor));
        MarkSwatches();
        CheckoutError = ColorError = "";
        Changed();
    }

    private void SetNative(bool enabled)
    {
        if (Attempt(() => actions.SetNativeSync(Key, enabled)))
        { report(Client + (enabled ? " native name update requested" : " native name updates paused")); }
    }

    private void UseBellTowerName()
    {
        if (Attempt(() => actions.UseBellTowerName(Key)))
        { report("Native title released; Bell Tower name in use"); }
    }

    private bool Attempt(Action action)
    {
        GeneralError = "";
        try
        {
            action();
            return true;
        }
        catch (Exception error) when (error is ArgumentException or IOException or UnauthorizedAccessException or NotSupportedException or JsonException)
        {
            GeneralError = error.Message;
            return false;
        }
    }

    private bool Edited(ref string field, string value, [System.Runtime.CompilerServices.CallerMemberName] string? name = null)
    {
        if (!Set(ref field, value, name))
        { return false; }
        Changed();
        return true;
    }

    private void Changed()
    {
        Raise(nameof(IsDirty));
        Raise(nameof(CanSave));
        RaiseCommands();
    }

    private void Follow(ref string saved, string live, ref string draft, string property)
    {
        if (draft == saved && draft != live)
        {
            draft = live;
            Raise(property);
        }
        saved = live;
    }

    private void MarkSwatches()
    {
        foreach (var swatch in Swatches)
        { swatch.IsSelected = string.Equals(swatch.Accent, draftColor, StringComparison.OrdinalIgnoreCase); }
        Raise(nameof(RandomSelected));
    }

    private void RaiseCommands()
    {
        SaveCommand.RaiseCanExecuteChanged();
        RevertCommand.RaiseCanExecuteChanged();
        GoCommand.RaiseCanExecuteChanged();
        ResetPinsCommand.RaiseCanExecuteChanged();
        UseNativeNameCommand.RaiseCanExecuteChanged();
        PauseNativeNamesCommand.RaiseCanExecuteChanged();
        UseBellTowerNameCommand.RaiseCanExecuteChanged();
    }
}
