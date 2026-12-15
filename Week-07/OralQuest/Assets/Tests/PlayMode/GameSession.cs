using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>
/// One running game for a test. The real DustLevel scene also contains the webcam and the neural
/// face tracker, which cannot run robustly in a test, so this class builds the SAME object graph
/// the scene builder creates, minus the camera, the presentation and the UI:
/// OralMovementDetector (without a FaceLandmarkDetector) + DustSpawner + WindCaster + LevelLoader +
/// SeedPuzzle, with the real Dust and Wind prefabs and the real level data. The level is chosen
/// the way the menu does it: LevelSelection.Create(index).
/// The session only LISTENS to the game's public events; the game does not know about it.
/// </summary>
public sealed class GameSession : IDisposable
{
    private const string DustPrefabPath = "Assets/Prefabs/Dust.prefab";
    private const string WindPrefabPath = "Assets/Prefabs/Wind.prefab";
    private const float SceneDepth = -0.2f;
    private const float CasterStartY = -2.6f;
    private const float PileSpacing = 1.2f;
    // The wind caster's character controller, copied from the scene.
    private const float CasterHeight = 0.5f;
    private const float CasterRadius = 0.2f;
    private const float CasterStepOffset = 0.1f;
    private const string WindFallbackMessage = "Wind animation fallback";

    private readonly GameRunOptions options;
    private readonly List<GameObject> owned = new List<GameObject>();
    private readonly List<int> clearedOrder = new List<int>();
    private LevelSelection selection;
    private bool disposed;

    public OralMovementDetector Detector { get; private set; }
    public DustSpawner Spawner { get; private set; }
    public SeedPuzzle Puzzle { get; private set; }
    public LevelLoader Loader { get; private set; }

    /// <summary>The level the game started (null until the first frame has run).</summary>
    public LevelDefinition Level { get; private set; }
    public bool Started => Level != null;

    public float SimulatedSeconds { get; private set; }
    public int RepetitionsReported { get; private set; }
    public IReadOnlyList<int> ClearedOrder => clearedOrder;
    public bool LeavesComplete { get; private set; }
    public float SecondsAtLeavesComplete { get; private set; }
    public bool PuzzleOpened { get; private set; }
    public int WrongAnswers { get; private set; }
    public int HintEvents { get; private set; }
    public bool Solved { get; private set; }
    public int WindFallbacks { get; private set; }

    public GameSession(GameRunOptions options)
    {
        this.options = options ?? throw new ArgumentNullException(nameof(options));
        Build();
    }

    // ------------------------------------------------------------------ building

    private void Build()
    {
        LevelCatalog catalog = CreateCatalog();

        // The menu does exactly this before it loads the game scene.
        selection = LevelSelection.Create(options.LevelIndex);

        GameObject caster = Own(new GameObject("WindCaster"));
        caster.transform.position = new Vector3(0f, CasterStartY, SceneDepth);
        var windCaster = caster.AddComponent<WindCaster>(); // adds the CharacterController it requires
        var controller = caster.GetComponent<CharacterController>();
        controller.radius = CasterRadius;
        controller.height = CasterHeight;
        controller.stepOffset = CasterStepOffset;

        // Both groups start inactive, so every field is wired before Awake and OnEnable run.
        GameObject manager = Own(new GameObject("DustManager"));
        manager.SetActive(false);
        manager.transform.position = new Vector3(0f, 0f, SceneDepth);
        Detector = manager.AddComponent<OralMovementDetector>();
        Spawner = manager.AddComponent<DustSpawner>();
        SetField(Spawner, "dustPrefab", LoadPrefab<GameObject>(DustPrefabPath));
        SetField(Spawner, "windPrefab", LoadPrefab<WindMover>(WindPrefabPath));
        SetField(Spawner, "windCaster", windCaster);
        SetField(Spawner, "movementDetector", Detector);

        GameObject controllers = Own(new GameObject("Controllers"));
        controllers.SetActive(false);
        Loader = controllers.AddComponent<LevelLoader>();
        SetField(Loader, "catalog", catalog);
        SetField(Loader, "spawner", Spawner);
        Puzzle = controllers.AddComponent<SeedPuzzle>();
        SetField(Puzzle, "levelLoader", Loader);
        SetField(Puzzle, "dustSpawner", Spawner);
        Puzzle.FixedRandomSeed = options.Seed;

        Subscribe();
        Application.logMessageReceived += OnLog;

        // The loader has to start first: it gives the spawner its map before the spawner's Start.
        controllers.SetActive(true);
        manager.SetActive(true);
    }

    private LevelCatalog CreateCatalog()
    {
        var catalog = ScriptableObject.CreateInstance<LevelCatalog>();
        catalog.levels = LevelDefaults.Create();
        catalog.seedPool = LevelDefaults.CreateSeedPool();

        LevelDefinition level = catalog.levels[options.LevelIndex];
        if (options.RepetitionsOverride > 0)
        {
            level.repetitions = options.RepetitionsOverride;
            level.leafPositions = Row(options.RepetitionsOverride);
        }
        if (options.SeedChoicesOverride > 0)
            level.seedChoices = options.SeedChoicesOverride;
        if (options.OverrideHint)
            level.hint = options.HintOverride;
        return catalog;
    }

    private static Vector2[] Row(int count)
    {
        var positions = new Vector2[count];
        float start = -(count - 1) * PileSpacing / 2f;
        for (int i = 0; i < count; i++)
            positions[i] = new Vector2(start + i * PileSpacing, 0f);
        return positions;
    }

    private static T LoadPrefab<T>(string path) where T : Object
    {
#if UNITY_EDITOR
        var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null) throw new InvalidOperationException("Prefab not found: " + path);
        return asset;
#else
        throw new NotSupportedException("The game tests only run in the editor.");
#endif
    }

    private GameObject Own(GameObject go)
    {
        owned.Add(go);
        return go;
    }

    /// <summary>Wires a [SerializeField] private field, the same thing the Inspector does.</summary>
    private static void SetField(object target, string name, object value)
    {
        FieldInfo field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
        if (field == null) throw new MissingFieldException(target.GetType().Name, name);
        field.SetValue(target, value);
    }

    // ------------------------------------------------------------------ listening

    private void Subscribe()
    {
        Loader.LevelStarted += OnLevelStarted;
        Detector.MovementCompleted += OnMovementCompleted;
        Spawner.LeafCleared += OnLeafCleared;
        Spawner.Completed += OnLeavesCompleted;
        Puzzle.PuzzleAvailable += OnPuzzleAvailable;
        Puzzle.WrongAnswer += OnWrongAnswer;
        Puzzle.HintChanged += OnHintChanged;
        Puzzle.Solved += OnSolved;
    }

    private void Unsubscribe()
    {
        if (Loader != null) Loader.LevelStarted -= OnLevelStarted;
        if (Detector != null) Detector.MovementCompleted -= OnMovementCompleted;
        if (Spawner != null)
        {
            Spawner.LeafCleared -= OnLeafCleared;
            Spawner.Completed -= OnLeavesCompleted;
        }
        if (Puzzle != null)
        {
            Puzzle.PuzzleAvailable -= OnPuzzleAvailable;
            Puzzle.WrongAnswer -= OnWrongAnswer;
            Puzzle.HintChanged -= OnHintChanged;
            Puzzle.Solved -= OnSolved;
        }
    }

    private void OnLevelStarted(LevelDefinition level) => Level = level;
    private void OnMovementCompleted() => RepetitionsReported++;
    private void OnLeafCleared(int index, Vector3 position) => clearedOrder.Add(index);

    private void OnLeavesCompleted()
    {
        LeavesComplete = true;
        SecondsAtLeavesComplete = SimulatedSeconds;
    }

    private void OnPuzzleAvailable() => PuzzleOpened = true;
    private void OnWrongAnswer(SeedKind seed) => WrongAnswers++;
    private void OnHintChanged() => HintEvents++;
    private void OnSolved(SeedKind seed) => Solved = true;

    private void OnLog(string condition, string stackTrace, LogType type)
    {
        if (type == LogType.Warning && condition.Contains(WindFallbackMessage))
            WindFallbacks++;
    }

    // ------------------------------------------------------------------ clock and result

    public void Advance(float deltaSeconds) => SimulatedSeconds += deltaSeconds;

    public GameRunResult BuildResult(IPlayerBot bot)
    {
        RepetitionTally tally = bot.Tally;
        return new GameRunResult
        {
            Bot = bot.Name,
            Level = options.LevelIndex,
            Seed = options.Seed,
            Completed = Solved,
            SimulatedSeconds = SimulatedSeconds,
            SecondsToLeavesCleared = LeavesComplete ? SecondsAtLeavesComplete : -1f,
            RepetitionsReported = RepetitionsReported,
            LeavesCleared = clearedOrder.Count,
            TotalLeaves = Spawner.TotalDust,
            LeavesClearedInOrder = ClearedInOrder(),
            PuzzleOpened = PuzzleOpened,
            Attempts = tally != null ? tally.Attempts : RepetitionsReported,
            MissedRepetitions = tally != null ? tally.Missed : 0,
            DoubleCountedRepetitions = tally != null ? tally.DoubleCounted : 0,
            SeedMistakes = Puzzle.WrongChoices,
            HintsUsed = Puzzle.HelpPresses,
            WindFallbacks = WindFallbacks,
        };
    }

    private bool ClearedInOrder()
    {
        for (int i = 0; i < clearedOrder.Count; i++)
            if (clearedOrder[i] != i) return false;
        return true;
    }

    // ------------------------------------------------------------------ cleanup

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;

        Application.logMessageReceived -= OnLog;
        Unsubscribe();

        // Winds and leaf piles are created by the game at run time; remove them first.
        foreach (WindMover wind in Object.FindObjectsByType<WindMover>(FindObjectsInactive.Include))
            Object.DestroyImmediate(wind.gameObject);
        if (Spawner != null)
            foreach (GameObject dust in Spawner.DustObjects)
                if (dust != null) Object.DestroyImmediate(dust);

        foreach (GameObject go in owned)
            if (go != null) Object.DestroyImmediate(go);
        owned.Clear();
        if (selection != null) Object.DestroyImmediate(selection.gameObject);
    }
}
