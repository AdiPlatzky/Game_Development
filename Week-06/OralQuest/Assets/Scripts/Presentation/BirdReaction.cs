using System.Collections;
using UnityEngine;

/// <summary>Tzufit, the little bird, hops a little every time a leaf pile is cleared.</summary>
public class BirdReaction : MonoBehaviour
{
    [SerializeField] private DustSpawner spawner;
    [SerializeField, Min(0.05f)] private float hopHeight = 0.35f;
    [SerializeField, Min(0.1f)] private float hopSeconds = 0.45f;

    private Vector3 restPosition;
    private Coroutine running;

    private void Awake() => restPosition = transform.localPosition;

    private void OnEnable() => spawner.LeafCleared += Hop;

    private void OnDisable() => spawner.LeafCleared -= Hop;

    private void Hop(int index, Vector3 position)
    {
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(HopRoutine());
    }

    private IEnumerator HopRoutine()
    {
        for (float t = 0f; t < hopSeconds; t += Time.deltaTime)
        {
            float lift = Mathf.Sin(t / hopSeconds * Mathf.PI) * hopHeight;
            transform.localPosition = restPosition + Vector3.up * lift;
            yield return null;
        }
        transform.localPosition = restPosition;
    }
}
