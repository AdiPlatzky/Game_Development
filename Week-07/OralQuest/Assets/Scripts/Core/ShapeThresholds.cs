using System;
using UnityEngine;

/// <summary>
/// Thresholds for the jaw and lip shapes. The therapist owns these values. They were set from one camera
/// test with one healthy person (Docs/Assignment7/camera-test.md), not with patients.
/// </summary>
[Serializable]
public class ShapeThresholds
{
    [Tooltip("Jaw to one side (0 to 1). The camera cannot tell it apart from the lips moving sideways.")]
    [Range(0f, 1f)] public float jawSideThreshold = 0.30f;
    [Tooltip("Upper lip pressed over the lower one.")]
    [Range(0f, 1f)] public float lipCoverThreshold = 0.20f;
    [Tooltip("Lips rolled in.")]
    [Range(0f, 1f)] public float lipsInThreshold = 0.50f;
    [Tooltip("Lips out again.")]
    [Range(0f, 1f)] public float lipsOutThreshold = 0.20f;
    [Tooltip("Jaw opening below this counts as a closed mouth.")]
    [Range(0f, 1f)] public float closedJawMax = 0.30f;
}
