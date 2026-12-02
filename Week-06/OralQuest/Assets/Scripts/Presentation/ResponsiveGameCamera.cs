using UnityEngine;

[RequireComponent(typeof(Camera))]
public class ResponsiveGameCamera : MonoBehaviour
{
    [SerializeField] private float minimumWorldWidth = 6f;
    [SerializeField] private float minimumWorldHeight = 8f;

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
    }
}
