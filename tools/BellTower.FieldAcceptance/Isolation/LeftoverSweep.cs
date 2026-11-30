using System.Diagnostics;

namespace BellTower.FieldAcceptance.Isolation;

/// <summary>
/// The preflight sweep: removes only what an earlier, interrupted harness run can have left behind. A process is the harness's only
/// when its image lies under <c>artifacts\field-acceptance\runs\</c>. The user's own tray never matches the rule.
/// Run it while no other harness run is active: a concurrent run's processes match the same rule.
/// </summary>
public static class LeftoverSweep
{
    /// <summary>True when a process image lies under the harness run directories.</summary>
    public static bool IsHarnessImage(string image, string runsBase) => image.Length > 0 && PathRelation.IsUnderOrEqual(image, runsBase);

    /// <summary>Ends the harness-owned leftover processes and returns one line per removal; <paramref name="harnessBase"/> is <c>artifacts\field-acceptance</c>.</summary>
    public static IReadOnlyList<string> Run(string harnessBase, int excludePid) =>
        [.. KillProcessesUnder(Path.Combine(harnessBase, "runs"), excludePid).Select(process => "process " + process)];

    /// <summary>Ends every process whose image is under <paramref name="root"/> (never the given pid) and describes each one.</summary>
    public static IReadOnlyList<string> KillProcessesUnder(string root, int excludePid)
    {
        var killed = new List<string>();
        foreach (var process in Process.GetProcesses())
        {
            using (process)
            {
                try
                {
                    if (process.Id != excludePid && process.MainModule?.FileName is { } image && PathRelation.IsUnderOrEqual(image, root))
                    {
                        process.Kill(true);
                        killed.Add(Path.GetFileName(image) + " pid " + process.Id + " (killed)");
                    }
                }
                catch (Exception exception) when (exception is System.ComponentModel.Win32Exception or InvalidOperationException or NotSupportedException)
                {
                    // The process ended or is not ours to inspect.
                }
            }
        }
        return killed;
    }
}
