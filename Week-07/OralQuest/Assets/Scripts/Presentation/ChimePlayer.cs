using UnityEngine;

/// <summary>
/// The sounds of a level, from real recordings: a soft rustle for every cleared leaf and a wind chime when
/// the garden blooms.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class ChimePlayer : MonoBehaviour
{
    [SerializeField] private DustSpawner spawner;
    [SerializeField] private SeedPuzzle puzzle;
    [SerializeField] private AudioClip leafClip;
    [SerializeField] private AudioClip solvedClip;
    [SerializeField, Range(0f, 1f)] private float volume = 0.45f;

    private AudioSource source;

    private void Awake() => source = GetComponent<AudioSource>();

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

    private void OnLeafCleared(int index, Vector3 position) => Play(leafClip);

    private void OnSolved(SeedKind seed) => Play(solvedClip);

    private void Play(AudioClip clip)
    {
        if (clip != null) source.PlayOneShot(clip, volume);
    }
}
