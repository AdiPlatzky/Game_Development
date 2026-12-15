/// <summary>What one simulated game looks like. Overrides are applied to a COPY of the level data.</summary>
public sealed class GameRunOptions
{
    public const float DefaultMaxSimulatedSeconds = 600f;

    /// <summary>Index of the level in the catalog (0 = tutorial, 1..3 = the difficulty levels).</summary>
    public int LevelIndex;
    /// <summary>Seed for UnityEngine.Random, for the seed packet order and for the bots. Must not be 0.</summary>
    public int Seed = 1;
    /// <summary>0 keeps the level's repetition count; otherwise the level gets this many leaf piles in a row.</summary>
    public int RepetitionsOverride;
    /// <summary>0 keeps the level's number of seed choices.</summary>
    public int SeedChoicesOverride;
    public bool OverrideHint;
    public HintMode HintOverride;
    /// <summary>The run ends (completed or not) when this much simulated time has passed.</summary>
    public float MaxSimulatedSeconds = DefaultMaxSimulatedSeconds;
    /// <summary>When above 0, the run stops after this much simulated time even if the game is not finished.</summary>
    public float StopAfterSimulatedSeconds;
}
