using System;
using UnityEngine;

namespace Garden.Core
{
    /// <summary>
    /// Thresholds for one exercise repetition. The therapist owns these values, so they are
    /// editable in the Inspector and never depend on the game level.
    /// </summary>
    [Serializable]
    public class RepetitionThresholds
    {
        [Tooltip("Jaw opening (0 to 1) that counts as an open mouth.")]
        [Range(0f, 1f)] public float openJawThreshold = 0.55f;
        [Tooltip("The lips must be at most this puckered while the mouth is open.")]
        [Range(0f, 1f)] public float openPuckerMax = 0.60f;
        [Tooltip("Lip pucker (0 to 1) that counts as puckered lips.")]
        [Range(0f, 1f)] public float puckerThreshold = 0.75f;
        [Tooltip("The jaw must be at most this open while the lips are puckered.")]
        [Range(0f, 1f)] public float puckerJawMax = 0.45f;
    }

    /// <summary>
    /// The exercise "open the mouth, then pucker the lips" as a small two-stage state machine.
    /// It has no Unity dependencies besides the thresholds, so it is unit tested.
    /// </summary>
    public class RepetitionSequence
    {
        /// <summary>What the sequence is waiting for.</summary>
        public enum Stage { WaitOpen, WaitPucker }

        private readonly RepetitionThresholds thresholds;

        public Stage Current { get; private set; } = Stage.WaitOpen;

        public RepetitionSequence(RepetitionThresholds thresholds)
        {
            this.thresholds = thresholds ?? throw new ArgumentNullException(nameof(thresholds));
        }

        /// <summary>Feeds one measurement. Returns true when a full repetition has just ended.</summary>
        public bool Feed(bool hasFace, float jawOpen, float mouthPucker)
        {
            if (!hasFace)
            {
                Current = Stage.WaitOpen;
                return false;
            }

            bool isOpen = jawOpen >= thresholds.openJawThreshold && mouthPucker <= thresholds.openPuckerMax;
            bool isPuckered = mouthPucker >= thresholds.puckerThreshold && jawOpen <= thresholds.puckerJawMax;

            if (Current == Stage.WaitOpen && isOpen)
            {
                Current = Stage.WaitPucker;
            }
            else if (Current == Stage.WaitPucker && isPuckered)
            {
                Current = Stage.WaitOpen;
                return true;
            }
            return false;
        }

        public void Reset() => Current = Stage.WaitOpen;
    }
}
