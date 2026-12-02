using System.Text.RegularExpressions;
using BellTower.Core;

namespace BellTower.Tray;

/// <summary>Text and glyph rules of the strip, kept free of window code. Glyphs are Segoe Fluent Icons code points that Segoe MDL2 Assets shares.</summary>
public static partial class StripText
{
    public const string IconFonts = "Segoe Fluent Icons, Segoe MDL2 Assets";
    public const string Bell = "";
    public const string Viewed = "";
    public const string Unverified = "";

    /// <summary>One glyph per reason, used at every density. Null means an unverified chip.</summary>
    public static string Glyph(AttentionReason? reason) => reason switch
    {
        AttentionReason.Permission => "",
        AttentionReason.Question => "",
        AttentionReason.Done => "",
        AttentionReason.Error => "",
        _ => Unverified
    };

    /// <summary>The collapsed bell's fill for the most urgent reason: red for needs help, orange for permission, blue for a question, green for finished.</summary>
    public static string ReasonColor(AttentionReason? reason) => reason switch
    {
        AttentionReason.Error => "#C42B1C",
        AttentionReason.Permission => "#C25E00",
        AttentionReason.Question => "#0F6CBD",
        AttentionReason.Done => "#107C10",
        _ => "#6B6B6B"
    };

    /// <summary>The compact timer: leading zero hours dropped, so 00:03:41 reads 3:41 and 01:03:41 reads 1:03:41.</summary>
    public static string ShortElapsed(string elapsed)
    {
        var parts = elapsed.Split(':');
        if (parts.Length != 3 || !int.TryParse(parts[0], out var hours))
        {
            return elapsed;
        }

        var minutes = int.TryParse(parts[1], out var value) ? value.ToString() : parts[1];
        return hours == 0 ? $"{minutes}:{parts[2]}" : $"{hours}:{parts[1]}:{parts[2]}";
    }

    /// <summary>Every digit as 8, so measuring a timer gives the same length whatever the seconds are.</summary>
    public static string Tabular(string text) => Digits().Replace(text, "8");

    [GeneratedRegex("[0-9]")]
    private static partial Regex Digits();
}
