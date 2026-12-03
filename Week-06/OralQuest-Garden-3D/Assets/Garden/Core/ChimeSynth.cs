using UnityEngine;

namespace Garden.Core
{
    /// <summary>
    /// Makes the soft "well done" chime from maths, so the game needs no audio files:
    /// a pure tone plus a quieter octave above it, fading out smoothly.
    /// </summary>
    public static class ChimeSynth
    {
        /// <param name="sampleRate">Samples per second, for example 44100.</param>
        /// <param name="frequencyHz">Pitch of the main tone.</param>
        /// <param name="seconds">Length of the sound.</param>
        /// <param name="overtoneLevel">Loudness of the octave above, 0 to 1.</param>
        /// <param name="attackSeconds">Fade-in time that avoids a click at the start.</param>
        public static float[] Generate(int sampleRate, float frequencyHz, float seconds, float overtoneLevel, float attackSeconds)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(sampleRate * seconds));
            var samples = new float[count];
            float normalizer = 1f / (1f + overtoneLevel);
            for (int i = 0; i < count; i++)
            {
                float time = i / (float)sampleRate;
                float fadeIn = attackSeconds > 0f ? Mathf.Clamp01(time / attackSeconds) : 1f;
                float fadeOut = 1f - time / seconds;
                float envelope = fadeIn * fadeOut * fadeOut;
                float tone = Mathf.Sin(2f * Mathf.PI * frequencyHz * time)
                    + overtoneLevel * Mathf.Sin(4f * Mathf.PI * frequencyHz * time);
                samples[i] = tone * normalizer * envelope;
            }
            return samples;
        }
    }
}
