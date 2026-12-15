using System;

/// <summary>The outcome of feeding a simulated patient into the real RepetitionSequence.</summary>
public sealed class SignalRunResult
{
    public int Attempts;
    public int Detected;
    public int Missed;
    public int DoubleCounted;
    public float SimulatedSeconds;

    public float WrongFraction => Attempts == 0 ? 0f : (float)(Missed + DoubleCounted) / Attempts;
}

/// <summary>
/// Runs a simulated patient against the real RepetitionSequence without any scene or game objects.
/// It is the pure-signal counterpart of the PlayMode human bot.
/// </summary>
public static class SignalSimulation
{
    /// <summary>The frame length the PlayMode tests use (Time.captureDeltaTime).</summary>
    public const float FrameSeconds = 1f / 20f;
    /// <summary>Extra time after the last attempt, to catch late or duplicate detections.</summary>
    public const float SettleSeconds = 1f;
    /// <summary>Upper bound per attempt, so a broken patient cannot loop forever.</summary>
    public const float MaxSecondsPerAttempt = 120f;

    public static SignalRunResult Run(PatientProfile profile, RepetitionThresholds thresholds, int attempts, int seed)
    {
        if (attempts < 1) throw new ArgumentOutOfRangeException(nameof(attempts));

        var patient = new SimulatedPatient(profile, seed);
        var sequence = new RepetitionSequence(thresholds);
        var tally = new RepetitionTally();
        patient.AttemptStarted += tally.AttemptStarted;

        float elapsed = 0f;
        float settle = 0f;
        float limit = attempts * MaxSecondsPerAttempt;
        while (elapsed < limit)
        {
            bool wants = patient.AttemptsStarted < attempts;
            FaceSample sample = patient.Step(FrameSeconds, wants);
            if (sequence.Feed(sample.HasFace, sample.JawOpen, sample.MouthPucker))
                tally.Detected();
            elapsed += FrameSeconds;

            if (!wants && patient.Phase == PatientPhase.Resting)
            {
                settle += FrameSeconds;
                if (settle >= SettleSeconds) break;
            }
        }

        return new SignalRunResult
        {
            Attempts = tally.Attempts,
            Detected = tally.Detections,
            Missed = tally.Missed,
            DoubleCounted = tally.DoubleCounted,
            SimulatedSeconds = elapsed,
        };
    }
}
