using BellTower.Core;
using BellTower.IO;

namespace BellTower.Tray.Shell;

public sealed record VolumeOption(string Label, int? Value);

public sealed class SoundViewModel : SettingsPageViewModel
{
    public static readonly IReadOnlyList<VolumeOption> VolumeOptions =
        [new("Off", null), .. NotificationVolume.Presets.Select(value => new VolumeOption(value + "%", value))];

    private readonly ToneLibrary tones;
    private readonly Func<string?> chooseWav;
    private readonly Action<string>? toneFailed;
    private readonly Func<string> microphoneStatus;
    private bool muted;
    private bool voice;
    private bool microphoneAware;
    private VolumeOption volume = VolumeOptions[0];
    private string tone = "";
    private string microphone = "";

    public SoundViewModel(ConfigStore store, ToneLibrary tones, Action configurationChanged, Action testSound, Func<string?> chooseWav, Func<string> microphoneStatus, Action<string>? toneFailed = null)
        : base(AppPage.Sound, "Sound", store, configurationChanged)
    {
        this.tones = tones;
        this.chooseWav = chooseWav;
        this.toneFailed = toneFailed;
        this.microphoneStatus = microphoneStatus;
        TestSoundCommand = new RelayCommand(testSound);
        EventTonesCommand = new RelayCommand(() => SelectTone(tones.Reset, "Event tones in use."));
        ClassicChimeCommand = new RelayCommand(() => SelectTone(tones.UseClassicChime, "Classic chime in use."));
        ChooseWavCommand = new RelayCommand(ChooseWav);
        OnShown();
    }

    public RelayCommand TestSoundCommand { get; }
    public RelayCommand EventTonesCommand { get; }
    public RelayCommand ClassicChimeCommand { get; }
    public RelayCommand ChooseWavCommand { get; }

    public bool Muted
    {
        get => muted;
        set
        {
            if (Set(ref muted, value) && !Loading)
            { Write(config => config.Muted = value); }
        }
    }

    public bool Voice
    {
        get => voice;
        set
        {
            if (Set(ref voice, value) && !Loading)
            { Write(config => config.Voice = value); }
        }
    }

    public bool MicrophoneAware
    {
        get => microphoneAware;
        set
        {
            if (Set(ref microphoneAware, value) && !Loading)
            { Write(config => config.MicrophoneAwareVoice = value); }
        }
    }

    public VolumeOption Volume
    {
        get => volume;
        set
        {
            if (value is not null && Set(ref volume, value) && !Loading)
            { Write(config => config.NotificationVolume = value.Value); }
        }
    }

    public string Tone { get => tone; private set => Set(ref tone, value); }
    public string MicrophoneStatus { get => microphone; private set => Set(ref microphone, value); }

    public override void OnShown()
    {
        var config = Read();
        Loading = true;
        Muted = config.Muted;
        Voice = config.Voice;
        MicrophoneAware = config.MicrophoneAwareVoice;
        Volume = VolumeOptions.First(option => option.Value == NotificationVolume.Normalize(config.NotificationVolume));
        Loading = false;
        Tone = config.ToneName ?? "Event tones";
        MicrophoneStatus = microphoneStatus();
    }

    private void ChooseWav()
    {
        if (chooseWav() is { } file)
        { SelectTone(() => tones.Select(file), "Notification tone selected. Use Test sound when ready to listen."); }
    }

    private void SelectTone(Action select, string done)
    {
        try
        {
            select();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            Status = "The notification tone could not be selected: " + error.Message;
            toneFailed?.Invoke(Status);
            return;
        }
        Status = done;
        Tone = Read().ToneName ?? "Event tones";
    }
}
