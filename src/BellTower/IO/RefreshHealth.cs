namespace BellTower.IO;

/// <summary>The persisted record of a failing tray refresh: written on transitions only, read by doctor.</summary>
public sealed record RefreshHealthRecord(DateTimeOffset? FailingSince, string? Reason, DateTimeOffset? LastSuccess);

/// <summary>
/// Logs a tray refresh failure when its reason changes, never once per tick, and records the failure window for doctor.
/// Shared by both providers: the refresh is the shared state drain.
/// </summary>
public sealed class RefreshHealth(DataPaths paths, TimeProvider? time = null)
{
    public const int MaxReasonLength = 200;

    private readonly TimeProvider clock = time ?? TimeProvider.System;
    private RefreshHealthRecord? record;
    private bool loaded;
    private string? loggedReason;
    private DateTimeOffset? lastSuccess;

    public static RefreshHealthRecord? Read(DataPaths paths)
    {
        try
        {
            return File.Exists(paths.RefreshHealth) ? AtomicFile.Read<RefreshHealthRecord>(paths.RefreshHealth) : null;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or InvalidDataException)
        {
            return null;
        }
    }

    public void Failed(Exception exception)
    {
        Load();
        var now = clock.GetUtcNow();
        var reason = new string((exception.GetType().Name + ": " + exception.Message).Where(c => !char.IsControl(c)).Take(MaxReasonLength).ToArray());
        var since = record?.FailingSince ?? now;
        if (record?.FailingSince is null)
        {
            loggedReason = null;
        }
        if (reason == loggedReason)
        {
            return;
        }
        loggedReason = reason;
        new LocalLog(paths).Write("tray-refresh-failed", reason);
        Persist(new(since, reason, lastSuccess ?? record?.LastSuccess));
    }

    public void Succeeded()
    {
        Load();
        var now = clock.GetUtcNow();
        lastSuccess = now;
        if (record?.FailingSince is null)
        {
            return;
        }
        loggedReason = null;
        new LocalLog(paths).Write("tray-refresh-recovered");
        Persist(new(null, null, now));
    }

    private void Load()
    {
        if (!loaded)
        {
            loaded = true;
            record = Read(paths);
        }
    }

    private void Persist(RefreshHealthRecord value)
    {
        record = value;
        try
        {
            Directory.CreateDirectory(paths.Root);
            AtomicFile.Write(paths.RefreshHealth, Json.Encode(value));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
        }
    }
}
