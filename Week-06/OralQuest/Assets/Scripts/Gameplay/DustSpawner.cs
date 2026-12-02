using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Places the piles of dry leaves and clears them one by one: every completed exercise
/// repetition sends a breeze from below that hits the next pile.
/// The map (pile positions) comes from the selected level; the serialized list is the fallback.
/// </summary>
public class DustSpawner : MonoBehaviour
{
    [SerializeField] private GameObject dustPrefab;
    [SerializeField] private WindMover windPrefab;
    [SerializeField] private WindCaster windCaster;
    [SerializeField] private OralMovementDetector movementDetector;
    [SerializeField, Min(0.1f)] private float windSpawnDistance = 2f;
    [Tooltip("Used only when no level sets the map.")]
    [SerializeField] private Vector2[] fallbackPositions = Array.Empty<Vector2>();

    private readonly List<GameObject> dustObjects = new List<GameObject>();
    private Vector2[] positions;
    private int acceptedBlows;
    private int clearedDust;
    private bool windInProgress;

    public int ClearedDust => clearedDust;
    public int TotalDust => positions != null ? positions.Length : fallbackPositions.Length;
    public bool IsComplete => TotalDust > 0 && clearedDust == TotalDust;

    public IReadOnlyList<GameObject> DustObjects => dustObjects;

    /// <summary>Raised when a pile is cleared: its order number and its position.</summary>
    public event Action<int, Vector3> LeafCleared;
    public event Action Completed;
    public event Action DustSpawned;

    /// <summary>Sets the map. Must be called before Start.</summary>
    public void Configure(IReadOnlyList<Vector2> leafPositions)
    {
        positions = new Vector2[leafPositions.Count];
        for (int i = 0; i < positions.Length; i++) positions[i] = leafPositions[i];
    }

    private void OnEnable()
    {
        if (movementDetector == null)
            movementDetector = GetComponent<OralMovementDetector>();
        if (movementDetector != null)
            movementDetector.MovementCompleted += Blow;
    }

    private void OnDisable()
    {
        if (movementDetector != null)
            movementDetector.MovementCompleted -= Blow;
    }

    private void Start()
    {
        if (dustPrefab == null || windPrefab == null || windCaster == null ||
            movementDetector == null || TotalDust == 0)
        {
            Debug.LogError("DustSpawner configuration is missing.", this);
            enabled = false;
            return;
        }

        if (positions == null)
            positions = fallbackPositions;

        foreach (Vector2 offset in positions)
        {
            Vector3 position = transform.position + new Vector3(offset.x, offset.y, 0f);
            dustObjects.Add(Instantiate(dustPrefab, position, Quaternion.identity));
        }
        DustSpawned?.Invoke();
    }

    public void Blow()
    {
        if (!isActiveAndEnabled || acceptedBlows >= dustObjects.Count)
            return;
        acceptedBlows++;
    }

    private void Update()
    {
        if (!windInProgress && clearedDust < acceptedBlows)
            LaunchWind();
    }

    private void LaunchWind()
    {
        GameObject target = dustObjects[clearedDust];
        Vector3 cluePosition = target.transform.position;
        Vector3 desiredSpawn = cluePosition + Vector3.down * windSpawnDistance;
        Vector3 spawnPosition = windCaster.AlignAndGetLaunchPosition(desiredSpawn);
        windInProgress = true;
        WindMover wind = Instantiate(windPrefab, spawnPosition, Quaternion.identity);
        wind.Initialize(target, success =>
        {
            // A visual failure must not cost a valid exercise repetition.
            if (!success)
            {
                Destroy(target);
                Debug.LogWarning("Wind animation fallback.", this);
            }
            RevealLeafSpot(cluePosition);
        });
    }

    private void RevealLeafSpot(Vector3 position)
    {
        int index = clearedDust;
        clearedDust++;
        windInProgress = false;
        LeafCleared?.Invoke(index, position);
        if (IsComplete)
            Completed?.Invoke();
    }
}
