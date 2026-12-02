using System.Runtime.ExceptionServices;
using Xunit;

namespace BellTower.Tests.Testing;

/// <summary>Runs WPF window checks on a short-lived STA thread; the failure is rethrown on the caller.</summary>
internal static class Wpf
{
    public static void Run(Action action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception error)
            {
                failure = error;
            }
        })
        { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(60)), "WPF check timed out.");
        if (failure is not null)
        {
            ExceptionDispatchInfo.Capture(failure).Throw();
        }
    }
}
