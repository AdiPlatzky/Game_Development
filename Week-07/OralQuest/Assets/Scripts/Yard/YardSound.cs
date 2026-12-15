using UnityEngine;

/// <summary>
/// The sounds of the work, from real recordings: steps while the gardener walks, the tool while the patient
/// moves, and a soft wind chime when a job is done. Between them only the birds are heard.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class YardSound : MonoBehaviour
{
    [SerializeField] private YardSession session;
    [SerializeField] private AudioClip[] steps = new AudioClip[0];
    [SerializeField] private AudioClip[] dig = new AudioClip[0];
    [SerializeField] private AudioClip[] sow = new AudioClip[0];
    [SerializeField] private AudioClip[] water = new AudioClip[0];
    [SerializeField] private AudioClip[] snip = new AudioClip[0];
    [SerializeField] private AudioClip[] leaves = new AudioClip[0];
    [SerializeField] private AudioClip done;
    [SerializeField, Tooltip("The bird answers every successful whistle.")]
    private AudioClip[] chirp = new AudioClip[0];
    [SerializeField, Range(0f, 1f)] private float chirpVolume = 0.7f;

    [Header("How loud and how often")]
    [SerializeField, Range(0f, 1f)] private float stepVolume = 0.25f;
    [SerializeField, Range(0f, 1f)] private float workVolume = 0.55f;
    [SerializeField, Range(0f, 1f)] private float doneVolume = 0.5f;
    [SerializeField, Min(0.1f)] private float secondsBetweenSteps = 0.42f;
    [SerializeField, Min(0.1f)] private float secondsBetweenWork = 0.9f;

    private AudioSource source;
    private float shownProgress, nextStep, nextWork;

    private void Awake() => source = GetComponent<AudioSource>();

    private void OnEnable()
    {
        session.WalkStarted += OnWalkStarted;
        session.ProgressChanged += OnProgressChanged;
        session.StageCompleted += OnStageCompleted;
    }

    private void OnDisable()
    {
        session.WalkStarted -= OnWalkStarted;
        session.ProgressChanged -= OnProgressChanged;
        session.StageCompleted -= OnStageCompleted;
    }

    private void Update()
    {
        if (session.Current != YardSession.Phase.Walking || Time.time < nextStep) return;
        nextStep = Time.time + secondsBetweenSteps;
        Play(steps, stepVolume);
    }

    private void OnWalkStarted(GardeningStage stage) => shownProgress = 0f;

    private void OnProgressChanged(float progress)
    {
        bool forward = progress > shownProgress;
        shownProgress = progress;
        // Every repetition is answered, however quick.
        if (forward && session.Stage == GardeningStage.Whistle) Play(chirp, chirpVolume);
        if (!forward || Time.time < nextWork) return;
        nextWork = Time.time + secondsBetweenWork;
        Play(ClipsOf(session.Stage), workVolume);
    }

    private void OnStageCompleted(GardeningStage stage)
    {
        // The choices have no movement, so their sound comes when they are made.
        if (stage == GardeningStage.Sow) Play(sow, workVolume);
        else if (stage == GardeningStage.Design) Play(dig, workVolume);
        if (done != null) source.PlayOneShot(done, doneVolume);
    }

    private AudioClip[] ClipsOf(GardeningStage stage)
    {
        switch (stage)
        {
            case GardeningStage.Water: return water;
            case GardeningStage.Prune: return snip;
            case GardeningStage.Sweep: return leaves;
            case GardeningStage.Grow: return leaves;
            case GardeningStage.TreeRight: return leaves;
            case GardeningStage.TreeLeft: return leaves;
            case GardeningStage.FeedDuck: return water;
            // Whistling has no tool: the bird's answer is played by itself.
            case GardeningStage.Whistle: return System.Array.Empty<AudioClip>();
            default: return dig;
        }
    }

    private void Play(AudioClip[] clips, float volume)
    {
        if (clips.Length > 0) source.PlayOneShot(clips[Random.Range(0, clips.Length)], volume);
    }
}
