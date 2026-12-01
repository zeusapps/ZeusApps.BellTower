using System.CommandLine;
using BellTower.Core;
using BellTower.IO;

namespace BellTower.Cli;

internal sealed class VolumeCommand : Command
{
    public VolumeCommand(Option<string?> dataDirectory) : base("volume", "Show or set the notification volume: off or 10 to 100 in steps of 10.")
    {
        var level = new Argument<string?>("level") { Description = "off or 10, 20 ... 100. Omit to print the current value.", Arity = ArgumentArity.ZeroOrOne };
        Arguments.Add(level);
        SetAction(result =>
        {
            var store = new ConfigStore(CommonOptions.Paths(result, dataDirectory));
            var text = result.GetValue(level);
            if (text is not null)
            {
                int? target = null;
                if (!text.Equals("off", StringComparison.OrdinalIgnoreCase))
                {
                    target = int.TryParse(text, out var parsed) ? NotificationVolume.Normalize(parsed) : null;
                    if (target is null)
                    {
                        throw new ArgumentException($"'{text}' is not a notification volume. Use off or one of {string.Join(", ", NotificationVolume.Presets)}.");
                    }
                }

                store.Update(config => config.NotificationVolume = target);
            }

            var current = NotificationVolume.Normalize(store.Read().NotificationVolume);
            result.InvocationConfiguration.Output.WriteLine(current is { } value ? value + "%" : "off");
        });
    }
}
