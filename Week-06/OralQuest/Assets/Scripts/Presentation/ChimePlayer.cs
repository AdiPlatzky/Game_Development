using UnityEngine;

/// <summary>
/// Soft bell sounds made from sine waves in code (no audio files): one note for every cleared leaf,
/// rising along a calm pentatonic scale, and a chord when the garden blooms.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class ChimePlayer : MonoBehaviour
{
    [SerializeField] private DustSpawner spawner;
    [SerializeField] private SeedPuzzle puzzle;
    [SerializeField] private float[] scaleHz = { 261.6f, 293.7f, 329.6f, 392f, 440f, 523.3f };
    [SerializeField, Range(0f, 1f)] private float volume = 0.5f;
    [SerializeField, Min(0.1f)] private float noteSeconds = 0.9f;
    [SerializeField, Min(1f)] private float decay = 4f;

    private AudioSource source;
    private AudioClip[] notes;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        notes = new AudioClip[scaleHz.Length];
        for (int i = 0; i < notes.Length; i++) notes[i] = MakeBell(scaleHz[i]);
    }

    private void OnEnable()
    {
        spawner.LeafCleared += OnLeafCleared;
        puzzle.Solved += OnSolved;
    }

    private void OnDisable()
    {
        spawner.LeafCleared -= OnLeafCleared;
        puzzle.Solved -= OnSolved;
    }

    private void OnLeafCleared(int index, Vector3 position) => Play(index % notes.Length);

    private void OnSolved(SeedKind seed)
    {
        // A chord: all the notes of the first half of the scale together.
        for (int i = 0; i < notes.Length; i += 2) Play(i);
    }

    private void Play(int noteIndex) => source.PlayOneShot(notes[noteIndex], volume);

    private AudioClip MakeBell(float hz)
    {
        int rate = AudioSettings.outputSampleRate;
        var samples = new float[Mathf.CeilToInt(rate * noteSeconds)];
        for (int i = 0; i < samples.Length; i++)
        {
            float time = (float)i / rate;
            samples[i] = Mathf.Sin(2f * Mathf.PI * hz * time) * Mathf.Exp(-decay * time);
        }
        AudioClip clip = AudioClip.Create("Bell " + hz, samples.Length, 1, rate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
