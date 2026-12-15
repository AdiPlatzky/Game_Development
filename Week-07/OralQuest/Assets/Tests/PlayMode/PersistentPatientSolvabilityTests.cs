using System.Threading.Tasks;
using NUnit.Framework;

/// <summary>
/// Solvability: the persistent patient (bot 1) can finish every level. It reports exactly the
/// level's repetition count, the wind reaches every leaf pile, the seed puzzle ends and no
/// level soft-locks.
/// </summary>
[Category("Solvability")]
public class PersistentPatientSolvabilityTests : GameTestBase
{
    // Generous: repetitions * interval + wind flights + picking seeds. A real soft-lock never ends.
    private const float MaxSecondsForTheFiveRepetitionLevels = 120f;

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    public async Task PersistentPatient_FinishesTheLevel(int levelIndex)
    {
        LevelDefinition expected = LevelDefaults.Create()[levelIndex];
        var options = new GameRunOptions { LevelIndex = levelIndex, MaxSimulatedSeconds = MaxSecondsForTheFiveRepetitionLevels };

        GameRunResult result = await PlayAsync(options, new PersistentPatientBot(options.Seed));

        Assert.IsTrue(result.Completed, "The level did not finish (soft-lock?) after " + result.SimulatedSeconds + " s.");
        Assert.AreEqual(expected.repetitions, result.RepetitionsReported, "Reported repetitions");
        Assert.AreEqual(expected.leafPositions.Length, result.TotalLeaves, "Leaf piles in the level");
        Assert.AreEqual(result.TotalLeaves, result.LeavesCleared, "Every leaf pile must be cleared by the wind");
        Assert.IsTrue(result.LeavesClearedInOrder, "Leaf piles must be cleared in order 0, 1, 2, ...");
        Assert.AreEqual(0, result.WindFallbacks, "The wind missed a pile and the visual fallback was used");
        Assert.IsTrue(result.PuzzleOpened);
        Assert.AreEqual(0, result.HintsUsed, "Bot 1 never asks for a hint");
    }

    [Test]
    public async Task PersistentPatient_OnTheOneSeedLevels_NeverMakesASeedMistake()
    {
        foreach (int levelIndex in new[] { 0, 1 })
        {
            var options = new GameRunOptions { LevelIndex = levelIndex, MaxSimulatedSeconds = MaxSecondsForTheFiveRepetitionLevels };
            GameRunResult result = await PlayAsync(options, new PersistentPatientBot(options.Seed));
            Assert.IsTrue(result.Completed, "Level " + levelIndex);
            Assert.AreEqual(0, result.SeedMistakes, "With one packet there is nothing to get wrong (level " + levelIndex + ")");
        }
    }
}
