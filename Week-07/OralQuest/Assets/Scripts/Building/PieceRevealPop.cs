using UnityEngine;

/// <summary>
/// A new garden piece grows in with a small happy bounce, so the patient sees exactly where it landed.
/// Added by the building keeper to a piece that was just placed, and removes itself when done.
/// </summary>
public class PieceRevealPop : MonoBehaviour
{
    private const float StartScale = 0.15f;
    private const float Overshoot = 1.18f;
    private const float OvershootAt = 0.65f;

    private float seconds = 0.9f;
    private Vector3 targetScale = Vector3.one;
    private float elapsed;

    /// <summary>Starts the pop. The piece ends at the given scale.</summary>
    public void Begin(Vector3 finalScale, float durationSeconds)
    {
        targetScale = finalScale;
        seconds = Mathf.Max(0.1f, durationSeconds);
        elapsed = 0f;
        transform.localScale = finalScale * StartScale;
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / seconds);
        float factor = t < OvershootAt
            ? Mathf.Lerp(StartScale, Overshoot, Mathf.SmoothStep(0f, 1f, t / OvershootAt))
            : Mathf.Lerp(Overshoot, 1f, Mathf.SmoothStep(0f, 1f, (t - OvershootAt) / (1f - OvershootAt)));
        transform.localScale = targetScale * factor;
        if (t >= 1f)
        {
            transform.localScale = targetScale;
            Destroy(this);
        }
    }
}
