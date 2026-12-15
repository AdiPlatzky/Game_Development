using System.Threading.Tasks;
using NUnit.Framework;

/// <summary>
/// Smoke test: a player who does nothing must not crash the game and must not finish the level.
/// It fails if the level completes by itself, if leaf piles disappear without a repetition,
/// or if the seed picker opens without leaves being cleared.
/// </summary>
[Category("Smoke")]
public class PersistentPatientSmokeTests : GameTestBase
{
    private const float IdleSeconds = 60f;

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    public async Task IdlePlayer_DoesNotCrashAndDoesNotCompleteTheLevel(int levelIndex)
    {
        var options = new GameRunOptions { LevelIndex = levelIndex, StopAfterSimulatedSeconds = IdleSeconds };

        GameRunResult result = await PlayAsync(options, new IdleBot());

        Assert.GreaterOrEqual(result.SimulatedSeconds, IdleSeconds, "The idle game did not run for the whole time.");
        Assert.Greater(result.TotalLeaves, 0, "The level has no leaf piles.");
        Assert.IsFalse(result.Completed, "An idle player must not complete the level.");
        Assert.IsFalse(result.PuzzleOpened, "The seed picker must not open before the leaves are cleared.");
        Assert.AreEqual(0, result.RepetitionsReported);
        Assert.AreEqual(0, result.LeavesCleared, "A leaf pile disappeared without any repetition.");
        Assert.AreEqual(0, result.SeedMistakes);
    }
}
