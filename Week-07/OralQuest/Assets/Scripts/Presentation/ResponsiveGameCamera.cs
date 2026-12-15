using UnityEngine;

[RequireComponent(typeof(Camera))]
public class ResponsiveGameCamera : MonoBehaviour
{
    [SerializeField] private float minimumWorldWidth = 6f;
    [SerializeField] private float minimumWorldHeight = 8f;
    [Tooltip("In a tall (portrait) window the camera looks this much higher, so more sky shows below the speech cards.")]
    [SerializeField, Min(0f)] private float portraitLift = 0.9f;

    private Camera gameCamera;

    void Awake()
    {
        gameCamera = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        float aspect = gameCamera.aspect;

        float sizeByWidth =
            minimumWorldWidth / (2f * aspect);

        float sizeByHeight =
            minimumWorldHeight / 2f;

        gameCamera.orthographicSize =
            Mathf.Max(sizeByWidth, sizeByHeight);

        Vector3 position = transform.position;
        position.y = aspect < 1f ? portraitLift : 0f;
        transform.position = position;
    }
}
