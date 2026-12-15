/// <summary>
/// A fuzzing player for the soft-lock test: a HumanPatientBot with a bad signal that also
/// mashes the "done" button (several presses in one frame), presses packets at random (also
/// invalid ones) and asks for hints at random times. Only public entry points are used.
/// </summary>
public sealed class ChaosPatientBot : IPlayerBot
{
    private const float MashPerSecond = 0.05f;
    private const int MaxPressesPerMash = 3;
    private const float RandomChoicePerSecond = 0.2f;
    private const int InvalidIndexReach = 4;
    private const float HintPerSecond = 0.1f;
    /// <summary>The chaotic patient falls back to the manual button after this long without progress.</summary>
    public const float ManualFallbackSeconds = 45f;

    private readonly HumanPatientBot human;
    private readonly System.Random random;

    public ChaosPatientBot(int seed)
    {
        human = new HumanPatientBot(ChaoticProfile(), seed, ManualFallbackSeconds);
        random = new System.Random(seed * 7919 + 13);
    }

    public string Name => "ChaosPatient";
    public RepetitionTally Tally => human.Tally;

    public static PatientProfile ChaoticProfile()
    {
        PatientProfile profile = PatientProfile.Typical();
        profile.PauseChance = 0.5f;
        profile.PauseSeconds = 8f;
        profile.NoiseSigma = 0.08f;
        profile.FaceLostPerSecond = 0.15f;
        profile.FaceLostSeconds = 1f;
        profile.FatiguePerMinute = 0.3f;
        profile.FatigueFloor = 0.6f;
        return profile;
    }

    public void Tick(GameSession session, float deltaSeconds)
    {
        human.Tick(session, deltaSeconds);
        if (!session.Started) return;

        if (random.NextDouble() < MashPerSecond * deltaSeconds)
        {
            int presses = 1 + random.Next(MaxPressesPerMash);
            for (int i = 0; i < presses; i++)
                session.Detector.ReportManualRepetition();
        }

        if (random.NextDouble() < RandomChoicePerSecond * deltaSeconds)
        {
            int options = session.Puzzle.Choices != null ? session.Puzzle.Choices.Options.Count : 1;
            session.Puzzle.Choose(random.Next(-1, options + InvalidIndexReach));
        }

        if (random.NextDouble() < HintPerSecond * deltaSeconds)
            session.Puzzle.RequestHint();
    }
}
