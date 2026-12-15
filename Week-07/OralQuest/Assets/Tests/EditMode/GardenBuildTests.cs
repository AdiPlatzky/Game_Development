using NUnit.Framework;
using UnityEngine;

public class GardenBuildTests
{
    private GardenBuild build;

    [SetUp]
    public void CreateBuild() => build = new GardenBuild();

    [Test]
    public void Catalog_HasEightHebrewPieces()
    {
        var pieces = GardenPieceCatalog.Create();
        Assert.AreEqual(8, pieces.Count);
        Assert.AreEqual("שביל", pieces[0].displayName);
        Assert.AreEqual("פנס", pieces[pieces.Count - 1].displayName);
    }

    [Test]
    public void GrantPiece_GivesPiecesInCatalogOrder()
    {
        var catalog = GardenPieceCatalog.Create();
        foreach (GardenPiece expected in catalog)
        {
            GardenPiece granted = build.GrantPiece();
            Assert.AreEqual(expected.id, granted.id);
            Assert.IsTrue(build.Owns(expected.id));
        }
    }

    [Test]
    public void GrantPiece_WhenAllOwned_ReturnsNullAndDoesNotCrash()
    {
        for (int i = 0; i < build.CatalogCount; i++) build.GrantPiece();
        Assert.IsTrue(build.IsComplete);
        Assert.IsNull(build.GrantPiece());
        Assert.IsNull(build.GrantPiece());
        Assert.AreEqual(build.CatalogCount, build.OwnedCount);
    }

    [Test]
    public void Place_OwnedPiece_Works()
    {
        string id = build.GrantPiece().id;
        Assert.IsTrue(build.Place(id, 2));
        Assert.AreEqual(id, build.PieceAt(2));
        Assert.IsTrue(build.IsPlaced(id));
    }

    [Test]
    public void Place_NotOwned_IsRejected()
    {
        Assert.IsFalse(build.Place("pond", 0));
        Assert.IsNull(build.PieceAt(0));
    }

    [Test]
    public void Place_OnTakenSlot_IsRejected()
    {
        string first = build.GrantPiece().id;
        string second = build.GrantPiece().id;
        Assert.IsTrue(build.Place(first, 1));
        Assert.IsFalse(build.Place(second, 1));
        Assert.AreEqual(first, build.PieceAt(1));
        Assert.IsFalse(build.IsPlaced(second));
    }

    [Test]
    public void Place_SamePieceTwice_IsRejected()
    {
        string id = build.GrantPiece().id;
        Assert.IsTrue(build.Place(id, 0));
        Assert.IsFalse(build.Place(id, 1));
        Assert.IsNull(build.PieceAt(1));
    }

    [Test]
    public void Place_InvalidSlotOrNullId_IsRejected()
    {
        string id = build.GrantPiece().id;
        Assert.IsFalse(build.Place(id, -1));
        Assert.IsFalse(build.Place(id, build.SlotCount));
        Assert.IsFalse(build.Place(null, 0));
        Assert.IsFalse(build.Place("", 0));
        Assert.IsFalse(build.IsPlaced(id));
    }

    [Test]
    public void UnplacedPieceIds_ListsOnlyOwnedAndNotPlaced()
    {
        string a = build.GrantPiece().id;
        string b = build.GrantPiece().id;
        build.Place(a, 0);
        CollectionAssert.AreEqual(new[] { b }, build.UnplacedPieceIds());
    }

    [Test]
    public void SlotCount_IsClamped()
    {
        build.SlotCount = 0;
        Assert.AreEqual(1, build.SlotCount);
        string id = build.GrantPiece().id;
        Assert.IsFalse(build.Place(id, 1));
        Assert.IsTrue(build.Place(id, 0));
    }

    [Test]
    public void VisitsUntilComplete_RoundsUp()
    {
        Assert.AreEqual(8, build.VisitsUntilComplete(1));
        Assert.AreEqual(4, build.VisitsUntilComplete(2));
        Assert.AreEqual(3, build.VisitsUntilComplete(3));
        Assert.AreEqual(1, build.VisitsUntilComplete(100));
        Assert.AreEqual(8, build.VisitsUntilComplete(0));
        build.GrantPiece();
        Assert.AreEqual(7, build.VisitsUntilComplete(1));
    }

    [Test]
    public void VisitsUntilComplete_WhenComplete_IsZero()
    {
        for (int i = 0; i < build.CatalogCount; i++) build.GrantPiece();
        Assert.AreEqual(0, build.VisitsUntilComplete(1));
    }

    [Test]
    public void PiecesPerVisit_IsClamped()
    {
        build.PiecesPerVisit = -2;
        Assert.AreEqual(1, build.PiecesPerVisit);
    }

    [Test]
    public void DataRoundTrip_KeepsOwnershipAndPlacement()
    {
        string a = build.GrantPiece().id;
        string b = build.GrantPiece().id;
        build.GrantPiece();
        build.Place(b, 5);
        build.Place(a, 3);

        string json = JsonUtility.ToJson(build.ToData());
        GardenBuild loaded = GardenBuild.FromData(JsonUtility.FromJson<GardenBuildData>(json));

        Assert.AreEqual(3, loaded.OwnedCount);
        Assert.AreEqual(a, loaded.PieceAt(3));
        Assert.AreEqual(b, loaded.PieceAt(5));
        Assert.AreEqual(1, loaded.UnplacedPieceIds().Count);
    }

    [Test]
    public void FromData_NullOrBadEntries_AreIgnored()
    {
        Assert.AreEqual(0, GardenBuild.FromData(null).OwnedCount);

        var data = new GardenBuildData();
        data.ownedIds.Add("path");
        data.ownedIds.Add("path");
        data.ownedIds.Add("unknown");
        data.ownedIds.Add(null);
        data.placed.Add(new PlacedPiece { pieceId = "path", slot = 0 });
        data.placed.Add(new PlacedPiece { pieceId = "path", slot = 1 });
        data.placed.Add(new PlacedPiece { pieceId = "fence", slot = 2 });
        data.placed.Add(new PlacedPiece { pieceId = "path", slot = 999 });

        GardenBuild loaded = GardenBuild.FromData(data);
        Assert.AreEqual(1, loaded.OwnedCount);
        Assert.AreEqual("path", loaded.PieceAt(0));
        Assert.IsNull(loaded.PieceAt(1));
        Assert.IsNull(loaded.PieceAt(2));

        Assert.AreEqual(0, GardenBuild.FromData(new GardenBuildData { ownedIds = null, placed = null }).OwnedCount);
    }

    [Test]
    public void GardenMemory_OldJsonWithoutBuild_StillLoads()
    {
        const string oldJson = "{\"visits\":2,\"nextSlot\":1,\"flowers\":[{\"slot\":0,\"r\":1.0,\"g\":0.0,\"b\":0.0}]}";
        GardenMemory memory = GardenMemory.Parse(oldJson);
        Assert.AreEqual(2, memory.visits);
        Assert.AreEqual(1, memory.flowers.Count);
        Assert.IsNotNull(memory.build);
        Assert.AreEqual(0, GardenBuild.FromData(memory.build).OwnedCount);
    }

    [Test]
    public void GardenMemory_BuildSurvivesSaveAndLoad()
    {
        string id = build.GrantPiece().id;
        build.Place(id, 4);
        var memory = new GardenMemory { build = build.ToData() };

        GardenMemory loaded = GardenMemory.Parse(memory.ToJson());
        GardenBuild restored = GardenBuild.FromData(loaded.build);
        Assert.AreEqual(id, restored.PieceAt(4));
    }
}
