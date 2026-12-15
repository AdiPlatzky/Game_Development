using System;

/// <summary>
/// The behaviour of a simulated patient. All times are in simulated seconds and all signal
/// values are on the same 0..1 scale as the face tracker output.
/// </summary>
[Serializable]
public sealed class PatientProfile
{
    // Rhythm.
    public float SecondsBetweenRepetitions = 5f;
    public float ReactionDelaySeconds = 0.5f;
    public float ReactionJitterSeconds = 0.2f;
    public float PauseChance = 0.15f;
    public float PauseSeconds = 4f;

    // One gesture: ramp up, hold, then the same for the second stage.
    public float RampSeconds = 0.3f;
    public float OpenHoldSeconds = 0.8f;
    public float PuckerHoldSeconds = 0.8f;

    // Signal.
    public float PeakJawOpen = 0.9f;
    public float PeakPucker = 0.95f;
    public float RestJaw = 0.1f;
    public float RestPucker = 0.1f;
    public float NoiseSigma = 0.04f;
    public float TrackerSampleSeconds = 0.15f;

    // Fatigue: the amplitude factor falls by FatiguePerMinute per minute of exercising,
    // but never below FatigueFloor.
    public float FatiguePerMinute = 0.1f;
    public float FatigueFloor = 0.85f;

    // Face lost: the tracker briefly loses the face.
    public float FaceLostPerSecond = 0.01f;
    public float FaceLostSeconds = 0.6f;

    // Behaviour in the seed puzzle.
    public bool UsesHints = true;

    public PatientProfile Clone() => (PatientProfile)MemberwiseClone();

    /// <summary>A typical patient: a little noise, a little fatigue, rare pauses and face losses.</summary>
    public static PatientProfile Typical() => new PatientProfile();

    /// <summary>A slow patient: long rests, more pauses, a little more fatigue.</summary>
    public static PatientProfile Slow()
    {
        PatientProfile profile = new PatientProfile();
        profile.SecondsBetweenRepetitions = 10f;
        profile.ReactionDelaySeconds = 1f;
        profile.ReactionJitterSeconds = 0.4f;
        profile.PauseChance = 0.25f;
        profile.PauseSeconds = 6f;
        profile.FatiguePerMinute = 0.05f;
        return profile;
    }

    /// <summary>A perfect signal: no noise, no fatigue, no pauses, no lost face.</summary>
    public static PatientProfile Ideal()
    {
        PatientProfile profile = new PatientProfile();
        profile.ReactionJitterSeconds = 0f;
        profile.PauseChance = 0f;
        profile.NoiseSigma = 0f;
        profile.FatiguePerMinute = 0f;
        profile.FatigueFloor = 1f;
        profile.FaceLostPerSecond = 0f;
        return profile;
    }
}
