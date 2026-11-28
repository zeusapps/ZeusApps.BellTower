using System.CommandLine;
using BellTower.Distribution;
using BellTower.Updates;

namespace BellTower.Cli;

internal sealed class UseCommand : Command
{
    public UseCommand(Option<string?> dataDirectory) : base("use", "Select an installed version, newer or older, through the same transaction as an update.")
    {
        var version = new Argument<string>("version") { Description = "An installed version, for example 0.1.11." };
        Arguments.Add(version);
        SetAction(result =>
        {
            var installation = Installation.ForPayload(Environment.ProcessPath!)
                ?? throw new InvalidOperationException("use requires the versioned Windows ZIP layout.");
            var paths = CommonOptions.Paths(result, dataDirectory);
            var target = result.GetRequiredValue(version);
            return UpdateCommand.Launch(result.InvocationConfiguration.Output, installation, UpdateTransaction.StageUse(installation, paths, target), target, wait: true);
        });
    }
}
