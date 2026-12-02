using BellTower.Core;
using BellTower.IO;

namespace BellTower.Tray.Shell;

public sealed class StripPageViewModel : SettingsPageViewModel
{
    public const string Interaction = "Left-click a chip to go to its session. Right-click a chip to dismiss that wait. Hover a chip, the +N element or the collapsed bell to see details and actions. Click the bell to collapse the strip to the bell or expand it again; drag the bell or the strip background to move it.";
    public const string TimerMeaning = "The timer is how long the session has waited for the shown reason, including the 20-second completion grace. After a successful Go to session the timer is replaced by a viewed mark and the chip stays. An unverified chip has a dashed outline and is silent: it plays no sound or reminder.";
    private StripOrientation orientation;

    public StripPageViewModel(ConfigStore store, Action configurationChanged) : base(AppPage.Strip, "Strip", store, configurationChanged) => OnShown();

    public StripOrientation Orientation
    {
        get => orientation;
        set
        {
            if (Set(ref orientation, value))
            {
                Raise(nameof(IsHorizontal));
                Raise(nameof(IsVertical));
                if (!Loading)
                { Write(config => config.StripOrientation = value); }
            }
        }
    }

    public bool IsHorizontal
    {
        get => orientation == StripOrientation.Horizontal;
        set
        {
            if (value)
            { Orientation = StripOrientation.Horizontal; }
        }
    }

    public bool IsVertical
    {
        get => orientation == StripOrientation.Vertical;
        set
        {
            if (value)
            { Orientation = StripOrientation.Vertical; }
        }
    }

    public override void OnShown()
    {
        Loading = true;
        Orientation = Read().StripOrientation;
        Loading = false;
    }
}
