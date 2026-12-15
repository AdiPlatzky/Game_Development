using UnityEngine;

/// <summary>An animated mouth that shows the exercise: wide open, then puckered, again and again.</summary>
public class MouthDemo : MonoBehaviour
{
    [SerializeField] private RectTransform mouth;
    [SerializeField] private Vector2 openSize = new Vector2(120f, 150f);
    [SerializeField] private Vector2 puckerSize = new Vector2(60f, 60f);
    [SerializeField, Min(0.2f)] private float secondsPerPose = 1.4f;

    private void Update()
    {
        // PingPong over two poses; the smoothing makes the movement slow and calm.
        float t = Mathf.SmoothStep(0f, 1f, Mathf.PingPong(Time.unscaledTime / secondsPerPose, 1f));
        mouth.sizeDelta = Vector2.Lerp(openSize, puckerSize, t);
    }
}
