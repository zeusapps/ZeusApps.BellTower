using BellTower.Core;

namespace BellTower.Tray;

/// <summary>What the tray does with one tick's alert decisions: sessions to queue as audio, chips to pulse, and log lines. No provider-specific code.</summary>
public sealed record AlertEffects(IReadOnlyList<SessionState> Audio, IReadOnlyList<(string Key, string Episode)> Pulses, IReadOnlyList<(string Code, string Reason)> Logs)
{
    public static AlertEffects From(IEnumerable<AlertDecision> decisions)
    {
        var audio = new List<SessionState>();
        var pulses = new List<(string, string)>();
        var logs = new List<(string, string)>();
        foreach (var decision in decisions)
        {
            switch (decision.Kind)
            {
                case AlertKind.Announce:
                    audio.Add(decision.Session!);
                    break;
                case AlertKind.HeldBack:
                    // The chip already pulses as it appears; only the sound is held back.
                    logs.Add(("alert-held-back", decision.Key + " " + ReasonOf(decision) + ": the owning window is in front with recent input"));
                    break;
                case AlertKind.HeldBackAnnounce:
                    pulses.Add((decision.Key, decision.Episode));
                    if (decision.Audio)
                    {
                        audio.Add(decision.Session!);
                    }

                    logs.Add(("alert-held-back-announced", decision.Key + " " + ReasonOf(decision) + ": still open after the held-back delay" + (decision.Audio ? "" : ", muted")));
                    break;
                default:
                    logs.Add(("alert-held-back-dropped", decision.Key + ": the episode ended, was acknowledged or was silenced"));
                    break;
            }
        }

        return new(audio, pulses, logs);
    }

    private static string ReasonOf(AlertDecision decision) => AlertPolicy.ReasonText(decision.Session?.Reason);
}
