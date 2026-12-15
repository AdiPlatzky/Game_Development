using UnityEngine;

/// <summary>
/// The only owner of the yard camera: it glides to the place the yard asks for and keeps at least
/// that much of the world visible in any window shape.
/// </summary>
[RequireComponent(typeof(Camera))]
public class YardCameraRig : MonoBehaviour
{
    [SerializeField, Min(1f), Tooltip("World units that are always visible from side to side.")]
    private float minWidth = 6f;
    [SerializeField, Min(1f), Tooltip("World units that are always visible from top to bottom.")]
    private float minHeight = 10.67f;
    [SerializeField, Min(0.01f)] private float smoothSeconds = 0.35f;

    private Camera view;
    private Vector2 target;
    private Vector2 overviewSize;
    private Vector2 velocity;
    private float sizeVelocity;
    private bool overview;
    private bool placed;

    public Camera View => view != null ? view : view = GetComponent<Camera>();

    /// <summary>Looks at a point at the normal size.</summary>
    public void Follow(Vector2 point)
    {
        overview = false;
        target = point;
        if (!placed) Snap();
    }

    /// <summary>Moves back until the whole area fits.</summary>
    public void ShowArea(Vector2 center, Vector2 size)
    {
        overview = true;
        target = center;
        overviewSize = size;
    }

    private float WantedSize()
    {
        Vector2 size = overview ? overviewSize : new Vector2(minWidth, minHeight);
        return Mathf.Max(size.x / (2f * View.aspect), size.y / 2f);
    }

    private void Snap()
    {
        placed = true;
        transform.position = new Vector3(target.x, target.y, transform.position.z);
        View.orthographicSize = WantedSize();
    }

    private void LateUpdate()
    {
        Vector3 position = transform.position;
        Vector2 next = Vector2.SmoothDamp(position, target, ref velocity, smoothSeconds);
        transform.position = new Vector3(next.x, next.y, position.z);
        View.orthographicSize = Mathf.SmoothDamp(View.orthographicSize, WantedSize(), ref sizeVelocity, smoothSeconds);
    }
}
