using UnityEngine;

public class OralMovementDetector : MonoBehaviour
{
    [SerializeField] private FaceLandmarkDetector detector;
    [SerializeField] private DustSpawner dustSpawner;

    [Header("Movement Thresholds")]
    [SerializeField] private float openJawThreshold = 0.55f;
    [SerializeField] private float openPuckerMax = 0.60f;
    [SerializeField] private float puckerThreshold = 0.75f;
    [SerializeField] private float puckerJawMax = 0.45f;

    private enum State
    {
        WaitOpen,
        WaitPucker
    }

    private State state = State.WaitOpen;

    void Update()
    {
        if (detector == null || dustSpawner == null)
            return;

        if (!detector.HasFace)
        {
            state = State.WaitOpen;
            return;
        }

        float jaw = detector.JawOpen;
        float pucker = detector.MouthPucker;

        bool isOpen = jaw >= openJawThreshold
                   && pucker <= openPuckerMax;

        bool isPuckered = pucker >= puckerThreshold
                       && jaw <= puckerJawMax;

        if (state == State.WaitOpen && isOpen)
        {
            state = State.WaitPucker;
        }
        else if (state == State.WaitPucker && isPuckered)
        {
            state = State.WaitOpen;
            dustSpawner.Blow();
        }
    }
}
