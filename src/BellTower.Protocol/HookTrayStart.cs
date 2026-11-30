using System.Globalization;
using BellTower.IO;

namespace BellTower.Protocol;

public enum HookStartOutcome
{
    TrayRunning,
    UserStopped,
    UpdatePending,
    NoLauncher,
    Throttled,
    Started,
    Failed
}

/// <summary>
/// Starts a stopped tray from the hook ingress (design decision 9). Every step is bounded and none waits for the tray:
/// the mutex open is the only cost while a tray runs, and a failure leaves the capture queued and the hook unchanged.
/// The same code is linked into the tray (records, user stop) and the diagnostics, so the names and records cannot diverge.
/// </summary>
public static class HookTrayStart
{
    public const string TrayArea = "tray-instance";
    public const string LauncherName = "bell-tower.exe";
    // Long enough that a slow tray start (it consumes the queue only after it shows) is not retried by every hook of a busy
    // session, short enough that a start that failed is retried within a minute of the next hook.
    public static readonly TimeSpan AttemptInterval = TimeSpan.FromSeconds(30);
    // The update marker is honored for as long as the update transaction itself honors it (UpdateTransaction.RestartPending).
    private static readonly TimeSpan UpdateWindow = TimeSpan.FromMinutes(10);
    private const int RecordLimit = 2048;

    public static string StateDirectory(string root) => Path.Combine(root, "hook-start");
    public static string LauncherRecord(string root) => Path.Combine(StateDirectory(root), "launcher.txt");
    public static string UserStopRecord(string root) => Path.Combine(StateDirectory(root), "user-stop.txt");
    public static string LastAttemptRecord(string root) => Path.Combine(StateDirectory(root), "last-attempt.txt");

    /// <summary>The one named-object computation for a data directory, shared by the tray, the CLI and this ingress.</summary>
    public static string MutexName(string root, string area) =>
        "Local\\BellTower-" + ContentHash.Compute(Path.TrimEndingDirectorySeparator(Path.GetFullPath(root)).ToUpperInvariant() + area)[..24];

    public static bool TrayRunning(string root)
    {
        try
        {
            if (!Mutex.TryOpenExisting(MutexName(root, TrayArea), out var mutex))
            {
                return false;
            }
            mutex.Dispose();
            return true;
        }
        catch (UnauthorizedAccessException)
        {
            return true; // The object exists but belongs to someone else: starting another tray cannot help.
        }
        catch (Exception exception) when (exception is ArgumentException or IOException or WaitHandleCannotBeOpenedException)
        {
            return false;
        }
    }

    /// <summary>Null when a desktop shell can be verified now (for doctor); otherwise the bounded reason. Opens and releases the shell handle.</summary>
    public static string? ShellProblem()
    {
        var shell = DesktopShell.Open();
        shell.Close();
        return shell.Problem;
    }

    public static HookStartOutcome TryStart(string root) => TryStart(root, null, null);

    /// <summary>The start is injectable only so a test can supply a failing or recording shell start and a clock.</summary>
    internal static HookStartOutcome TryStart(string root, DateTimeOffset? at, Func<string, string, (HookStartOutcome Outcome, string Detail)>? shellStart)
    {
        try
        {
            root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));
            if (TrayRunning(root))
            {
                return HookStartOutcome.TrayRunning;
            }
            if (UserStopActive(root))
            {
                return HookStartOutcome.UserStopped;
            }
            if (UpdatePending(root))
            {
                return HookStartOutcome.UpdatePending;
            }
            // No valid record: nothing is searched for and nothing starts. The launcher is validated before an attempt is claimed.
            if (ValidLauncher(root, out _) is not { } launcher)
            {
                return HookStartOutcome.NoLauncher;
            }
            var now = at ?? DateTimeOffset.UtcNow;
            if (!TryClaimAttempt(root, now))
            {
                return HookStartOutcome.Throttled;
            }
            var (outcome, detail) = (shellStart ?? TrayProcess.Start)(launcher, root);
            RecordAttempt(root, now, outcome.ToString(), detail);
            return outcome;
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            return HookStartOutcome.Failed;
        }
    }

    // ---- Launcher record -------------------------------------------------------------------------------------------

    /// <summary>Records the stable launcher when it passes the same checks the ingress applies. A path that fails them is not recorded.</summary>
    public static void RecordLauncher(string root, string launcher)
    {
        try
        {
            if (LauncherProblem(launcher) is not null)
            {
                return;
            }
            var record = LauncherRecord(root);
            if (ReadRecord(record) != launcher)
            {
                WriteRecord(record, launcher);
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException) { }
    }

    /// <summary>The recorded launcher, or null with the reason it cannot be used.</summary>
    public static string? ValidLauncher(string root, out string reason)
    {
        var recorded = ReadRecord(LauncherRecord(root))?.Trim();
        if (string.IsNullOrEmpty(recorded))
        {
            reason = "no launcher recorded";
            return null;
        }
        reason = LauncherProblem(recorded) ?? "";
        return reason.Length == 0 ? recorded : null;
    }

    /// <summary>Null when the path is an absolute local path to an existing regular file named bell-tower.exe.</summary>
    internal static string? LauncherProblem(string path)
    {
        try
        {
            if (path.Length is 0 or > 1024 || !Path.IsPathFullyQualified(path) || path.StartsWith(@"\\", StringComparison.Ordinal) ||
                !string.Equals(Path.GetFullPath(path), path, StringComparison.Ordinal))
            {
                return "recorded path is not a plain absolute local path";
            }
            if (!string.Equals(Path.GetFileName(path), LauncherName, StringComparison.OrdinalIgnoreCase))
            {
                return "recorded file is not " + LauncherName;
            }
            var attributes = File.GetAttributes(path);
            if ((attributes & (FileAttributes.Directory | FileAttributes.Device)) != 0)
            {
                return "recorded path is not a regular file";
            }
            return null;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return "recorded launcher does not exist or cannot be read";
        }
    }

    // ---- User stop ---------------------------------------------------------------------------------------------------

    /// <summary>The identity of the current Windows sign-in: the token's logon session id plus that session's logon time, so a reused id after a restart does not match.</summary>
    public static string? SignInToken() => TrayProcess.SignInToken();

    public static void RecordUserStop(string root)
    {
        try
        {
            if (SignInToken() is { } token)
            {
                WriteRecord(UserStopRecord(root), token);
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException) { }
    }

    public static void ClearUserStop(string root)
    {
        try
        {
            File.Delete(UserStopRecord(root));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException) { }
    }

    /// <summary>True only while the record belongs to this sign-in; a record from another sign-in or boot is stale and ignored.</summary>
    public static bool UserStopActive(string root) => ReadRecord(UserStopRecord(root)) is { } recorded && SignInToken() is { } token &&
        string.Equals(recorded.Trim(), token, StringComparison.Ordinal);

    // ---- Update or switch transaction ---------------------------------------------------------------------------------

    /// <summary>A cheap reading of the update marker. The tray's own start gate stays authoritative.</summary>
    public static bool UpdatePending(string root)
    {
        try
        {
            var marker = new FileInfo(Path.Combine(root, "updates", "restart.json"));
            return marker.Exists && DateTime.UtcNow - marker.LastWriteTimeUtc < UpdateWindow;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    // ---- Attempt record ------------------------------------------------------------------------------------------------

    /// <summary>
    /// At most one attempt per interval: a hook proceeds when the last attempt is missing or older than the interval, and records
    /// the attempt before it starts. Two hooks racing can both start a process; the tray-instance mutex keeps one tray.
    /// </summary>
    private static bool TryClaimAttempt(string root, DateTimeOffset now)
    {
        if (LastAttempt(root) is { } previous && now - previous.At < AttemptInterval)
        {
            return false;
        }
        return RecordAttempt(root, now, "Claimed", "");
    }

    private static bool RecordAttempt(string root, DateTimeOffset at, string outcome, string detail)
    {
        try
        {
            WriteRecord(LastAttemptRecord(root), at.ToString("O", CultureInfo.InvariantCulture) + "\t" + outcome + "\t" + detail);
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return false;
        }
    }

    // ---- Diagnostics ----------------------------------------------------------------------------------------------------

    public static (DateTimeOffset At, string Outcome, string Detail)? LastAttempt(string root)
    {
        var parts = ReadRecord(LastAttemptRecord(root))?.Split('\t');
        return parts is { Length: 3 } && DateTimeOffset.TryParse(parts[0], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var at)
            ? (at, parts[1], parts[2]) : null;
    }

    public static string? ReadRecord(string path)
    {
        try
        {
            var info = new FileInfo(path);
            return info.Exists && info.Length <= RecordLimit ? File.ReadAllText(path) : null;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return null;
        }
    }

    private static void WriteRecord(string path, string content)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temporary, content);
            File.Move(temporary, path, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporary))
            {
                File.Delete(temporary);
            }
        }
    }
}
