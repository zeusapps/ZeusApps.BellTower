using BellTower.Core;
using BellTower.IO;
using BellTower.Tests.Testing;
using Xunit;

namespace BellTower.Tests.IO;

public sealed class ReliabilityTests
{
    [Fact]
    public void EventReceiptsDoNotGrowWithoutBoundAcrossCommittedBatches()
    {
        using var w = new TestWorkspace();
        var events = new StateStore(w.Paths);
        var state = new StateStore(w.Paths);
        events.Record(TestWorkspace.Event(EventKind.Register));
        state.Drain();
        var initial = new FileInfo(w.Paths.State).Length;
        for (var i = 0; i < 100; i++)
        {
            events.Record(TestWorkspace.Event(EventKind.Register));
            state.Drain();
        }

        Assert.True(new FileInfo(w.Paths.State).Length < initial * 2);
    }

    [Fact]
    public void TrailingDirectorySeparatorsDoNotCreateAnotherTrayNamespace()
    {
        using var w = new TestWorkspace();
        var equivalent = new DataPaths(w.Paths.Root + Path.DirectorySeparatorChar);
        Assert.Equal(w.Paths.LockName("tray-instance"), equivalent.LockName("tray-instance"));
    }
}
