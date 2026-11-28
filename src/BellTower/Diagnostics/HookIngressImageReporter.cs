using System.Text.RegularExpressions;
using BellTower.Distribution;
using BellTower.IO;
using BellTower.Setup;

namespace BellTower.Diagnostics;

/// <summary>
/// Read-only doctor view, per provider, of whether the owned hook commands reach the selected version's ingress: they name the stable
/// ingress file, whose bytes an update or switch replaces with the selected version's ingress. Nothing is written.
/// </summary>
public sealed class HookIngressImageReporter(DataPaths paths, Func<string?>? selectedHash = null, string? claudeConfigDirectory = null, string? codexHome = null)
{
    public const string Current = "current";
    public const string Mismatch = "mismatch";
    public const string PerHash = "per-hash (run setup once)";
    public const string Unknown = "unknown";
    public const string MismatchAdvice = "run bell-tower use <selected version>, or rerun setup --host-bridge --apply";
    public const string PerHashAdvice = "rerun setup --host-bridge --apply once; Codex asks to trust the changed hooks";

    public sealed record ProviderImage(string Status, string? Advice);

    public object Report() => new { Claude = Provider("claude"), Codex = Provider("codex") };

    public ProviderImage Provider(string provider)
    {
        var commands = new HookDeliveryReporter(paths, claudeConfigDirectory, codexHome).LiveOwnedCommands(provider);
        var status = Evaluate(commands, StableHash(), (selectedHash ?? SelectedHash)());
        return new(status, status switch { PerHash => PerHashAdvice, Mismatch => MismatchAdvice, _ => null });
    }

    /// <summary>Per-hash when a live owned command still names an old image, current when the stable file equals the selected ingress, mismatch when it differs, unknown when nothing can be compared.</summary>
    public static string Evaluate(IEnumerable<string> commands, string? stableHash, string? selected)
    {
        var owned = commands.ToList();
        if (owned.Any(command => PerHashPattern.IsMatch(command)))
        {
            return PerHash;
        }
        if (!owned.Any(command => StablePattern.IsMatch(command)) || stableHash is null || selected is null)
        {
            return Unknown;
        }
        return stableHash.Equals(selected, StringComparison.OrdinalIgnoreCase) ? Current : Mismatch;
    }

    private string? StableHash()
    {
        try
        {
            var path = StableIngress.PathIn(paths.Root);
            return File.Exists(path) ? Installation.Hash(path) : null;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    private static string? SelectedHash()
    {
        try
        {
            var processPath = Environment.ProcessPath;
            if (string.IsNullOrWhiteSpace(processPath))
            {
                return null;
            }
            var directory = Path.GetDirectoryName(Path.GetFullPath(processPath))!;
            var installation = File.Exists(Path.Combine(directory, "installation.json")) ? new Installation(directory) : Installation.ForPayload(processPath);
            return installation?.Contract(installation.Selection().Version).Files?.GetValueOrDefault("bell-tower-ingress.exe");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or InvalidDataException or System.Text.Json.JsonException)
        {
            return null;
        }
    }

    private static readonly Regex PerHashPattern = new(@"[/\\]provider-ingress[/\\]1[/\\][0-9a-fA-F]{64}[/\\]bell-tower-ingress\.exe", RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(250));
    private static readonly Regex StablePattern = new(@"[/\\]provider-ingress[/\\]bell-tower-ingress\.exe", RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(250));
}
