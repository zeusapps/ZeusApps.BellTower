using System.Text.Json;
using System.Text.Json.Serialization;

namespace BellTower.Core;

public enum StripOrientation
{
    Horizontal,
    Vertical
}

// Saved as "horizontal" / "vertical". AppConfig applies it on the property because the shared options' own enum converter outranks a type attribute.
public sealed class StripOrientationConverter() : JsonStringEnumConverter<StripOrientation>(JsonNamingPolicy.CamelCase);
