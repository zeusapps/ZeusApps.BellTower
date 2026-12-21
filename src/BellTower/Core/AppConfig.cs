namespace BellTower.Core;

public sealed class AppConfig
{
    public UpdateSettings Updates { get; set; } = new();
    [System.Text.Json.Serialization.JsonExtensionData]
    public Dictionary<string, System.Text.Json.JsonElement>? AdditionalData { get; set; }
    public bool Voice { get; set; } = true;
    public bool Muted { get; set; }
    public bool MicrophoneAwareVoice { get; set; } = true;
    /// <summary>Notification volume percent (10..100 in steps of 10); null is Off and leaves Bell Tower's audio volume untouched. Other values read as Off.</summary>
    public int? NotificationVolume { get; set; }
    public string? ToneFile { get; set; }
    public string? ToneName { get; set; }
    public int AttachmentEvidenceGraceMinutes { get; set; } = 10;
    public ReminderSettings Reminders { get; set; } = new();
    public InPlaceSettings InPlace { get; set; } = new();
    /// <summary>Give plain native direct sessions (Claude Code, standalone Codex) the managed tab title and identity palette background. On by default; a saved false is kept.</summary>
    public bool NativePresentation { get; set; } = true;
    /// <summary>Direction of the notification strip: a row (default) or a column.</summary>
    [System.Text.Json.Serialization.JsonConverter(typeof(StripOrientationConverter))]
    public StripOrientation StripOrientation { get; set; } = StripOrientation.Horizontal;
}
