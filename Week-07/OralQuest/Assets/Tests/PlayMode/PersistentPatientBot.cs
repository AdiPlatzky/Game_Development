/// <summary>
/// Bot 1, the simple one ("the persistent patient"): perfect rhythm, one repetition every fixed
/// interval, then random seed packets. It uses only the buttons a human uses:
/// OralMovementDetector.ReportManualRepetition (the "done" button) and SeedPuzzle.Choose.
/// It never asks for a hint and never looks at which packet is correct.
/// </summary>
public sealed class PersistentPatientBot : IPlayerBot
{
    public const float DefaultSecondsBetweenRepetitions = 4f;
    public const float SecondsBetweenPicks = 1f;

    private readonly float secondsBetweenRepetitions;
    private readonly System.Random random;
    private float repetitionTimer;
    private float pickTimer;
    private int repetitionsSent;

    public PersistentPatientBot(int seed, float secondsBetweenRepetitions = DefaultSecondsBetweenRepetitions)
    {
        random = new System.Random(seed);
        this.secondsBetweenRepetitions = secondsBetweenRepetitions;
    }

    public string Name => "PersistentPatient";
    public RepetitionTally Tally => null;
    public int RepetitionsSent => repetitionsSent;

    public void Tick(GameSession session, float deltaSeconds)
    {
        if (!session.Started) return;

        if (repetitionsSent < session.Level.repetitions)
        {
            repetitionTimer += deltaSeconds;
            if (repetitionTimer >= secondsBetweenRepetitions)
            {
                repetitionTimer -= secondsBetweenRepetitions;
                repetitionsSent++;
                session.Detector.ReportManualRepetition();
            }
            return;
        }

        if (!session.Puzzle.IsAvailable) return;
        pickTimer += deltaSeconds;
        if (pickTimer >= SecondsBetweenPicks)
        {
            pickTimer = 0f;
            session.Puzzle.Choose(random.Next(session.Puzzle.Choices.Options.Count));
        }
    }
}
