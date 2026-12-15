using System;
using UnityEngine;

/// <summary>One measurement of the face tracker.</summary>
public struct FaceSample
{
    public bool HasFace;
    public float JawOpen;
    public float MouthPucker;
}

/// <summary>What the simulated patient is doing right now.</summary>
public enum PatientPhase { Resting, Opening, Puckering }

/// <summary>
/// Produces a synthetic face signal for the exercise "open the mouth, then pucker the lips":
/// reaction delay, smooth movement, noise, fatigue, pauses and short moments without a face.
/// It has no dependency on the game; the caller feeds the samples to a RepetitionSequence.
/// The random numbers are drawn in a fixed order, so the same seed gives the same story
/// even when only one parameter (for example the noise) is changed.
/// </summary>
public sealed class SimulatedPatient
{
    private const float SecondsPerMinute = 60f;
    private const double TwoPi = 2.0 * Math.PI;

    private readonly PatientProfile profile;
    private readonly System.Random random;

    private PatientPhase phase = PatientPhase.Resting;
    private float phaseTimer;
    private float restLeft;
    private float exerciseSeconds;
    private float faceLostLeft;
    private float sampleTimer;
    private float attemptFactor = 1f;
    private FaceSample held;

    public SimulatedPatient(PatientProfile profile, int randomSeed)
    {
        this.profile = profile ?? throw new ArgumentNullException(nameof(profile));
        random = new System.Random(randomSeed);
        restLeft = DrawReaction();
        sampleTimer = profile.TrackerSampleSeconds;
        held = new FaceSample { HasFace = true, JawOpen = profile.RestJaw, MouthPucker = profile.RestPucker };
    }

    /// <summary>Raised when the patient starts a new repetition (an intended repetition).</summary>
    public event Action AttemptStarted;

    public int AttemptsStarted { get; private set; }
    public PatientPhase Phase => phase;
    public bool FaceIsLost => faceLostLeft > 0f;

    /// <summary>The factor (0..1) that fatigue puts on the movement amplitude right now.</summary>
    public float FatigueFactor =>
        Mathf.Max(profile.FatigueFloor, 1f - profile.FatiguePerMinute * exerciseSeconds / SecondsPerMinute);

    /// <summary>
    /// Advances the patient by dt seconds and returns the sample the face tracker would hold now.
    /// A new repetition is only started while wantsToExercise is true.
    /// </summary>
    public FaceSample Step(float dt, bool wantsToExercise)
    {
        exerciseSeconds += dt;

        double lostRoll = random.NextDouble();
        if (faceLostLeft > 0f)
            faceLostLeft -= dt;
        else if (lostRoll < profile.FaceLostPerSecond * dt)
            faceLostLeft = profile.FaceLostSeconds;

        AdvancePhase(dt, wantsToExercise);

        sampleTimer += dt;
        if (sampleTimer >= profile.TrackerSampleSeconds)
        {
            sampleTimer -= profile.TrackerSampleSeconds;
            held = Measure();
        }
        return held;
    }

    private void AdvancePhase(float dt, bool wantsToExercise)
    {
        switch (phase)
        {
            case PatientPhase.Resting:
                restLeft -= dt;
                if (restLeft <= 0f && wantsToExercise)
                {
                    AttemptsStarted++;
                    attemptFactor = FatigueFactor;
                    phase = PatientPhase.Opening;
                    phaseTimer = 0f;
                    AttemptStarted?.Invoke();
                }
                break;
            case PatientPhase.Opening:
                phaseTimer += dt;
                if (phaseTimer >= profile.RampSeconds + profile.OpenHoldSeconds)
                {
                    phase = PatientPhase.Puckering;
                    phaseTimer = 0f;
                }
                break;
            case PatientPhase.Puckering:
                phaseTimer += dt;
                if (phaseTimer >= profile.RampSeconds + profile.PuckerHoldSeconds)
                {
                    phase = PatientPhase.Resting;
                    restLeft = DrawRest();
                }
                break;
        }
    }

    private FaceSample Measure()
    {
        // Always draw the noise, so that the random stream does not depend on sigma.
        float jawNoise = Gaussian() * profile.NoiseSigma;
        float puckerNoise = Gaussian() * profile.NoiseSigma;

        if (faceLostLeft > 0f)
            return new FaceSample { HasFace = false, JawOpen = 0f, MouthPucker = 0f };

        float jaw = profile.RestJaw;
        float pucker = profile.RestPucker;
        float ramp = profile.RampSeconds > 0f ? Mathf.SmoothStep(0f, 1f, phaseTimer / profile.RampSeconds) : 1f;
        float openPeak = Mathf.Lerp(profile.RestJaw, profile.PeakJawOpen, attemptFactor);
        float puckerPeak = Mathf.Lerp(profile.RestPucker, profile.PeakPucker, attemptFactor);

        if (phase == PatientPhase.Opening)
        {
            jaw = Mathf.Lerp(profile.RestJaw, openPeak, ramp);
        }
        else if (phase == PatientPhase.Puckering)
        {
            jaw = Mathf.Lerp(openPeak, profile.RestJaw, ramp);
            pucker = Mathf.Lerp(profile.RestPucker, puckerPeak, ramp);
        }

        return new FaceSample
        {
            HasFace = true,
            JawOpen = Mathf.Clamp01(jaw + jawNoise),
            MouthPucker = Mathf.Clamp01(pucker + puckerNoise),
        };
    }

    private float DrawReaction()
    {
        float jitter = ((float)random.NextDouble() * 2f - 1f) * profile.ReactionJitterSeconds;
        return Mathf.Max(0f, profile.ReactionDelaySeconds + jitter);
    }

    private float DrawRest()
    {
        float reaction = DrawReaction();
        double pauseRoll = random.NextDouble();
        float pause = pauseRoll < profile.PauseChance ? profile.PauseSeconds : 0f;
        return profile.SecondsBetweenRepetitions + reaction + pause;
    }

    /// <summary>Standard normal number (Box-Muller).</summary>
    private float Gaussian()
    {
        double u1 = 1.0 - random.NextDouble();
        double u2 = random.NextDouble();
        return (float)(Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(TwoPi * u2));
    }
}
