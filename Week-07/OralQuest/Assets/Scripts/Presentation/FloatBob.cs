using UnityEngine;

/// <summary>Gentle floating for decorations such as butterflies and clouds. Slow on purpose.</summary>
public class FloatBob : MonoBehaviour
{
    [SerializeField] private Vector3 amplitude = new Vector3(0.15f, 0.2f, 0f);
    [SerializeField, Min(0.05f)] private float speed = 0.6f;
    [SerializeField] private float phase;

    private Vector3 start;

    private void Awake() => start = transform.localPosition;

    private void Update()
    {
        float t = Time.time * speed + phase;
        transform.localPosition = start + new Vector3(
            Mathf.Sin(t) * amplitude.x, Mathf.Sin(t * 1.3f) * amplitude.y, Mathf.Sin(t * 0.7f) * amplitude.z);
    }
}
