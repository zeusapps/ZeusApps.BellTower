using System.Text;
using BellTower.IO;
using BellTower.Protocol;

namespace BellTower.Setup;

/// <summary>
/// Removes the on-demand scheduled task that an earlier version created as a fallback tray start. Setup apply and remove run this
/// when the earlier version's record is present; nothing creates or runs such a task any more.
/// </summary>
public static class HookStartTaskSetup
{
    public const string DefaultFolder = "ZeusApps.BellTower";

    private static string PowerShell => Path.Combine(Environment.SystemDirectory, "WindowsPowerShell", "v1.0", "powershell.exe");

    private const char Separator = (char)92;

    private static string Quote(string value) => "'" + value.Replace("'", "''", StringComparison.Ordinal) + "'";

    /// <summary>
    /// Removes the task and, when it is then empty, its folder. A task that is not there counts as removed; any other failure stops the script
    /// with a non-zero exit, so the caller keeps its record and ownership and the removal can be retried.
    /// </summary>
    public static string UnregisterScript(string taskPath)
    {
        var slash = taskPath.LastIndexOf(Separator);
        var folder = taskPath[..(slash + 1)];
        var name = taskPath[(slash + 1)..];
        return string.Join("\n",
            "$ErrorActionPreference = 'Stop'",
            // Only a genuine "not found" counts as already removed; any other lookup failure stops the script with a non-zero exit, so the
            // action fails and the record and ownership are kept for a retry.
            "$task = $null",
            "try { $task = Get-ScheduledTask -TaskName " + Quote(name) + " -TaskPath " + Quote(folder) + " -ErrorAction Stop }",
            "catch { if ($_.CategoryInfo.Category -ne 'ObjectNotFound') { throw } }",
            "if ($task) { Unregister-ScheduledTask -TaskName " + Quote(name) + " -TaskPath " + Quote(folder) + " -Confirm:$false -ErrorAction Stop }",
            "if (-not (Get-ScheduledTask -TaskPath " + Quote(folder) + " -ErrorAction SilentlyContinue)) {",
            "  try { $service = New-Object -ComObject 'Schedule.Service'; $service.Connect(); $service.GetFolder('\\').DeleteFolder(" + Quote(folder.Trim(Separator)) + ", 0) } catch { }",
            "}",
            // Every failure above stopped the script (ErrorActionPreference Stop); reaching here means the task is gone, whatever the folder step left in $?.
            "exit 0");
    }

    /// <summary>The record an earlier version's setup wrote after it created the task; absent when no leftover task is known for this data directory.</summary>
    public static string RecordPath(string root) => Path.Combine(HookTrayStart.StateDirectory(root), "task.txt");

    /// <summary>The task path an earlier version created for a data directory: unique per data directory, under a folder (a test uses its own folder).</summary>
    public static string TaskPath(string root, string folder = DefaultFolder) =>
        "\\" + folder + "\\HookStart-" + ContentHash.Compute(Path.TrimEndingDirectorySeparator(Path.GetFullPath(root)).ToUpperInvariant() + "hook-start-task")[..16];

    /// <summary>
    /// The removal as a setup action when an earlier version left a task, or null. The record that lets a retry find the task is deleted
    /// only after the task is gone; a failure keeps it so setup can be rerun. <paramref name="executable"/> replaces PowerShell for a test.
    /// </summary>
    public static SetupAction? RemoveLeftover(string root, string? executable = null)
    {
        if (!File.Exists(RecordPath(root)))
        {
            return null;
        }
        var task = TaskPath(root);
        return new("Remove the tray start task left by an earlier version " + task, executable ?? PowerShell, Arguments(UnregisterScript(task)))
        {
            Failure = "The tray start task left by an earlier version could not be removed. Its record was kept; rerun setup.",
            NodeEnvironment = false,
            OnSuccess = () => ClearRecord(root)
        };
    }

    private static void ClearRecord(string root)
    {
        try
        {
            File.Delete(RecordPath(root));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException) { }
    }

    private static string[] Arguments(string script) =>
        ["-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass", "-EncodedCommand", Convert.ToBase64String(Encoding.Unicode.GetBytes(script))];
}
