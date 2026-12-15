using System.Collections.Generic;
using NUnit.Framework;

public class VisitPlannerTests
{
    private VisitPlanner planner;

    [SetUp]
    public void CreatePlanner() => planner = new VisitPlanner();

    private static List<string> Ids(VisitPlan plan)
    {
        var ids = new List<string>();
        foreach (ChoreDefinition chore in plan.Chores) ids.Add(chore.id);
        return ids;
    }

    [Test]
    public void DefaultChoresPerVisit_IsThree()
    {
        Assert.AreEqual(3, planner.ChoresPerVisit);
        for (int level = 0; level <= 3; level++)
        {
            Assert.AreEqual(3, planner.Plan(level).Chores.Count, "level " + level);
        }
    }

    [Test]
    public void Level0_OnlyWind_RepeatedToFillTheVisit()
    {
        CollectionAssert.AreEqual(new[] { "wind", "wind", "wind" }, Ids(planner.Plan(0)));
    }

    [Test]
    public void Level1_AddsSun()
    {
        CollectionAssert.AreEqual(new[] { "wind", "sun", "wind" }, Ids(planner.Plan(1)));
    }

    [Test]
    public void Level2_AddsChicks()
    {
        CollectionAssert.AreEqual(new[] { "wind", "sun", "chicks" }, Ids(planner.Plan(2)));
    }

    [Test]
    public void Level3_ContainsTheBee()
    {
        CollectionAssert.Contains(Ids(planner.Plan(3)), "bee");
    }

    [Test]
    public void LevelOutOfRange_IsClamped()
    {
        Assert.AreEqual(0, planner.Plan(-5).Level);
        Assert.AreEqual(3, planner.Plan(99).Level);
        CollectionAssert.AreEqual(Ids(planner.Plan(3)), Ids(planner.Plan(99)));
    }

    [Test]
    public void TherapistList_OverridesLevelDefaults()
    {
        var plan = planner.Plan(0, new List<string> { "bee", "chicks", "sun" });
        CollectionAssert.AreEqual(new[] { "bee", "chicks", "sun" }, Ids(plan));
    }

    [Test]
    public void TherapistList_UnknownIdsAreIgnored()
    {
        var plan = planner.Plan(0, new List<string> { "nope", "sun", null, "", "bee" });
        CollectionAssert.AreEqual(new[] { "sun", "bee", "sun" }, Ids(plan));
    }

    [Test]
    public void TherapistList_TooShort_IsFilledByRepeating()
    {
        CollectionAssert.AreEqual(new[] { "bee", "bee", "bee" }, Ids(planner.Plan(0, new List<string> { "bee" })));
    }

    [Test]
    public void TherapistList_TooLong_IsCutToChoresPerVisit()
    {
        var plan = planner.Plan(0, new List<string> { "sun", "bee", "chicks", "wind" });
        CollectionAssert.AreEqual(new[] { "sun", "bee", "chicks" }, Ids(plan));
    }

    [Test]
    public void EmptyNullOrAllInvalidList_FallsBackToDefaults()
    {
        var expected = Ids(planner.Plan(1));
        CollectionAssert.AreEqual(expected, Ids(planner.Plan(1, new List<string>())));
        CollectionAssert.AreEqual(expected, Ids(planner.Plan(1, null)));
        CollectionAssert.AreEqual(expected, Ids(planner.Plan(1, new List<string> { "x", "y" })));
    }

    [Test]
    public void ChoresPerVisit_IsClampedAndChangesThePlanSize()
    {
        planner.ChoresPerVisit = 0;
        Assert.AreEqual(VisitPlanner.MinChoresPerVisit, planner.ChoresPerVisit);
        planner.ChoresPerVisit = 5;
        Assert.AreEqual(5, planner.Plan(2).Chores.Count);
    }

    [Test]
    public void EmptyOrNullCatalog_FallsBackToDefaultCatalog()
    {
        Assert.AreEqual(3, new VisitPlanner(new List<ChoreDefinition>()).Plan(0).Chores.Count);
        Assert.AreEqual(3, new VisitPlanner(null).Plan(0).Chores.Count);
    }
}
