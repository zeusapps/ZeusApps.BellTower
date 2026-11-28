namespace BellTower.Core;

// Shared user controls over identity pins and colour (CLI and tray call the same rules).
public static class IdentityControls
{
    // A named or hex colour is honoured even when close to another session's colour; "random" (or null) clears
    // the pin and allocates a distinct series color that no other live session uses (the session's own current color is excluded).
    public static void ApplyColor(SessionIdentity identity, string? color, Func<Palette> allocate)
    {
        var random = string.IsNullOrWhiteSpace(color) || string.Equals(color, "random", StringComparison.OrdinalIgnoreCase);
        var palette = random ? allocate() : Palette.FromColor(color!.Trim());
        identity.ColorPin = random ? null : color!.Trim().ToLowerInvariant();
        identity.Palette = palette;
        identity.PaletteOrigin = PaletteOrigins.User;
    }

    // Clears the Bell Tower pins (title, change, checkout, colour) and picks a distinct series color like random color. Native
    // user titles, live work evidence and provider ownership are kept; the resolver re-derives the
    // automatic subject and checkout on its next pass. Attention state lives in another store and is untouched.
    public static void Reset(SessionIdentity identity, Func<Palette> allocate)
    {
        identity.ManualName = null;
        ChangeOrigin.Pin(identity, null);
        identity.CheckoutPin = null;
        CheckoutPolicy.Release(identity);
        identity.ColorPin = null;
        identity.Palette = allocate();
        identity.PaletteOrigin = PaletteOrigins.User;
        identity.LaunchPresentationPending = null;
    }
}

// Values of SessionIdentity.PaletteOrigin.
public static class PaletteOrigins
{
    public const string Derived = "derived";
    public const string Launch = "launch";
    public const string User = "user";
}
