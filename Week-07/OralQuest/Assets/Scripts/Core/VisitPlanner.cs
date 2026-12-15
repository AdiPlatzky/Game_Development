using System;
using System.Collections.Generic;

/// <summary>
/// Chooses the chores of a visit. The therapist's list wins over the level defaults.
/// Never throws on bad input.
/// </summary>
public class VisitPlanner
{
    public const int DefaultChoresPerVisit = 3;
    public const int MinChoresPerVisit = 1;

    /// <summary>
    /// Default chores by level (cycled when a visit needs more chores than the list holds).
    /// Level 0 has only the wind chore, repeated to fill the visit.
    /// Level 3 introduces the bee and, to keep a visit at three chores, rests the sun.
    /// </summary>
    private static readonly string[][] DefaultsByLevel =
    {
        new[] { ChoreCatalog.WindId },
        new[] { ChoreCatalog.WindId, ChoreCatalog.SunId },
        new[] { ChoreCatalog.WindId, ChoreCatalog.SunId, ChoreCatalog.ChicksId },
        new[] { ChoreCatalog.WindId, ChoreCatalog.ChicksId, ChoreCatalog.BeeId },
    };

    private readonly List<ChoreDefinition> catalog;
    private int choresPerVisit = DefaultChoresPerVisit;

    /// <summary>Number of chores in every visit. At least MinChoresPerVisit.</summary>
    public int ChoresPerVisit
    {
        get => choresPerVisit;
        set => choresPerVisit = Math.Max(MinChoresPerVisit, value);
    }

    public VisitPlanner(List<ChoreDefinition> catalog = null)
    {
        this.catalog = catalog != null && catalog.Count > 0 ? catalog : ChoreCatalog.Create();
    }

    /// <summary>Plans a visit. The level is clamped to the known levels.</summary>
    public VisitPlan Plan(int level, IList<string> therapistChoreIds = null)
    {
        int safeLevel = Math.Max(0, Math.Min(DefaultsByLevel.Length - 1, level));

        List<ChoreDefinition> pool = ResolveIds(therapistChoreIds);
        if (pool.Count == 0) pool = ResolveIds(DefaultsByLevel[safeLevel]);

        var chores = new List<ChoreDefinition>(choresPerVisit);
        for (int i = 0; i < choresPerVisit; i++)
        {
            chores.Add(pool[i % pool.Count]);
        }
        return new VisitPlan(safeLevel, chores);
    }

    private List<ChoreDefinition> ResolveIds(IList<string> ids)
    {
        var result = new List<ChoreDefinition>();
        if (ids == null) return result;
        foreach (string id in ids)
        {
            ChoreDefinition chore = ChoreCatalog.Find(catalog, id);
            if (chore != null) result.Add(chore);
        }
        return result;
    }
}
