/// <summary>The numbers of one simulated game (one row in the balance CSV).</summary>
public sealed class GameRunResult
{
    public const string CsvHeader =
        "bot,level,seed,completed,simulated_seconds,seconds_to_leaves_cleared,repetitions_reported," +
        "leaves_cleared,total_leaves,attempts,missed,double_counted,seed_mistakes,hints_used,wind_fallbacks";

    public string Bot;
    public int Level;
    public int Seed;
    /// <summary>True when the seed puzzle was solved, which is the end of the visit.</summary>
    public bool Completed;
    public float SimulatedSeconds;
    public float SecondsToLeavesCleared;
    public int RepetitionsReported;
    public int LeavesCleared;
    public int TotalLeaves;
    /// <summary>True when the LeafCleared events arrived with the order numbers 0, 1, 2, ... without gaps.</summary>
    public bool LeavesClearedInOrder;
    /// <summary>True when the seed picker was offered to the player.</summary>
    public bool PuzzleOpened;
    /// <summary>Intended repetitions (only bots with a signal know this; otherwise equal to the reports sent).</summary>
    public int Attempts;
    public int MissedRepetitions;
    public int DoubleCountedRepetitions;
    public int SeedMistakes;
    public int HintsUsed;
    /// <summary>Times the wind animation failed and the game used its visual fallback.</summary>
    public int WindFallbacks;

    public float WrongFraction => Attempts == 0 ? 0f : (float)(MissedRepetitions + DoubleCountedRepetitions) / Attempts;

    public string ToCsvRow()
    {
        return string.Join(",", Bot, Level, Seed, CsvReport.Flag(Completed),
            CsvReport.Number(SimulatedSeconds), CsvReport.Number(SecondsToLeavesCleared),
            RepetitionsReported, LeavesCleared, TotalLeaves, Attempts, MissedRepetitions,
            DoubleCountedRepetitions, SeedMistakes, HintsUsed, WindFallbacks);
    }
}
