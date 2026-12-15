using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The garden that is built with your own hands. It shows the pieces placed in earlier visits,
/// and when a visit is finished it gives one new piece (or offers again a piece that was put off),
/// saves it, counts the visit of today and asks the placement panel to appear.
/// Nothing is ever taken away.
/// </summary>
public class GardenBuildKeeper : MonoBehaviour
{
    [SerializeField] private SeedPuzzle puzzle;
    [SerializeField] private PiecePlacementView placementView;
    [Tooltip("A plain opaque material. Colors are set per shape.")]
    [SerializeField] private Material solidMaterial;
    [Tooltip("A transparent material for the greenhouse glass.")]
    [SerializeField] private Material glassMaterial;
    [Tooltip("A material with emission for the lantern light.")]
    [SerializeField] private Material glowMaterial;

    [Header("Places in the garden")]
    [Tooltip("World positions of the 8 places, on the lawn below the flower bed. Default: two rows of four, " +
             "the first row at y = -2.5 and the second at y = -3.2, x = -2.5, -1.1, 0.3, 1.7. " +
             "The camera sees 6 units across and 8 up; leaf piles are at y 0..1, the bottom buttons below y = -3.3.")]
    [SerializeField] private Vector3[] slotPositions =
    {
        new Vector3(-1.8f, -2.4f, 0.5f), new Vector3(-0.6f, -2.4f, 0.5f),
        new Vector3(0.6f, -2.4f, 0.5f), new Vector3(1.8f, -2.4f, 0.5f),
        new Vector3(-1.8f, -3.05f, 0.4f), new Vector3(-0.6f, -3.05f, 0.4f),
        new Vector3(0.6f, -3.05f, 0.4f), new Vector3(1.8f, -3.05f, 0.4f),
    };
    [SerializeField, Min(0.1f)] private float pieceScale = 1.15f;
    [SerializeField, Min(0.1f), Tooltip("Seconds of the grow-in when a piece is placed.")]
    private float popSeconds = 0.9f;
    [SerializeField, Min(0f), Tooltip("Seconds between the blooming and the placement panel.")]
    private float offerDelaySeconds = 2f;

    private readonly List<GardenPiece> catalog = GardenPieceCatalog.Create();
    private readonly Dictionary<int, Transform> spawned = new Dictionary<int, Transform>();
    private GardenBuild build;
    private GardenPiece offered;

    /// <summary>Raised after a finished visit was counted. The number is the visits finished today.</summary>
    public event Action<int> VisitRecorded;

    /// <summary>What is built so far. Loaded on first use, because other scripts may ask early.</summary>
    public GardenBuild Build => build ??= LoadBuild();

    private void Start() => ShowPlacedPieces();

    private void OnEnable()
    {
        puzzle.Solved += OnSolved;
        placementView.SlotChosen += OnSlotChosen;
    }

    private void OnDisable()
    {
        puzzle.Solved -= OnSolved;
        placementView.SlotChosen -= OnSlotChosen;
    }

    private static GardenBuild LoadBuild() => GardenBuild.FromData(GardenMemoryStore.Load().build);

    private void ShowPlacedPieces()
    {
        for (int slot = 0; slot < slotPositions.Length; slot++)
        {
            string id = Build.PieceAt(slot);
            if (id != null) Spawn(id, slot);
        }
    }

    private void Spawn(string id, int slot, bool animate = false)
    {
        if (slot < 0 || slot >= slotPositions.Length || spawned.ContainsKey(slot)) return;
        Transform piece = GardenPieceFactory.Build(id, transform, solidMaterial, glassMaterial, glowMaterial);
        if (piece == null) return;
        piece.position = slotPositions[slot];
        piece.localScale = Vector3.one * pieceScale;
        spawned[slot] = piece;
        if (animate) piece.gameObject.AddComponent<PieceRevealPop>().Begin(Vector3.one * pieceScale, popSeconds);
    }

    private void OnSolved(SeedKind seed)
    {
        // A piece that was put off comes first; a new one is given only when nothing waits.
        List<string> waiting = Build.UnplacedPieceIds();
        offered = waiting.Count > 0 ? FindPiece(waiting[0]) : Build.GrantPiece();
        Save();

        int visitsToday = DailyVisitStore.AddVisit(DateTime.Now);
        VisitRecorded?.Invoke(visitsToday);

        placementView.Offer(Build, offered, catalog, offerDelaySeconds);
    }

    private void OnSlotChosen(int slot)
    {
        if (offered == null || !Build.Place(offered.id, slot)) return;
        Spawn(offered.id, slot, true);
        offered = null;
        Save();
    }

    private GardenPiece FindPiece(string id)
    {
        foreach (GardenPiece piece in catalog)
        {
            if (piece.id == id) return piece;
        }
        return null;
    }

    // Loads the memory again just before saving, so the flowers saved by GardenKeeper are never overwritten.
    private void Save()
    {
        GardenMemory memory = GardenMemoryStore.Load();
        memory.build = Build.ToData();
        GardenMemoryStore.Save(memory);
    }
}
