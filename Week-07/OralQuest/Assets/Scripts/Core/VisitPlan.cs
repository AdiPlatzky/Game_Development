using System.Collections.Generic;

/// <summary>The ordered chores of one visit.</summary>
public class VisitPlan
{
    public int Level { get; }
    public IReadOnlyList<ChoreDefinition> Chores { get; }

    public VisitPlan(int level, IReadOnlyList<ChoreDefinition> chores)
    {
        Level = level;
        Chores = chores ?? new List<ChoreDefinition>();
    }
}
