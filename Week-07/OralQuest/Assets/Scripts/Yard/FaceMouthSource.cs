using UnityEngine;

/// <summary>The mouth values of the webcam face tracker.</summary>
public class FaceMouthSource : MouthSignalSource
{
    [SerializeField] private FaceLandmarkDetector detector;

    public override MouthSignal Read()
    {
        if (detector == null || !detector.HasFace) return default;
        return new MouthSignal
        {
            hasFace = true,
            jawOpen = detector.JawOpen,
            pucker = detector.MouthPucker,
            smile = (detector.MouthSmileLeft + detector.MouthSmileRight) * 0.5f,
            jawLeft = detector.JawLeft,
            jawRight = detector.JawRight,
            lipCover = detector.LipCover,
            lipRoll = detector.LipRoll,
        };
    }
}
