using System;
using System.Collections.Generic;
using UnityEngine;

public class DustSpawner : MonoBehaviour
{
    [SerializeField] private GameObject dustPrefab;
    [SerializeField] private WindMover windPrefab;
    [SerializeField] private WindCaster windCaster;
    [SerializeField] private OralMovementDetector movementDetector;
    [SerializeField] private string secretCode = "24135";
    [SerializeField, Min(0f)] private float spacing = 1f;
    [SerializeField, Min(0.1f)] private float windSpawnDistance = 2f;

    private readonly List<GameObject> dustObjects = new List<GameObject>();
    private int acceptedBlows;
    private int clearedDust;
    private bool windInProgress;

    public int ClearedDust => clearedDust;
    public int TotalDust => secretCode.Length;
    public string SecretCode => secretCode;
    public bool IsComplete => TotalDust > 0 && clearedDust == TotalDust;

    public IReadOnlyList<GameObject> DustObjects => dustObjects;

    public event Action<string, Vector3> ClueRevealed;
    public event Action Completed;
    public event Action DustSpawned;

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
            movementDetector == null || string.IsNullOrEmpty(secretCode))
        {
            Debug.LogError("DustSpawner configuration is missing.", this);
            enabled = false;
            return;
        }

        for (int i = 0; i < TotalDust; i++)
        {
            float x = (i - (TotalDust - 1) / 2f) * spacing;
            Vector3 position = transform.position + new Vector3(x, 0f, 0f);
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
            RevealClue(cluePosition);
        });
    }

    private void RevealClue(Vector3 position)
    {
        string clue = secretCode[clearedDust].ToString();
        clearedDust++;
        windInProgress = false;
        ClueRevealed?.Invoke(clue, position);
        Debug.Log($"Dust cleared: {clearedDust}/{TotalDust}");
        if (IsComplete)
            Completed?.Invoke();
    }
}
