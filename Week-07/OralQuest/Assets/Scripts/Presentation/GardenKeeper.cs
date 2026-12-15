using UnityEngine;

/// <summary>
/// The garden that stays. It shows the flowers from earlier visits in their places on the bed,
/// and remembers the flowers that bloom today for the next visit.
/// </summary>
public class GardenKeeper : MonoBehaviour
{
    [SerializeField] private DustSpawner spawner;
    [SerializeField] private SeedPuzzle puzzle;
    [SerializeField] private Material plantMaterial;
    [Tooltip("The places for remembered flowers, in world units. When all are full the oldest is replaced.")]
    [SerializeField] private Vector2[] slotPositions = new Vector2[0];
    [SerializeField, Tooltip("Depth of remembered flowers: behind the piles of leaves.")]
    private float flowerDepth;
    [SerializeField] private Color stemColor = new Color(0.25f, 0.6f, 0.25f);
    [SerializeField] private Color centerColor = new Color(1f, 0.8f, 0.2f);

    [Header("Shape of a remembered flower")]
    [SerializeField, Min(0.1f)] private float scale = 0.55f;
    [SerializeField, Min(0.1f)] private float stemHeight = 0.9f;
    [SerializeField, Min(0.01f)] private float stemRadius = 0.05f;
    [SerializeField, Min(3)] private int petalCount = 7;
    [SerializeField, Min(0.05f)] private float petalSize = 0.3f;
    [SerializeField, Min(0.05f)] private float petalRing = 0.28f;
    [SerializeField, Min(0.05f)] private float centerSize = 0.3f;

    private GardenMemory memory;

    /// <summary>The number of the current visit, for example 1 on the very first day.</summary>
    public int VisitNumber => Memory.NextVisitNumber;

    // Loaded on first use, because other scripts may ask before our own Awake runs.
    private GardenMemory Memory => memory ??= GardenMemoryStore.Load();

    private void Start() => ShowRememberedFlowers();

    private void OnEnable() => puzzle.Solved += Remember;

    private void OnDisable() => puzzle.Solved -= Remember;

    private void ShowRememberedFlowers()
    {
        foreach (SavedFlower saved in Memory.flowers)
        {
            if (saved.slot < 0 || saved.slot >= slotPositions.Length) continue;
            Vector2 at = slotPositions[saved.slot];

            var root = new GameObject("Remembered flower " + saved.slot).transform;
            root.SetParent(transform, false);
            root.position = new Vector3(at.x, at.y, flowerDepth);
            root.localScale = Vector3.one * scale;
            FlowerFactory.Stem(root, plantMaterial, stemColor, stemHeight, stemRadius);
            Transform blossom = FlowerFactory.Blossom(root, plantMaterial, saved.Color, centerColor,
                petalCount, petalSize, petalRing, centerSize);
            blossom.localPosition = Vector3.up * stemHeight;
        }
    }

    private void Remember(SeedKind seed)
    {
        // Load again first: the garden build keeper saves its pieces into the same memory,
        // and whichever of us runs second must not overwrite the other's changes.
        memory = GardenMemoryStore.Load();
        memory.AddVisit(seed.color, spawner.ClearedDust, slotPositions.Length);
        GardenMemoryStore.Save(memory);
    }
}
