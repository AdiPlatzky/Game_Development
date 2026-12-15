using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Q5, soft-lock fuzz: random pauses, lost face, button mashing (several manual reports in one frame),
/// packets pressed at random (also invalid ones), hints at random times, and a level restart in the
/// middle of a visit. Whatever the player does, the level must eventually complete.
/// The quick version runs with the normal tests; the extended version is [Explicit].
/// </summary>
[Category("Fuzz")]
public class SoftLockFuzzTests : GameTestBase
{
    private const int LevelCount = 4;
    private const int QuickSeedsPerLevel = 5;
    private const int ExtendedSeedsPerLevel = 50;
    private const float MinRestartSeconds = 5f;
    private const float MaxRestartSeconds = 40f;
    private const float MaxSimulatedSeconds = 900f;
    private const int SecondVisitSeedOffset = 1000;
    private const int RestartRandomMultiplier = 31;

    /// <summary>Q5: Does the level always eventually complete under random pauses, face lost, repeated reports and restarts?</summary>
    [Test]
    public async Task Q5_ChaoticPlayer_AlwaysEventuallyCompletes()
    {
        await RunFuzz(QuickSeedsPerLevel, "Q5_SoftLockFuzz_quick.csv");
    }

    /// <summary>Q5, long version: the same fuzz with many more seeds.</summary>
    [Test, Explicit("Q5 extended fuzz: many games, run by hand.")]
    public async Task Q5_ChaoticPlayer_AlwaysEventuallyCompletes_Extended()
    {
        await RunFuzz(ExtendedSeedsPerLevel, "Q5_SoftLockFuzz_extended.csv");
    }

    private async Task RunFuzz(int seedsPerLevel, string reportName)
    {
        var finishedVisits = new List<GameRunResult>();
        for (int level = 0; level < LevelCount; level++)
        {
            LevelDefinition expected = LevelDefaults.Create()[level];
            for (int i = 0; i < seedsPerLevel; i++)
            {
                int seed = FirstSeed + i;
                var random = new System.Random(seed * RestartRandomMultiplier + level);
                float restartAfter = MinRestartSeconds + (float)random.NextDouble() * (MaxRestartSeconds - MinRestartSeconds);

                // First visit: the player leaves part-way (the "play again" button reloads the scene).
                await PlayAsync(new GameRunOptions
                {
                    LevelIndex = level, Seed = seed, StopAfterSimulatedSeconds = restartAfter,
                    MaxSimulatedSeconds = MaxSimulatedSeconds,
                }, new ChaosPatientBot(seed));
                Assert.AreEqual(0, Object.FindObjectsByType<WindMover>(FindObjectsInactive.Include).Length,
                    "A restart left wind objects behind (level " + level + ", seed " + seed + ")");

                // Second visit on a fresh game must still finish.
                int secondSeed = seed + SecondVisitSeedOffset;
                GameRunResult second = await PlayAsync(new GameRunOptions
                {
                    LevelIndex = level, Seed = secondSeed, MaxSimulatedSeconds = MaxSimulatedSeconds,
                }, new ChaosPatientBot(secondSeed));
                finishedVisits.Add(second);

                string where = " (level " + level + ", seed " + secondSeed + ")";
                Assert.IsTrue(second.Completed, "Soft-lock: the level never finished" + where);
                Assert.AreEqual(expected.leafPositions.Length, second.LeavesCleared, "Leaf piles cleared" + where);
                Assert.IsTrue(second.LeavesClearedInOrder, "Leaf piles cleared out of order" + where);
                Assert.AreEqual(0, second.WindFallbacks, "The wind missed a pile" + where);
                Assert.GreaterOrEqual(second.RepetitionsReported, expected.repetitions, "Reported repetitions" + where);
            }
        }
        WriteReport(reportName, finishedVisits);
    }
}
