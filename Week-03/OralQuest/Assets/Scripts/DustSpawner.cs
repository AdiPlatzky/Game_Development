using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class DustSpawner : MonoBehaviour
{
    [SerializeField] private GameObject dustPrefab;
    [SerializeField] private WindMover windPrefab;
    [SerializeField] private TMP_Text cluePrefab;

    [SerializeField] private string secretCode = "24135";
    [SerializeField] private float spacing = 1f;

    private List<GameObject> dustObjects = new List<GameObject>();

    private int acceptedBlows = 0;
    private int clearedDust = 0;
    private bool windInProgress = false;

    public int ClearedDust => clearedDust;
    public int TotalDust => secretCode.Length;
    public string SecretCode => secretCode;

    public bool IsComplete =>
        clearedDust == TotalDust;

    void Start()
    {
        if (dustPrefab == null || windPrefab == null ||
            cluePrefab == null || string.IsNullOrEmpty(secretCode))
        {
            Debug.LogError("DustSpawner configuration is missing.");
            enabled = false;
            return;
        }

        for (int i = 0; i < TotalDust; i++)
        {
            float x = (i - (TotalDust - 1) / 2f) * spacing;

            Vector3 position = transform.position
                             + new Vector3(x, 0, 0);

            GameObject dust = Instantiate(
                dustPrefab,
                position,
                Quaternion.identity
            );

            dustObjects.Add(dust);
        }
    }

    public void Blow()
    {
        if (!enabled || acceptedBlows >= dustObjects.Count)
            return;

        acceptedBlows++;
    }

    void Update()
    {
        if (!windInProgress && clearedDust < acceptedBlows)
        {
            LaunchWind();
        }
    }

    private void LaunchWind()
    {
        GameObject target = dustObjects[clearedDust];

        Vector3 cluePosition = target.transform.position;

        Vector3 spawnPosition = cluePosition
                              + Vector3.down * 2f;

        windInProgress = true;

        WindMover wind = Instantiate(
            windPrefab,
            spawnPosition,
            Quaternion.identity
        );

        wind.Initialize(target, success =>
        {
            if (!success)
            {
                Destroy(target);
                Debug.LogWarning("Wind animation fallback.");
            }

            RevealClue(cluePosition);
        });
    }

    private void RevealClue(Vector3 position)
    {
        TMP_Text clue = Instantiate(
            cluePrefab,
            position,
            Quaternion.identity
        );

        clue.text = secretCode[clearedDust].ToString();

        clearedDust++;
        windInProgress = false;

        Debug.Log($"Dust cleared: {clearedDust}/{TotalDust}");

        if (IsComplete)
        {
            Debug.Log("Secret code revealed: " + secretCode);
        }
    }
}
