namespace BellTower.Tray;

public enum StripDensity
{
    Full,
    Compact,
    Minimal
}

/// <summary>A chip's length along the strip's axis at each density, including its spacing.</summary>
public readonly record struct ChipLengths(double Full, double Compact, double Minimal)
{
    public double At(StripDensity density) => density switch
    {
        StripDensity.Full => Full,
        StripDensity.Compact => Compact,
        _ => Minimal
    };
}

public readonly record struct StripFitResult(StripDensity Density, int Visible);

public static class StripFit
{
    /// <summary>
    /// The first density at which every chip fits beside the handle; otherwise minimal with the longest prefix that fits beside the
    /// overflow element. The handle, overflow element and available length share the chips' axis and spacing.
    /// </summary>
    public static StripFitResult Fit(IReadOnlyList<ChipLengths> chips, double handle, double overflow, double available)
    {
        foreach (var density in new[] { StripDensity.Full, StripDensity.Compact })
        {
            if (handle + chips.Sum(chip => chip.At(density)) <= available)
            {
                return new(density, chips.Count);
            }
        }

        if (handle + chips.Sum(chip => chip.Minimal) <= available)
        {
            return new(StripDensity.Minimal, chips.Count);
        }

        var used = handle + overflow;
        var visible = 0;
        while (visible < chips.Count && used + chips[visible].Minimal <= available)
        {
            used += chips[visible].Minimal;
            visible++;
        }

        return new(StripDensity.Minimal, visible);
    }
}
