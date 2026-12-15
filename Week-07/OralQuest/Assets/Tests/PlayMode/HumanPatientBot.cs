using System.Collections.Generic;

/// <summary>
/// Bot 2, the sophisticated one ("the human patient"). A SimulatedPatient produces a synthetic
/// jaw-open / pucker signal (reaction delay, noise, fatigue, pauses, lost face). The signal goes
/// into the REAL RepetitionSequence with the default RepetitionThresholds, exactly like
/// OralMovementDetector.Update does with the camera values. A detected repetition is delivered
/// through the public entry point OralMovementDetector.ReportManualRepetition().
/// In the seed puzzle the patient asks for a hint when the level offers one on request, follows
/// a visible hint (like looking at the highlighted packet) and otherwise never repeats a packet
/// that was already wrong. With manualFallbackSeconds above 0 the patient presses the manual
/// "done" button when the camera has not counted anything for that long.
/// </summary>
public sealed class HumanPatientBot : IPlayerBot
{
    public const float SecondsBetweenChoices = 1f;

    private readonly PatientProfile profile;
    private readonly SimulatedPatient patient;
    private readonly RepetitionSequence sequence = new RepetitionSequence(new RepetitionThresholds());
    private readonly RepetitionTally tally = new RepetitionTally();
    private readonly System.Random random;
    private readonly HashSet<int> wrongIndexes = new HashSet<int>();
    private readonly float manualFallbackSeconds;
    private float secondsWithoutProgress;
    private float choiceTimer;

    public HumanPatientBot(PatientProfile profile, int seed, float manualFallbackSeconds = 0f)
    {
        this.profile = profile;
        this.manualFallbackSeconds = manualFallbackSeconds;
        patient = new SimulatedPatient(profile, seed);
        patient.AttemptStarted += tally.AttemptStarted;
        random = new System.Random(seed);
    }

    public string Name => "HumanPatient";
    public RepetitionTally Tally => tally;

    public void Tick(GameSession session, float deltaSeconds)
    {
        if (!session.Started) return;

        if (session.RepetitionsReported < session.Level.repetitions)
            Exercise(session, deltaSeconds);
        else
            ChooseSeed(session, deltaSeconds);
    }

    private void Exercise(GameSession session, float deltaSeconds)
    {
        FaceSample sample = patient.Step(deltaSeconds, true);
        if (sequence.Feed(sample.HasFace, sample.JawOpen, sample.MouthPucker))
        {
            tally.Detected();
            secondsWithoutProgress = 0f;
            session.Detector.ReportManualRepetition();
            return;
        }

        secondsWithoutProgress += deltaSeconds;
        if (manualFallbackSeconds > 0f && secondsWithoutProgress >= manualFallbackSeconds)
        {
            secondsWithoutProgress = 0f;
            session.Detector.ReportManualRepetition();
        }
    }

    private void ChooseSeed(GameSession session, float deltaSeconds)
    {
        SeedPuzzle puzzle = session.Puzzle;
        if (!puzzle.IsAvailable) return;

        choiceTimer += deltaSeconds;
        if (choiceTimer < SecondsBetweenChoices + profile.ReactionDelaySeconds) return;
        choiceTimer = 0f;

        if (profile.UsesHints && session.Level.hint == HintMode.OnRequest && !puzzle.HintVisible)
        {
            puzzle.RequestHint();
            return;
        }

        int pick = profile.UsesHints && puzzle.HintVisible
            ? puzzle.Choices.CorrectIndex
            : PickUntriedIndex(puzzle.Choices.Options.Count);
        int wrongBefore = puzzle.WrongChoices;
        puzzle.Choose(pick);
        if (puzzle.WrongChoices > wrongBefore)
            wrongIndexes.Add(pick);
    }

    private int PickUntriedIndex(int count)
    {
        var candidates = new List<int>(count);
        for (int i = 0; i < count; i++)
            if (!wrongIndexes.Contains(i)) candidates.Add(i);
        if (candidates.Count == 0)
            return random.Next(count);
        return candidates[random.Next(candidates.Count)];
    }
}
