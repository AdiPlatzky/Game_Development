using UnityEngine;

/// <summary>
/// Builds the outdoor sounds as lists of samples: soft wind and a short bird chirp.
/// Pure maths with a seed, so the output is predictable and unit tested.
/// </summary>
public static class AmbientSynth
{
    private const float TwoPi = 2f * Mathf.PI;

    /// <summary>
    /// Soft wind: noise that is smoothed so only the low rumble stays. The loop is cross-faded
    /// at the ends so it repeats without a click.
    /// </summary>
    public static float[] Wind(int sampleRate, float seconds, float smoothing, int randomSeed)
    {
        int count = Mathf.Max(2, Mathf.CeilToInt(sampleRate * seconds));
        var random = new System.Random(randomSeed);
        var samples = new float[count];
        float smoothed = 0f;
        float gain = Mathf.Clamp01(smoothing);
        for (int i = 0; i < count; i++)
        {
            float noise = (float)(random.NextDouble() * 2.0 - 1.0);
            // One-pole low-pass filter: a smaller "gain" keeps only the slower changes.
            smoothed += gain * (noise - smoothed);
            samples[i] = smoothed;
        }
        Normalize(samples);
        CrossFadeLoop(samples, Mathf.Min(count / 4, sampleRate / 2));
        return samples;
    }

    /// <summary>A bird chirp: a quick rising whistle with a little vibrato and a soft start and end.</summary>
    public static float[] Chirp(int sampleRate, float seconds, float startHz, float endHz, float vibratoHz, float vibratoDepth)
    {
        int count = Mathf.Max(2, Mathf.CeilToInt(sampleRate * seconds));
        var samples = new float[count];
        float phase = 0f;
        for (int i = 0; i < count; i++)
        {
            float progress = (float)i / (count - 1);
            float hz = Mathf.Lerp(startHz, endHz, progress);
            hz *= 1f + vibratoDepth * Mathf.Sin(TwoPi * vibratoHz * progress * seconds);
            phase += TwoPi * hz / sampleRate;
            // Sine-shaped envelope: silent at both ends, loudest in the middle.
            samples[i] = Mathf.Sin(phase) * Mathf.Sin(Mathf.PI * progress);
        }
        return samples;
    }

    private static void Normalize(float[] samples)
    {
        float peak = 0f;
        foreach (float sample in samples) peak = Mathf.Max(peak, Mathf.Abs(sample));
        if (peak <= Mathf.Epsilon) return;
        for (int i = 0; i < samples.Length; i++) samples[i] /= peak;
    }

    /// <summary>Blends the end of the clip into its start so that repeating it has no jump.</summary>
    private static void CrossFadeLoop(float[] samples, int fadeLength)
    {
        for (int i = 0; i < fadeLength; i++)
        {
            float weight = (float)i / fadeLength;
            int tail = samples.Length - fadeLength + i;
            samples[tail] = samples[tail] * (1f - weight) + samples[i] * weight;
        }
    }
}
