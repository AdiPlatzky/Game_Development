using Garden.Core;
using UnityEngine;

namespace Garden.Runtime
{
    /// <summary>
    /// The heart of the game: a completed exercise repetition (camera, button or Space key) walks the
    /// gardener to the next waypoint, makes the bird react, plays a chime and updates the counter.
    /// Without a repetition, nothing moves.
    /// </summary>
    public class ExerciseJourney : MonoBehaviour
    {
        [Header("Input sources")]
        [Tooltip("Face tracking. May be empty or have no camera: the button and the key still work.")]
        [SerializeField] private OralMovementDetector detector;
        [SerializeField] private KeyCode manualKey = KeyCode.Space;

        [Header("Reactions")]
        [SerializeField] private GardenerWalker walker;
        [SerializeField] private BirdController bird;
        [SerializeField] private ChimePlayer chime;
        [SerializeField] private GardenHud hud;

        [Header("Prompts")]
        [SerializeField] private string openPrompt = "פתחו את הפה לאט";
        [SerializeField] private string puckerPrompt = "עכשיו כווצו את השפתיים";

        private RoutePath route;
        private JourneyProgress progress;

        public JourneyProgress Progress => progress;

        public float WalkerTarget { get; private set; }

        private void OnEnable()
        {
            if (detector != null)
            {
                detector.MovementCompleted += OnRepetition;
                detector.StageChanged += OnStage;
            }
            if (hud != null)
                hud.ManualRepetitionRequested += ReportManualRepetition;
        }

        private void OnDisable()
        {
            if (detector != null)
            {
                detector.MovementCompleted -= OnRepetition;
                detector.StageChanged -= OnStage;
            }
            if (hud != null)
                hud.ManualRepetitionRequested -= ReportManualRepetition;
        }

        private void Update()
        {
            if (Input.GetKeyDown(manualKey))
                ReportManualRepetition();
        }

        /// <summary>Starts a new journey of <paramref name="repetitions"/> repetitions along <paramref name="newRoute"/>.</summary>
        public void Begin(RoutePath newRoute, int repetitions, Terrain terrain)
        {
            route = newRoute;
            progress = new JourneyProgress(repetitions);
            walker.Begin(route, terrain);
            WalkerTarget = walker.DistanceWalked;
            if (hud != null)
            {
                hud.ShowProgress(0, repetitions);
                hud.ShowPrompt(openPrompt);
            }
        }

        /// <summary>For people without a camera: counts exactly like a detected repetition.</summary>
        public void ReportManualRepetition()
        {
            if (detector != null)
                detector.ReportManualRepetition();
            else
                OnRepetition();
        }

        private void OnRepetition()
        {
            if (progress == null || !progress.Register())
                return;
            WalkerTarget = route.WaypointDistance(progress.Completed, progress.Total, walker.StartOffsetMeters);
            walker.WalkTo(WalkerTarget);
            if (bird != null)
                bird.React();
            if (chime != null)
                chime.Play(progress.Completed);
            if (hud == null)
                return;
            hud.ShowProgress(progress.Completed, progress.Total);
            hud.ShowPrompt(progress.IsComplete ? string.Empty : openPrompt);
        }

        private void OnStage(RepetitionSequence.Stage stage)
        {
            if (progress == null || progress.IsComplete || hud == null)
                return;
            hud.ShowPrompt(stage == RepetitionSequence.Stage.WaitPucker ? puckerPrompt : openPrompt);
        }
    }
}
