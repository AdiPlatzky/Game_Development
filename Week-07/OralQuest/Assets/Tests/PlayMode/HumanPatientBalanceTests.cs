using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;

/// <summary>
/// Balance tests with bot 2 (the human patient). Each test plays GamesPerConfiguration seeded games
/// of one level, writes every run to BalanceReports/Balance_TypicalPatient_Level{n}.csv (project root,
/// outside Assets) and checks the means against the documented target ranges below.
/// There is no winning or losing, so the metrics are: visit length, missed and double counted
/// repetitions, seed mistakes, hints used and completion (no soft-lock).
/// </summary>
[Category("Balance")]
public class HumanPatientBalanceTests : GameTestBase
{
    // Target ranges (documented design intent, tune them with the therapist).
    /// <summary>One chore of 3-5 repetitions should take roughly 20 s to 2 min at a typical pace.</summary>
    public const float MinMeanVisitSeconds = 20f;
    public const float MaxMeanVisitSeconds = 120f;
    /// <summary>At most 15% of intended repetitions may be missed or double counted for a typical patient.</summary>
    public const float MaxMeanWrongFraction = 0.15f;
    /// <summary>A patient who uses the hints should make about one seed mistake or fewer per visit.</summary>
    public const float MaxMeanSeedMistakes = 1f;
    /// <summary>The hint button is a help, not a requirement: at most one press per visit.</summary>
    public const float MaxMeanHintsUsed = 1f;
    /// <summary>Every game must finish: no soft-lock.</summary>
    public const float RequiredCompletionRate = 1f;

    private const float MaxSimulatedSeconds = 600f;

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    public async Task TypicalPatient_MetricsAreInsideTheTargetRanges(int levelIndex)
    {
        PatientProfile profile = PatientProfile.Typical();
        List<GameRunResult> results = await PlayManyAsync(GamesPerConfiguration,
            seed => new GameRunOptions { LevelIndex = levelIndex, Seed = seed, MaxSimulatedSeconds = MaxSimulatedSeconds },
            seed => new HumanPatientBot(profile, seed));

        WriteReport("Balance_TypicalPatient_Level" + levelIndex + ".csv", results);

        float completion = Rate(results, r => r.Completed);
        float visit = Mean(results, r => r.SimulatedSeconds);
        float wrong = Mean(results, r => r.WrongFraction);
        float mistakes = Mean(results, r => r.SeedMistakes);
        float hints = Mean(results, r => r.HintsUsed);
        TestContext.WriteLine($"level {levelIndex}: completion {completion:0.00}, visit {visit:0.0} s, " +
                              $"wrong repetitions {wrong:0.000}, seed mistakes {mistakes:0.00}, hints {hints:0.00}");

        Assert.GreaterOrEqual(completion, RequiredCompletionRate, "Some games did not finish (soft-lock?)");
        Assert.That(visit, Is.InRange(MinMeanVisitSeconds, MaxMeanVisitSeconds), "Mean visit length (s)");
        Assert.LessOrEqual(wrong, MaxMeanWrongFraction, "Mean share of missed or double counted repetitions");
        Assert.LessOrEqual(mistakes, MaxMeanSeedMistakes, "Mean seed mistakes");
        Assert.LessOrEqual(hints, MaxMeanHintsUsed, "Mean hints used");
    }
}
