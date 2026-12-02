using System.Text.RegularExpressions;
using BellTower.Core;

namespace BellTower.Sessions;

// Derives a session's change progress from tasks.md without starting a process. The change folder is looked up in the working checkout,
// then the planning root, then the launch directory; the first that has it wins. tasks.md is read again only when its write time or size
// changed, and an unreadable file keeps the last good value.
public sealed class ChangeProgressReader(Func<DateTimeOffset>? clock = null, Func<string, string>? readText = null)
{
    private const int CacheLimit = 128;
    private static readonly TimeSpan ArchiveLife = TimeSpan.FromSeconds(30);
    private readonly Func<DateTimeOffset> clock = clock ?? (() => DateTimeOffset.UtcNow);
    private readonly Func<string, string> readText = readText ?? File.ReadAllText;
    private readonly Dictionary<string, (DateTime Written, long Length, ChangeProgress Progress, long Order)> files = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, (DateTimeOffset At, string[] Names)> archives = new(StringComparer.OrdinalIgnoreCase);
    private long order;

    public ChangeProgress Read(SessionIdentity identity, string sessionDirectory)
    {
        var change = identity.WorkSubject;
        if (string.IsNullOrWhiteSpace(change) || change.IndexOfAny(['/', Path.DirectorySeparatorChar, ':']) >= 0 || change is "." or "..")
        { return ChangeProgress.None; }
        var roots = new List<string>();
        foreach (var root in new[] { identity.WorkingCheckout, identity.SelectionRoot, identity.LaunchDirectory ?? sessionDirectory })
        {
            if (!string.IsNullOrEmpty(root) && !roots.Any(known => CheckoutPolicy.SamePath(known, root)))
            { roots.Add(root); }
        }
        foreach (var root in roots)
        {
            var folder = Path.Combine(root, "openspec", "changes", change);
            if (Directory.Exists(folder))
            { return Tasks(Path.Combine(folder, "tasks.md")); }
        }
        var archived = new Regex($@"^\d{{4}}-\d{{2}}-\d{{2}}-{Regex.Escape(change)}$", RegexOptions.CultureInvariant);
        return roots.Any(root => ArchiveNames(root).Any(name => archived.IsMatch(name))) ? ChangeProgress.Archived : ChangeProgress.None;
    }

    private ChangeProgress Tasks(string path)
    {
        try
        {
            var info = new FileInfo(path);
            if (!info.Exists)
            { return ChangeProgress.Planning; }
            if (files.TryGetValue(path, out var hit) && hit.Written == info.LastWriteTimeUtc && hit.Length == info.Length)
            { return hit.Progress; }
            var progress = TaskProgress.Parse(readText(path));
            if (files.Count >= CacheLimit && !files.ContainsKey(path))
            { files.Remove(files.MinBy(pair => pair.Value.Order).Key); }
            files[path] = (info.LastWriteTimeUtc, info.Length, progress, ++order);
            return progress;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return files.TryGetValue(path, out var last) ? last.Progress : ChangeProgress.None;
        }
    }

    private string[] ArchiveNames(string root)
    {
        if (archives.TryGetValue(root, out var hit) && clock() - hit.At < ArchiveLife)
        { return hit.Names; }
        string[] names;
        try
        {
            var folder = Path.Combine(root, "openspec", "changes", "archive");
            names = Directory.Exists(folder) ? Directory.EnumerateDirectories(folder).Select(Path.GetFileName).OfType<string>().ToArray() : [];
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        { names = []; }
        if (archives.Count >= CacheLimit)
        { archives.Remove(archives.MinBy(pair => pair.Value.At).Key); }
        archives[root] = (clock(), names);
        return names;
    }
}
