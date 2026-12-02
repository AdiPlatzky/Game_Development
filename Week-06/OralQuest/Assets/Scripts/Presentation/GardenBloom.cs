using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Grows a green sprout where each leaf pile was cleared. When the right seed is planted,
/// every sprout opens into a flower of the chosen color.
/// </summary>
public class GardenBloom : MonoBehaviour
{
    [SerializeField] private DustSpawner spawner;
    [SerializeField] private SeedPuzzle puzzle;
    [SerializeField] private Material plantMaterial;
    [SerializeField] private Color stemColor = new Color(0.25f, 0.6f, 0.25f);
    [SerializeField] private Color centerColor = new Color(1f, 0.8f, 0.2f);

    [Header("Shape")]
    [SerializeField, Min(0.1f)] private float stemHeight = 0.9f;
    [SerializeField, Min(0.01f)] private float stemRadius = 0.05f;
    [SerializeField, Min(0.05f)] private float budSize = 0.28f;
    [SerializeField, Min(3)] private int petalCount = 7;
    [SerializeField, Min(0.05f)] private float petalSize = 0.3f;
    [SerializeField, Min(0.05f)] private float petalRing = 0.28f;
    [SerializeField, Min(0.05f)] private float centerSize = 0.3f;
    [SerializeField, Tooltip("Pull toward the camera so the plant is drawn in front of the soil.")]
    private float frontOffset = -0.15f;

    [Header("Timing")]
    [SerializeField, Min(0.1f)] private float growSeconds = 0.8f;
    [SerializeField, Min(0.1f)] private float openSeconds = 1.1f;
    [SerializeField, Min(0f)] private float delayBetweenFlowers = 0.25f;
    [SerializeField, Min(1f)] private float overshoot = 1.7f;

    private readonly List<Transform> buds = new List<Transform>();

    private void OnEnable()
    {
        spawner.LeafCleared += Sprout;
        puzzle.Solved += OpenAll;
    }

    private void OnDisable()
    {
        spawner.LeafCleared -= Sprout;
        puzzle.Solved -= OpenAll;
    }

    private void Sprout(int index, Vector3 position)
    {
        var root = new GameObject("Sprout " + (index + 1)).transform;
        root.SetParent(transform, false);
        root.position = position + Vector3.forward * frontOffset;

        FlowerFactory.Stem(root, plantMaterial, stemColor, stemHeight, stemRadius);

        Transform bud = FlowerFactory.Part(PrimitiveType.Sphere, root, plantMaterial, stemColor);
        bud.localScale = Vector3.one * budSize;
        bud.localPosition = Vector3.up * stemHeight;
        bud.name = "Bud";
        buds.Add(bud);

        StartCoroutine(Grow(root, growSeconds));
    }

    private void OpenAll(SeedKind seed)
    {
        for (int i = 0; i < buds.Count; i++)
            StartCoroutine(Open(buds[i], seed.color, i * delayBetweenFlowers));
    }

    private IEnumerator Open(Transform bud, Color petalColor, float delay)
    {
        yield return new WaitForSeconds(delay);
        bud.gameObject.SetActive(false);

        Transform flower = FlowerFactory.Blossom(bud.parent, plantMaterial, petalColor, centerColor,
            petalCount, petalSize, petalRing, centerSize);
        flower.localPosition = bud.localPosition;

        yield return Grow(flower, openSeconds);
    }

    private IEnumerator Grow(Transform target, float seconds)
    {
        for (float t = 0f; t < seconds; t += Time.deltaTime)
        {
            target.localScale = Vector3.one * Easing.OutBack(t / seconds, overshoot);
            yield return null;
        }
        target.localScale = Vector3.one;
    }
}
