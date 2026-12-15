using System.Collections.Generic;

/// <summary>
/// Compares intended repetitions (attempts of the patient) with repetitions the detector counted.
/// A detection belongs to the attempt that started most recently. An attempt with no detection
/// is missed; every detection beyond the first one for an attempt (and every detection before
/// the first attempt) is double counted.
/// </summary>
public sealed class RepetitionTally
{
    private readonly List<int> detectionsPerAttempt = new List<int>();

    public int Attempts => detectionsPerAttempt.Count;
    public int Detections { get; private set; }
    public int SpuriousBeforeFirstAttempt { get; private set; }

    public int Missed
    {
        get
        {
            int missed = 0;
            foreach (int count in detectionsPerAttempt)
                if (count == 0) missed++;
            return missed;
        }
    }

    public int DoubleCounted
    {
        get
        {
            int extra = SpuriousBeforeFirstAttempt;
            foreach (int count in detectionsPerAttempt)
                if (count > 1) extra += count - 1;
            return extra;
        }
    }

    /// <summary>Share of attempts that were missed or double counted (0 when there were no attempts).</summary>
    public float WrongFraction => Attempts == 0 ? 0f : (float)(Missed + DoubleCounted) / Attempts;

    public void AttemptStarted() => detectionsPerAttempt.Add(0);

    public void Detected()
    {
        Detections++;
        if (detectionsPerAttempt.Count == 0)
            SpuriousBeforeFirstAttempt++;
        else
            detectionsPerAttempt[detectionsPerAttempt.Count - 1]++;
    }
}
