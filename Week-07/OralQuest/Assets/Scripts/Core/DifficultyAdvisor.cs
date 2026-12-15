using System;
using System.Collections.Generic;

/// <summary>What happened in one visit. Speed and movement size are deliberately not recorded.</summary>
[Serializable]
public struct VisitRecord
{
    public int helpPresses;
    public int wrongChoices;
}

/// <summary>The advice shown at the end of a visit.</summary>
public enum DifficultyAdvice { Keep, EaseDown, OfferHarder }

/// <summary>
/// The dynamic difficulty rule from the design document. It looks only at help presses and
/// wrong choices in the latest visits, never at how fast or how far the player moves.
/// </summary>
public static class DifficultyAdvisor
{
    /// <summary>Visits examined for the "ease down" rule.</summary>
    public const int EaseWindow = 3;
    /// <summary>How many of those visits must be struggling.</summary>
    public const int EaseVisitsNeeded = 2;
    /// <summary>Wrong choices in one visit that count as struggling.</summary>
    public const int StruggleLimit = 2;
    /// <summary>
    /// Help presses in one visit that count as struggling. The hint can be asked for only once
    /// per visit, so one press is the most a visit can ever show.
    /// </summary>
    public const int HelpLimit = 1;
    /// <summary>Calm visits in a row before a harder level is offered.</summary>
    public const int HarderWindow = 5;

    public static DifficultyAdvice Advise(IReadOnlyList<VisitRecord> visits)
    {
        if (visits == null) return DifficultyAdvice.Keep;

        if (visits.Count >= EaseWindow)
        {
            int struggling = 0;
            for (int i = visits.Count - EaseWindow; i < visits.Count; i++)
                if (visits[i].helpPresses >= HelpLimit || visits[i].wrongChoices >= StruggleLimit)
                    struggling++;
            if (struggling >= EaseVisitsNeeded) return DifficultyAdvice.EaseDown;
        }

        if (visits.Count >= HarderWindow)
        {
            bool allCalm = true;
            for (int i = visits.Count - HarderWindow; i < visits.Count; i++)
                if (visits[i].helpPresses > 0 || visits[i].wrongChoices > 0) allCalm = false;
            if (allCalm) return DifficultyAdvice.OfferHarder;
        }

        return DifficultyAdvice.Keep;
    }
}
