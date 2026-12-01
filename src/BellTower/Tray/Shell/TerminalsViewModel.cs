using BellTower.IO;

namespace BellTower.Tray.Shell;

public sealed class TerminalsViewModel : SettingsPageViewModel
{
    public const string Explanation = "On by default. Applies to running sessions without a restart and lets a click select the Windows Terminal tab. Applies to plain claude and codex --no-daemon (not plain default codex): the session title and palette color. Turning it off restores the previous title and resets colors to the terminal default.";
    private bool nativePresentation;

    public TerminalsViewModel(ConfigStore store, Action configurationChanged) : base(AppPage.Terminals, "Terminals", store, configurationChanged) => OnShown();

    public bool NativePresentation
    {
        get => nativePresentation;
        set
        {
            if (Set(ref nativePresentation, value) && !Loading)
            { Write(config => config.NativePresentation = value); }
        }
    }

    public override void OnShown()
    {
        Loading = true;
        NativePresentation = Read().NativePresentation;
        Loading = false;
    }
}
