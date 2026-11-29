namespace BellTower.IO;

/// <summary>
/// Removes files an earlier version left in the data directory and this version never reads: the normalized event folder, the
/// per-provider ingress revision records and the backup copies of the state and identity files. Best effort, run once at tray start.
/// </summary>
public static class LeftoverFiles
{
    public static void Remove(DataPaths paths)
    {
        try
        {
            var inbox = Path.Combine(paths.Root, "inbox");
            if (Directory.Exists(inbox))
            {
                Directory.Delete(inbox, recursive: true);
            }
            DeleteMatching(paths.Root, "*-ingress-revision.json");
            DeleteMatching(paths.Root, "*.json.bak");
            DeleteMatching(paths.Identities, "*.json.bak");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // A file in use is left for the next start.
        }
    }

    private static void DeleteMatching(string directory, string pattern)
    {
        if (!Directory.Exists(directory))
        {
            return;
        }
        foreach (var file in Directory.EnumerateFiles(directory, pattern))
        {
            try
            {
                File.Delete(file);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
            }
        }
    }
}
