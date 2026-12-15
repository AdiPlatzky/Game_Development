using NUnit.Framework;

public class ChoreTests
{
    [Test]
    public void Catalog_HasFourChoresWithUniqueIds()
    {
        var chores = ChoreCatalog.Create();
        Assert.AreEqual(4, chores.Count);
        var ids = new System.Collections.Generic.HashSet<string>();
        foreach (ChoreDefinition chore in chores) Assert.IsTrue(ids.Add(chore.id));
    }

    [Test]
    public void Catalog_UsesTherapistDefaults()
    {
        foreach (ChoreDefinition chore in ChoreCatalog.Create())
        {
            Assert.AreEqual(LevelDefaults.TherapistRepetitions, chore.repetitions, chore.id);
            Assert.AreEqual(ChoreCatalog.DefaultHoldSeconds, chore.holdSeconds, chore.id);
        }
    }

    [Test]
    public void Catalog_KindsMatchTheDesign()
    {
        var chores = ChoreCatalog.Create();
        Assert.AreEqual(ChoreKind.Repetition, ChoreCatalog.Find(chores, ChoreCatalog.WindId).kind);
        Assert.AreEqual(ChoreKind.Hold, ChoreCatalog.Find(chores, ChoreCatalog.ChicksId).kind);
        Assert.AreEqual(ChoreKind.Hold, ChoreCatalog.Find(chores, ChoreCatalog.SunId).kind);
        Assert.AreEqual(ChoreKind.Alternate, ChoreCatalog.Find(chores, ChoreCatalog.BeeId).kind);
    }

    [Test]
    public void Catalog_TextsAreFilledInHebrew()
    {
        foreach (ChoreDefinition chore in ChoreCatalog.Create())
        {
            Assert.IsNotEmpty(chore.title);
            Assert.IsNotEmpty(chore.instruction);
            Assert.IsNotEmpty(chore.metaphor);
            Assert.IsNotEmpty(chore.sourceHandout);
            Assert.IsTrue(ContainsHebrew(chore.title), chore.id);
            Assert.IsTrue(ContainsHebrew(chore.instruction), chore.id);
        }
    }

    [Test]
    public void Find_UnknownNullOrEmpty_ReturnsNull()
    {
        var chores = ChoreCatalog.Create();
        Assert.IsNull(ChoreCatalog.Find(chores, "nope"));
        Assert.IsNull(ChoreCatalog.Find(chores, null));
        Assert.IsNull(ChoreCatalog.Find(chores, ""));
        Assert.IsNull(ChoreCatalog.Find(null, ChoreCatalog.WindId));
    }

    private static bool ContainsHebrew(string text)
    {
        foreach (char c in text)
        {
            if (c >= '֐' && c <= '׿') return true;
        }
        return false;
    }
}
