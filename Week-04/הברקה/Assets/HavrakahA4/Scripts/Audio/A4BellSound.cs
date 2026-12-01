using UnityEngine;

/// <summary>Synthesizes and plays the alarm bell sound, so no audio file is needed.</summary>
[RequireComponent(typeof(AudioSource))]
public sealed class A4BellSound : MonoBehaviour
{
    [SerializeField] private A4BellCollision bell;
    [SerializeField, Min(50f)] private float pitch = 520f;
    [SerializeField, Min(0.2f)] private float duration = 2.5f;
    [SerializeField, Range(0f, 1f)] private float volume = 0.6f;

    private AudioClip clip;

    public void Configure(A4BellCollision alarm) => bell = alarm;

    private void Awake() => clip = CreateClip();

    private void OnEnable()
    {
        if (bell != null) bell.BellRang += Ring;
    }

    private void OnDisable()
    {
        if (bell != null) bell.BellRang -= Ring;
    }

    private void Ring(float speed, int contacts) => GetComponent<AudioSource>().PlayOneShot(clip, volume);

    private AudioClip CreateClip()
    {
        const int rate = 44100;
        var samples = new float[Mathf.CeilToInt(rate * duration)];
        // A bell has partials that are not whole multiples of its base tone.
        float[] partials = { 1f, 2.0f, 2.76f, 5.4f };
        for (int i = 0; i < samples.Length; i++)
        {
            float time = i / (float)rate;
            float value = 0f;
            for (int p = 0; p < partials.Length; p++)
                value += Mathf.Sin(2f * Mathf.PI * pitch * partials[p] * time)
                         * Mathf.Exp(-time * (1.6f + p)) / (p + 1);
            samples[i] = value * 0.5f;
        }
        AudioClip result = AudioClip.Create("AlarmBell", samples.Length, 1, rate, false);
        result.SetData(samples, 0);
        return result;
    }
}
