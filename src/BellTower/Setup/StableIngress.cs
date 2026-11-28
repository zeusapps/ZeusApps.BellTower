using BellTower.Distribution;

namespace BellTower.Setup;

/// <summary>
/// The one ingress file the provider hooks name, in the data directory. The command text never changes, so provider trust stays valid;
/// setup creates the file and every update or switch replaces its bytes with the selected version's ingress.
/// </summary>
public static class StableIngress
{
    public const string FileName = "bell-tower-ingress.exe";

    public static string Directory(string dataRoot) => Path.Combine(dataRoot, "integrations", "provider-ingress");

    public static string PathIn(string dataRoot) => Path.Combine(Directory(dataRoot), FileName);

    /// <summary>The old per-hash images that hook commands named before the stable path.</summary>
    public static string LegacyImages(string dataRoot) => Path.Combine(Directory(dataRoot), "1");

    /// <summary>Setup: creates the file at <paramref name="target"/> or replaces it with the selected version's ingress.</summary>
    public static void Place(string target, string source)
    {
        System.IO.Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        if (File.Exists(target))
        {
            Replace(target, source);
            return;
        }
        var staged = target + ".new";
        File.Copy(source, staged, true);
        File.Move(staged, target);
    }

    /// <summary>Update or switch: replaces the file with the selected version's ingress. Does nothing when setup never created it.</summary>
    /// <remarks>
    /// Windows lets a running image be replaced by rename, so a hook running at that moment finishes on the old bytes. Old copies that are
    /// still running cannot be deleted yet and are removed at a later swap.
    /// </remarks>
    public static void Replace(string target, string source)
    {
        if (!File.Exists(target))
        {
            return;
        }
        if (Installation.Hash(target) != Installation.Hash(source))
        {
            var staged = target + ".new";
            File.Copy(source, staged, true);
            File.Replace(staged, target, target + ".old-" + Guid.NewGuid().ToString("N"));
        }
        foreach (var old in System.IO.Directory.GetFiles(Path.GetDirectoryName(target)!, Path.GetFileName(target) + ".old-*"))
        {
            try
            { File.Delete(old); }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
        }
    }

    /// <summary>
    /// Setup: removes the per-hash images once no owned hook of either provider names one any more (setup for one client leaves the other client's
    /// hooks on them); an image still in use is left for the next setup.
    /// </summary>
    public static void DeleteLegacyImagesWhenUnused(string dataRoot)
    {
        try
        {
            if (!System.IO.Directory.Exists(LegacyImages(dataRoot)))
            {
                return;
            }
            var owned = BellTower.IO.AtomicFile.Read<IntegrationOwnership>(Path.Combine(dataRoot, "integration.json"));
            if (owned is not null && owned.Commands.Keys.Any(settings => File.Exists(settings) && NamesAnImage.IsMatch(File.ReadAllText(settings))))
            {
                return;
            }
            System.IO.Directory.Delete(LegacyImages(dataRoot), true);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
    }

    private static readonly System.Text.RegularExpressions.Regex NamesAnImage = new(@"provider-ingress[/\\]+1[/\\]+[0-9a-fA-F]{64}", System.Text.RegularExpressions.RegexOptions.CultureInvariant);
}
