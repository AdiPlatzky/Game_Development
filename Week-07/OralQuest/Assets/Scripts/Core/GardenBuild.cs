using System;
using System.Collections.Generic;

/// <summary>
/// What the player has built: the pieces they own and the slots where pieces stand.
/// Pieces are only ever added, never taken away.
/// </summary>
public class GardenBuild
{
    public const int DefaultSlotCount = 8;
    public const int DefaultPiecesPerVisit = 1;
    private const int MinCount = 1;

    private readonly List<GardenPiece> catalog;
    private readonly List<string> ownedIds = new List<string>();
    private readonly Dictionary<int, string> placedBySlot = new Dictionary<int, string>();
    private int slotCount = DefaultSlotCount;
    private int piecesPerVisit = DefaultPiecesPerVisit;

    /// <summary>Number of places in the garden. At least 1.</summary>
    public int SlotCount
    {
        get => slotCount;
        set => slotCount = Math.Max(MinCount, value);
    }

    /// <summary>Pieces given for one finished visit. At least 1.</summary>
    public int PiecesPerVisit
    {
        get => piecesPerVisit;
        set => piecesPerVisit = Math.Max(MinCount, value);
    }

    public int OwnedCount => ownedIds.Count;
    public int CatalogCount => catalog.Count;
    public bool IsComplete => ownedIds.Count >= catalog.Count;

    public GardenBuild(List<GardenPiece> catalog = null)
    {
        this.catalog = catalog ?? GardenPieceCatalog.Create();
    }

    public bool Owns(string id) => id != null && ownedIds.Contains(id);

    public bool IsPlaced(string id) => id != null && placedBySlot.ContainsValue(id);

    /// <summary>The id of the piece standing in the slot, or null when the slot is empty or invalid.</summary>
    public string PieceAt(int slot) => placedBySlot.TryGetValue(slot, out string id) ? id : null;

    /// <summary>Owned pieces that are not placed yet, in the order they were received.</summary>
    public List<string> UnplacedPieceIds()
    {
        var result = new List<string>();
        foreach (string id in ownedIds)
        {
            if (!IsPlaced(id)) result.Add(id);
        }
        return result;
    }

    /// <summary>Gives the next piece that is not owned yet. Returns null when all are owned.</summary>
    public GardenPiece GrantPiece()
    {
        foreach (GardenPiece piece in catalog)
        {
            if (piece != null && !ownedIds.Contains(piece.id))
            {
                ownedIds.Add(piece.id);
                return piece;
            }
        }
        return null;
    }

    /// <summary>
    /// Places an owned piece in an empty slot. Returns false (and changes nothing) when the piece is
    /// not owned, is already placed, or the slot is invalid or taken.
    /// </summary>
    public bool Place(string id, int slot)
    {
        if (!Owns(id) || IsPlaced(id)) return false;
        if (slot < 0 || slot >= slotCount || placedBySlot.ContainsKey(slot)) return false;
        placedBySlot[slot] = id;
        return true;
    }

    /// <summary>How many visits are needed until every piece is owned, given piecesPerVisit.</summary>
    public int VisitsUntilComplete(int piecesPerVisit)
    {
        int perVisit = Math.Max(MinCount, piecesPerVisit);
        int remaining = Math.Max(0, catalog.Count - ownedIds.Count);
        return (remaining + perVisit - 1) / perVisit;
    }

    public GardenBuildData ToData()
    {
        var data = new GardenBuildData();
        data.ownedIds.AddRange(ownedIds);
        foreach (KeyValuePair<int, string> pair in placedBySlot)
        {
            data.placed.Add(new PlacedPiece { pieceId = pair.Value, slot = pair.Key });
        }
        data.placed.Sort((a, b) => a.slot.CompareTo(b.slot));
        return data;
    }

    /// <summary>Restores a saved build. Unknown, duplicate or inconsistent entries are ignored; null gives an empty build.</summary>
    public static GardenBuild FromData(GardenBuildData data, List<GardenPiece> catalog = null)
    {
        var build = new GardenBuild(catalog);
        if (data == null) return build;

        if (data.ownedIds != null)
        {
            foreach (string id in data.ownedIds)
            {
                if (id != null && !build.ownedIds.Contains(id) && build.CatalogHas(id)) build.ownedIds.Add(id);
            }
        }
        if (data.placed != null)
        {
            foreach (PlacedPiece placed in data.placed)
            {
                build.Place(placed.pieceId, placed.slot);
            }
        }
        return build;
    }

    private bool CatalogHas(string id)
    {
        foreach (GardenPiece piece in catalog)
        {
            if (piece != null && piece.id == id) return true;
        }
        return false;
    }
}
