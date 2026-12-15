using System.Collections.Generic;

/// <summary>
/// Turns a visit plan into the extra chores that come BEFORE the wind chore.
/// The wind chore is the existing leaf clearing and always comes after the extra chores, so it is never listed.
/// The tutorial level has no extra chores. Never throws on bad input.
/// </summary>
public static class ChoreStagePlanner
{
    /// <summary>The guided first visit. It stays exactly as the tutorial was designed.</summary>
    public const int TutorialLevel = 0;

    /// <summary>
    /// The distinct chores of the plan that are not the wind chore, in order of first appearance.
    /// Chores that are null or have no id are skipped.
    /// </summary>
    public static List<ChoreDefinition> ExtraStages(VisitPlan plan)
    {
        var stages = new List<ChoreDefinition>();
        if (plan == null || plan.Chores == null || plan.Level <= TutorialLevel) return stages;

        var seen = new HashSet<string>();
        foreach (ChoreDefinition chore in plan.Chores)
        {
            if (chore == null || string.IsNullOrEmpty(chore.id)) continue;
            if (chore.id == ChoreCatalog.WindId) continue;
            if (seen.Add(chore.id)) stages.Add(chore);
        }
        return stages;
    }
}
