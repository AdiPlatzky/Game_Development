using System;
using UnityEngine;

public sealed class A4AntGame : MonoBehaviour
{
    [SerializeField] private Transform ant;
    [SerializeField] private GameObject[] leaves;
    [SerializeField, Min(0.2f)] private float pickupRadius = 0.8f;
    private bool[] collected;
    private int count;
    public event Action<int, int> LeafCollected;
    public event Action Finished;
    public bool HasWon { get; private set; }
    public int CollectedCount => count;

    public void Configure(Transform antTransform, GameObject[] leafObjects)
    {
        ant = antTransform;
        leaves = leafObjects;
    }

    private void Start()
    {
        collected = new bool[leaves.Length];
    }

    private void Update()
    {
        if (ant == null || leaves == null || collected == null || HasWon) return;
        for (int i = 0; i < leaves.Length; i++)
        {
            if (collected[i] || leaves[i] == null) continue;
            Vector3 offset = leaves[i].transform.position - ant.position;
            offset.y = 0f;
            if (offset.magnitude > pickupRadius) continue;
            collected[i] = true;
            leaves[i].SetActive(false);
            count++;
            LeafCollected?.Invoke(count, leaves.Length);
            if (count >= leaves.Length)
            {
                HasWon = true;
                Finished?.Invoke();
                return;
            }
        }
    }
}
