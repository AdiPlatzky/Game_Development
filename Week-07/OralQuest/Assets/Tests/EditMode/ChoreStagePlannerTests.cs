using System.Collections.Generic;
using NUnit.Framework;

public class ChoreStagePlannerTests
{
    private VisitPlanner planner;

    [SetUp]
    public void CreatePlanner() => planner = new VisitPlanner();

    private static List<string> Ids(List<ChoreDefinition> chores)
    {
        var ids = new List<string>();
        foreach (ChoreDefinition chore in chores) ids.Add(chore.id);
        return ids;
    }

    [Test]
    public void Level0_HasNoExtraStages()
    {
        Assert.AreEqual(0, ChoreStagePlanner.ExtraStages(planner.Plan(0)).Count);
    }

    [Test]
    public void Level0_WithTherapistList_StillHasNoExtraStages()
    {
        VisitPlan plan = planner.Plan(0, new[] { ChoreCatalog.SunId, ChoreCatalog.BeeId });
        Assert.AreEqual(0, ChoreStagePlanner.ExtraStages(plan).Count);
    }

    [Test]
    public void Level1_HasTheSun()
    {
        CollectionAssert.AreEqual(new[] { "sun" }, Ids(ChoreStagePlanner.ExtraStages(planner.Plan(1))));
    }

    [Test]
    public void Level2_HasSunThenChicks()
    {
        CollectionAssert.AreEqual(new[] { "sun", "chicks" }, Ids(ChoreStagePlanner.ExtraStages(planner.Plan(2))));
    }

    [Test]
    public void Level3_HasChicksThenBee()
    {
        CollectionAssert.AreEqual(new[] { "chicks", "bee" }, Ids(ChoreStagePlanner.ExtraStages(planner.Plan(3))));
    }

    [Test]
    public void WindIsNeverAnExtraStage()
    {
        for (int level = 0; level <= 3; level++)
        {
            foreach (ChoreDefinition chore in ChoreStagePlanner.ExtraStages(planner.Plan(level)))
                Assert.AreNotEqual(ChoreCatalog.WindId, chore.id, "level " + level);
        }
    }

    [Test]
    public void RepeatedChores_AppearOnce_InOrderOfFirstAppearance()
    {
        planner.ChoresPerVisit = 6;
        VisitPlan plan = planner.Plan(1, new[] { "bee", "wind", "bee", "chicks", "bee", "sun" });
        CollectionAssert.AreEqual(new[] { "bee", "chicks", "sun" }, Ids(ChoreStagePlanner.ExtraStages(plan)));
    }

    [Test]
    public void OnlyWind_HasNoExtraStages()
    {
        VisitPlan plan = planner.Plan(2, new[] { ChoreCatalog.WindId });
        Assert.AreEqual(0, ChoreStagePlanner.ExtraStages(plan).Count);
    }

    [Test]
    public void NullPlan_GivesAnEmptyList()
    {
        var result = ChoreStagePlanner.ExtraStages(null);
        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }

    [Test]
    public void NullAndUnnamedChores_AreSkipped()
    {
        var chores = new List<ChoreDefinition>
        {
            null,
            new ChoreDefinition { id = "" },
            ChoreCatalog.Find(ChoreCatalog.Create(), ChoreCatalog.SunId),
        };
        var result = ChoreStagePlanner.ExtraStages(new VisitPlan(2, chores));
        CollectionAssert.AreEqual(new[] { "sun" }, Ids(result));
    }

    [Test]
    public void PlanWithNullChoreList_GivesAnEmptyList()
    {
        Assert.AreEqual(0, ChoreStagePlanner.ExtraStages(new VisitPlan(2, null)).Count);
    }
}
