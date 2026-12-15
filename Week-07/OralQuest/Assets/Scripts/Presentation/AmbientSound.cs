using System.Collections;
using UnityEngine;

/// <summary>
/// The sound of being outside: a soft wind that never stops, and a bird that chirps every few seconds.
/// The sounds are made in code, so the game needs no audio files.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class AmbientSound : MonoBehaviour
{
    [Tooltip("The synthesized wind and chirps were found unpleasant, so they are off. Real nature recordings come instead.")]
    [SerializeField] private bool silenced = true;

    [Header("Wind")]
    [SerializeField, Range(0f, 1f)] private float windVolume = 0.12f;
    [SerializeField, Min(1f)] private float windLoopSeconds = 4f;
    [SerializeField, Range(0.001f, 1f), Tooltip("Smaller = a softer, lower wind.")]
    private float windSmoothing = 0.02f;

    [Header("Birds")]
    [SerializeField, Range(0f, 1f)] private float birdVolume = 0.12f;
    [SerializeField, Min(0.5f)] private float minSecondsBetweenBirds = 3f;
    [SerializeField, Min(0.5f)] private float maxSecondsBetweenBirds = 8f;
    [SerializeField, Min(1)] private int chirpsPerCall = 3;
    [SerializeField, Min(0.05f)] private float chirpSeconds = 0.18f;
    [SerializeField, Min(0.01f)] private float secondsBetweenChirps = 0.12f;
    [SerializeField] private Vector2 chirpStartHzRange = new Vector2(2200f, 3000f);
    [SerializeField] private Vector2 chirpEndHzRange = new Vector2(3200f, 4200f);
    [SerializeField, Min(1f)] private float vibratoHz = 28f;
    [SerializeField, Range(0f, 0.2f)] private float vibratoDepth = 0.04f;
    [SerializeField, Min(1)] private int chirpVariations = 4;
    [SerializeField] private int randomSeed = 7;

    private AudioSource windSource;
    private AudioSource birdSource;
    private AudioClip[] chirps;

    private void Awake()
    {
        if (silenced)
        {
            enabled = false;
            return;
        }
        int rate = AudioSettings.outputSampleRate;
        var random = new System.Random(randomSeed);

        windSource = GetComponent<AudioSource>();
        windSource.clip = ToClip("Wind", AmbientSynth.Wind(rate, windLoopSeconds, windSmoothing, randomSeed), rate);
        windSource.loop = true;
        windSource.volume = windVolume;
        windSource.playOnAwake = false;

        birdSource = gameObject.AddComponent<AudioSource>();
        birdSource.playOnAwake = false;
        chirps = new AudioClip[chirpVariations];
        for (int i = 0; i < chirps.Length; i++)
        {
            float start = Mathf.Lerp(chirpStartHzRange.x, chirpStartHzRange.y, (float)random.NextDouble());
            float end = Mathf.Lerp(chirpEndHzRange.x, chirpEndHzRange.y, (float)random.NextDouble());
            chirps[i] = ToClip("Chirp " + i, AmbientSynth.Chirp(rate, chirpSeconds, start, end, vibratoHz, vibratoDepth), rate);
        }
    }

    private void OnEnable()
    {
        if (windSource == null) return;
        windSource.Play();
        StartCoroutine(BirdLoop());
    }

    private void OnDisable() => StopAllCoroutines();

    private IEnumerator BirdLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minSecondsBetweenBirds, maxSecondsBetweenBirds));
            AudioClip chirp = chirps[Random.Range(0, chirps.Length)];
            for (int i = 0; i < chirpsPerCall; i++)
            {
                birdSource.PlayOneShot(chirp, birdVolume);
                yield return new WaitForSeconds(secondsBetweenChirps + chirpSeconds);
            }
        }
    }

    private static AudioClip ToClip(string name, float[] samples, int rate)
    {
        AudioClip clip = AudioClip.Create(name, samples.Length, 1, rate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
