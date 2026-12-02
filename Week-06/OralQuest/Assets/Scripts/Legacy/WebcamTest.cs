using UnityEngine;

public class WebcamTest : MonoBehaviour
{
    private WebCamTexture webcam;

    void Start()
    {
        if (WebCamTexture.devices.Length == 0)
        {
            Debug.LogError("No camera found!");
            return;
        }

        webcam = new WebCamTexture();
        webcam.Play();
    }

    void OnGUI()
    {
        if (webcam != null && webcam.isPlaying)
        {
            GUI.DrawTexture(
                new Rect(20, 20, 640, 480),
                webcam,
                ScaleMode.ScaleToFit
            );
        }
    }

    void OnDestroy()
    {
        if (webcam != null)
            webcam.Stop();
    }
}
