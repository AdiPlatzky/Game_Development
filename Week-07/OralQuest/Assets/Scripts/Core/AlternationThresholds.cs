using System;
using UnityEngine;

/// <summary>Thresholds for the bee chore (smile, then pucker). The therapist owns these values.</summary>
[Serializable]
public class AlternationThresholds
{
    [Tooltip("Smile (0 to 1) that counts as a smile.")]
    [Range(0f, 1f)] public float smileThreshold = 0.60f;
    [Tooltip("The lips must be at most this puckered while smiling.")]
    [Range(0f, 1f)] public float smilePuckerMax = 0.40f;
    [Tooltip("Lip pucker (0 to 1) that counts as puckered lips.")]
    [Range(0f, 1f)] public float puckerThreshold = 0.75f;
    [Tooltip("The smile must be at most this strong while the lips are puckered.")]
    [Range(0f, 1f)] public float puckerSmileMax = 0.40f;
    [Tooltip("The jaw must be at most this open while the lips are puckered.")]
    [Range(0f, 1f)] public float puckerJawMax = 0.45f;
}
