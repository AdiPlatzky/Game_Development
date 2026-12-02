using UnityEngine;
using System.Collections;

#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

/// <summary>
/// Opens the front camera for face tracking. A missing camera or a denied permission is not an
/// error: the game stays playable with the manual "עשיתי" button.
/// </summary>
public class DeviceCameraController : MonoBehaviour
{
    [SerializeField] private bool showPreview = true;
    [Header("Camera request")]
    [SerializeField, Min(64)] private int requestedWidth = 640;
    [SerializeField, Min(64)] private int requestedHeight = 480;
    [SerializeField, Min(1)] private int requestedFps = 30;

    private WebCamTexture webcam;

    public WebCamTexture CameraTexture => webcam;

    IEnumerator Start()
    {
#if UNITY_WEBGL && !UNITY_EDITOR

        yield return Application.RequestUserAuthorization(
            UserAuthorization.WebCam
        );

        if (!Application.HasUserAuthorization(
            UserAuthorization.WebCam))
        {
            Debug.LogWarning("Camera permission denied. Use the manual button.");
            yield break;
        }

#elif UNITY_ANDROID && !UNITY_EDITOR

        if (!Permission.HasUserAuthorizedPermission(
            Permission.Camera))
        {
            var callbacks = new PermissionCallbacks();

            callbacks.PermissionGranted += permission =>
            {
                if (this != null && isActiveAndEnabled)
                    InitializeCamera();
            };

            callbacks.PermissionDenied += permission =>
            {
                Debug.LogWarning("Camera permission denied. Use the manual button.");
            };

            Permission.RequestUserPermission(
                Permission.Camera, callbacks
            );

            yield break;
        }

#endif

        InitializeCamera();
        yield break;
    }

    private void InitializeCamera()
    {
        WebCamDevice[] devices = WebCamTexture.devices;

        if (devices.Length == 0)
        {
            Debug.LogWarning("No camera found. Use the manual button.");
            return;
        }

        string cameraName = devices[0].name;

        // Prefer the front-facing camera
        foreach (WebCamDevice device in devices)
        {
            if (device.isFrontFacing)
            {
                cameraName = device.name;
                break;
            }
        }

        webcam = new WebCamTexture(
            cameraName, requestedWidth, requestedHeight, requestedFps
        );

        webcam.Play();

        Debug.Log("Camera requested: " + cameraName);
    }

    void OnGUI()
    {
        if (!showPreview || webcam == null || !webcam.isPlaying)
        {
            return;
        }

        GUI.DrawTexture(
            new Rect(
                0, 0, Screen.width, Screen.height
            ),
            webcam,
            ScaleMode.ScaleToFit
        );
    }

    void OnDestroy()
    {
        if (webcam != null)
        {
            webcam.Stop();
            Destroy(webcam);
        }
    }
}
