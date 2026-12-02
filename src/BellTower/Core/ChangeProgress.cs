namespace BellTower.Core;

public enum ProgressState
{
    None,
    Planning,
    InProgress,
    AllChecked,
    Archived
}

/// <summary>Task progress of the OpenSpec change a session works on. Section is the heading of the first unchecked task, or empty.</summary>
public sealed record ChangeProgress(ProgressState State, int Checked = 0, int Total = 0, string Section = "")
{
    public static readonly ChangeProgress None = new(ProgressState.None);
    public static readonly ChangeProgress Planning = new(ProgressState.Planning);
    public static readonly ChangeProgress Archived = new(ProgressState.Archived);
}

public static class TaskProgress
{
    /// <summary>Counts list lines that start (after whitespace) with "- [ ]", "- [x]", "- [X]" or the "*" forms; a text without tasks is Planning.</summary>
    public static ChangeProgress Parse(string text)
    {
        var total = 0;
        var done = 0;
        var heading = "";
        string? section = null;
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Trim();
            if (line.StartsWith("## ", StringComparison.Ordinal))
            {
                heading = line[3..].Trim();
            }
            else if (line.Length >= 5 && line[0] is '-' or '*' && line[1] == ' ' && line[2] == '[' && line[4] == ']' && line[3] is ' ' or 'x' or 'X')
            {
                total++;
                if (line[3] != ' ')
                { done++; }
                else
                { section ??= heading; }
            }
        }
        return total == 0 ? ChangeProgress.Planning
            : done == total ? new(ProgressState.AllChecked, done, total) : new(ProgressState.InProgress, done, total, section ?? "");
    }
}
