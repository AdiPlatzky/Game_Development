using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;

/// <summary>
/// Parameter searches that need the running game. They are [Explicit]: select them by hand in the
/// Test Runner (or by name on the command line), because they play many long games.
/// Every value is evaluated on the SAME seeds (FirstSeed .. FirstSeed + games - 1).
/// Q3 and Q4 need no scene and live in EditMode: BotSignalTests.
/// </summary>
[Category("ParameterSearch")]
public class ParameterSearchTests : GameTestBase
{
    // ---------------------------------------------------------------- Q1

    private const int Q1LevelIndex = 1;
    private const int Q1Games = 4;
    private const int Q1MinBlocks = 1;
    private const int Q1MaxBlocks = 40;
    private const float Q1TargetMinSeconds = 3f * 60f;
    private const float Q1TargetMaxSeconds = 5f * 60f;
    private const float Q1MaxSimulatedSeconds = 1500f;

    /// <summary>
    /// Q1: How many chores per visit gives a visit of about 3-5 simulated minutes for a slow patient pace?
    /// Here a "chore" is a block of leaf piles (repetitions) on level 1, played by the slow human patient.
    /// The walking yard has its own visit-length answer in YardVisitTests (see bot-feedback.md, Q1).
    /// </summary>
    [Test, Explicit("Q1: long search, run by hand."), Category("ParameterSearch")]
    public async Task Q1_RepetitionBlocksPerVisit_ForAThreeToFiveMinuteVisit()
    {
        PatientProfile profile = PatientProfile.Slow();
        var meanByBlocks = new Dictionary<int, float>();
        var allRuns = new List<GameRunResult>();

        async Task<float> MeanVisitAsync(int blocks)
        {
            if (meanByBlocks.TryGetValue(blocks, out float known)) return known;
            List<GameRunResult> runs = await PlayManyAsync(Q1Games,
                seed => new GameRunOptions
                {
                    LevelIndex = Q1LevelIndex, Seed = seed, RepetitionsOverride = blocks,
                    MaxSimulatedSeconds = Q1MaxSimulatedSeconds,
                },
                seed => new HumanPatientBot(profile, seed, ChaosPatientBot.ManualFallbackSeconds));
            allRuns.AddRange(runs);
            float mean = Mean(runs, r => r.SimulatedSeconds);
            meanByBlocks[blocks] = mean;
            return mean;
        }

        // The visit grows with the number of blocks, so both limits are found by binary search.
        int largestBelowMin = await ParameterSearch.LargestPassingAsync(Q1MinBlocks, Q1MaxBlocks,
            async blocks => await MeanVisitAsync(blocks) < Q1TargetMinSeconds);
        int largestWithinMax = await ParameterSearch.LargestPassingAsync(Q1MinBlocks, Q1MaxBlocks,
            async blocks => await MeanVisitAsync(blocks) <= Q1TargetMaxSeconds);
        int smallestInRange = largestBelowMin + 1;

        WriteReport("Q1_RepetitionBlocksPerVisit_runs.csv", allRuns);
        var summary = new List<string>();
        var blocksTried = new List<int>(meanByBlocks.Keys);
        blocksTried.Sort();
        foreach (int blocks in blocksTried)
            summary.Add(blocks + "," + CsvReport.Number(meanByBlocks[blocks]));
        CsvReport.Write("Q1_RepetitionBlocksPerVisit_summary.csv", "blocks,mean_visit_seconds", summary);
        TestContext.WriteLine($"Q1: {smallestInRange} to {largestWithinMax} repetition blocks give a 3-5 minute visit " +
                              "for the slow patient (mean simulated seconds per value are in the summary CSV).");

        Assert.GreaterOrEqual(largestWithinMax, smallestInRange,
            "No block count gives a mean visit between 3 and 5 minutes.");
        Assert.Less(largestWithinMax, Q1MaxBlocks, "The search range was too small: even the largest value fits.");
    }

    // ---------------------------------------------------------------- Q2

    private const int Q2Games = GamesPerConfiguration;
    private const int Q2Repetitions = 1;
    private static readonly int[] Q2SeedChoices = { 1, 2, 4 };
    private static readonly HintMode[] Q2HintModes = { HintMode.Immediate, HintMode.AfterMistake, HintMode.OnRequest };
    /// <summary>With hints, the only possible mistake is the first guess (AfterMistake): at most one per visit.</summary>
    private const float Q2MaxMeanMistakesWithHints = 1f;
    private const float Q2MaxMeanHintPressesWithHints = 1f;

    /// <summary>
    /// Q2: How do the number of seed choices (1, 2, 4) and the hint mode (Immediate, AfterMistake, OnRequest)
    /// change the mean number of seed mistakes for a random-guess bot (bot 1) versus a bot that uses hints
    /// (bot 2 with a perfect signal)? Target: mean mistakes small for the hint user, and no level is a dead end.
    /// </summary>
    [Test, Explicit("Q2: 3 x 3 x 2 configurations of 20 games, run by hand."), Category("ParameterSearch")]
    public async Task Q2_SeedChoicesAndHintMode_VersusSeedMistakes()
    {
        var summary = new List<string>();
        var allRuns = new List<GameRunResult>();
        var hintBotMistakes = new Dictionary<string, float>();
        var randomBotMistakes = new Dictionary<string, float>();

        foreach (int choices in Q2SeedChoices)
        {
            foreach (HintMode mode in Q2HintModes)
            {
                GameRunOptions Options(int seed) => new GameRunOptions
                {
                    LevelIndex = 3, Seed = seed, RepetitionsOverride = Q2Repetitions,
                    SeedChoicesOverride = choices, OverrideHint = true, HintOverride = mode,
                };

                List<GameRunResult> randomRuns = await PlayManyAsync(Q2Games, Options,
                    seed => new PersistentPatientBot(seed));
                List<GameRunResult> hintRuns = await PlayManyAsync(Q2Games, Options,
                    seed => new HumanPatientBot(PatientProfile.Ideal(), seed));
                allRuns.AddRange(randomRuns);
                allRuns.AddRange(hintRuns);

                string key = choices + "/" + mode;
                randomBotMistakes[key] = Mean(randomRuns, r => r.SeedMistakes);
                hintBotMistakes[key] = Mean(hintRuns, r => r.SeedMistakes);
                summary.Add(string.Join(",", choices, mode,
                    CsvReport.Number(randomBotMistakes[key]), CsvReport.Number(hintBotMistakes[key]),
                    CsvReport.Number(Mean(hintRuns, r => r.HintsUsed)),
                    CsvReport.Number(Rate(randomRuns, r => r.Completed)), CsvReport.Number(Rate(hintRuns, r => r.Completed))));

                Assert.AreEqual(1f, Rate(randomRuns, r => r.Completed), "Dead end for the random bot at " + key);
                Assert.AreEqual(1f, Rate(hintRuns, r => r.Completed), "Dead end for the hint bot at " + key);
                Assert.LessOrEqual(hintBotMistakes[key], Q2MaxMeanMistakesWithHints, "Hint bot mistakes at " + key);
                Assert.LessOrEqual(Mean(hintRuns, r => r.HintsUsed), Q2MaxMeanHintPressesWithHints, "Hint presses at " + key);
            }
        }

        WriteReport("Q2_SeedChoicesAndHintMode_runs.csv", allRuns);
        CsvReport.Write("Q2_SeedChoicesAndHintMode_summary.csv",
            "seed_choices,hint_mode,mean_mistakes_random_bot,mean_mistakes_hint_bot,mean_hints_pressed_hint_bot," +
            "completion_random_bot,completion_hint_bot", summary);

        var text = new StringBuilder("Q2 mean seed mistakes (random bot / hint bot):");
        foreach (string key in randomBotMistakes.Keys)
            text.Append($"\n  {key}: {randomBotMistakes[key]:0.00} / {hintBotMistakes[key]:0.00}");
        TestContext.WriteLine(text.ToString());

        // Hints must actually help where there is something to guess: 4 packets, hint on request.
        Assert.Greater(randomBotMistakes["4/" + HintMode.OnRequest], hintBotMistakes["4/" + HintMode.OnRequest],
            "Hints did not reduce mistakes.");
    }
}
