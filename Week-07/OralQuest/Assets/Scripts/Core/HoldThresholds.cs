using System;
using UnityEngine;

/// <summary>Thresholds for the hold chores. The therapist owns these values.</summary>
[Serializable]
public class HoldThresholds
{
    [Tooltip("Jaw opening (0 to 1) that counts as an open mouth (chicks).")]
    [Range(0f, 1f)] public float openJawThreshold = 0.55f;
    [Tooltip("Smile (0 to 1) that counts as a wide smile (sun).")]
    [Range(0f, 1f)] public float smileThreshold = 0.60f;
}
