using Garden.Core;
using UnityEngine;

namespace Garden.Runtime
{
    /// <summary>Plays a soft chime for each completed repetition. Every repetition is one note higher.</summary>
    [RequireComponent(typeof(AudioSource))]
    public class ChimePlayer : MonoBehaviour
    {
        [Tooltip("Pitches in Hz, a gentle rising scale (C D E G A C).")]
        [SerializeField] private float[] notesHz = { 523.25f, 587.33f, 659.25f, 783.99f, 880f, 1046.5f };
        [SerializeField, Min(8000)] private int sampleRate = 44100;
        [SerializeField, Min(0.1f)] private float seconds = 1.2f;
        [SerializeField, Range(0f, 1f)] private float overtoneLevel = 0.35f;
        [SerializeField, Min(0f)] private float attackSeconds = 0.02f;
        [SerializeField, Range(0f, 1f)] private float volume = 0.35f;

        private AudioSource source;
        private AudioClip[] clips;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
            clips = new AudioClip[notesHz.Length];
            for (int i = 0; i < clips.Length; i++)
            {
                float[] samples = ChimeSynth.Generate(sampleRate, notesHz[i], seconds, overtoneLevel, attackSeconds);
                clips[i] = AudioClip.Create("Chime " + i, samples.Length, 1, sampleRate, false);
                clips[i].SetData(samples, 0);
            }
        }

        /// <param name="step">1 for the first repetition, 2 for the second, and so on.</param>
        public void Play(int step)
        {
            if (clips == null || clips.Length == 0)
                return;
            source.PlayOneShot(clips[Mathf.Abs(step - 1) % clips.Length], volume);
        }
    }
}
