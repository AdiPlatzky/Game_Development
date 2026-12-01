using System;
using UnityEngine;

public class OralMovementDetector : MonoBehaviour
{
    [SerializeField] private FaceLandmarkDetector detector;

    [Header("Movement Thresholds")]
    [SerializeField] private float openJawThreshold = 0.55f;
    [SerializeField] private float openPuckerMax = 0.60f;
    [SerializeField] private float puckerThreshold = 0.75f;
    [SerializeField] private float puckerJawMax = 0.45f;

    public event Action MovementCompleted;

    private enum State { WaitOpen, WaitPucker }
    private State state = State.WaitOpen;

    private void Update()
    {
        if (detector == null || !detector.HasFace)
        {
            state = State.WaitOpen;
            return;
        }

        float jaw = detector.JawOpen;
        float pucker = detector.MouthPucker;
        bool isOpen = jaw >= openJawThreshold && pucker <= openPuckerMax;
        bool isPuckered = pucker >= puckerThreshold && jaw <= puckerJawMax;

        if (state == State.WaitOpen && isOpen)
            state = State.WaitPucker;
        else if (state == State.WaitPucker && isPuckered)
        {
            state = State.WaitOpen;
            MovementCompleted?.Invoke();
        }
    }

    private void OnDisable()
    {
        state = State.WaitOpen;
    }
}
