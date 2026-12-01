using UnityEngine;
using System.Collections;

#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

public class DeviceCameraController : MonoBehaviour
{
    private WebCamTexture webcam;

    public WebCamTexture CameraTexture => webcam;
    [SerializeField] private bool showPreview = true;

    IEnumerator Start()
    {
#if UNITY_WEBGL && !UNITY_EDITOR

        yield return Application.RequestUserAuthorization(
            UserAuthorization.WebCam
        );

        if (!Application.HasUserAuthorization(
            UserAuthorization.WebCam))
        {
            Debug.LogError("Camera permission denied.");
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
                Debug.LogError("Camera permission denied.");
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
            Debug.LogError("No camera found.");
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
            cameraName, 640, 480, 30
        );

        webcam.Play();

        Debug.Log("Camera requested: " + cameraName);
    }

    void OnGUI()
    {
        if (!showPreview)
        {
            return;
        }
            ;

        if (webcam != null && webcam.isPlaying)
        {
            GUI.DrawTexture(
                new Rect(
                    0, 0, Screen.width, Screen.height
                ),
                webcam,
                ScaleMode.ScaleToFit
            );
        }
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
