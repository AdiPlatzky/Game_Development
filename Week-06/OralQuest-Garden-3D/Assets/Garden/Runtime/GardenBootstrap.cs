using System.Collections.Generic;
using Garden.Core;
using UnityEngine;

namespace Garden.Runtime
{
    /// <summary>
    /// Builds one random garden: hills, route, carved path, ground texture, props, gate, flower
    /// bed, player and bird. The algorithms live in Garden.Core; this class only runs them in
    /// order and creates the Unity objects. Press R (or the button) for a new random garden.
    /// </summary>
    public class GardenBootstrap : MonoBehaviour
    {
        [Header("World")]
        [SerializeField] private TerrainScale scale = new TerrainScale();
        [SerializeField] private HeightmapSettings heightmap = new HeightmapSettings();
        [SerializeField] private PathfindingSettings pathfinding = new PathfindingSettings();
        [SerializeField] private CarveSettings carve = new CarveSettings();
        [SerializeField] private LayoutSettings layout = new LayoutSettings();
        [SerializeField] private SplatSettings splat = new SplatSettings();
        [SerializeField] private PropPlacementSettings props = new PropPlacementSettings();

        [Header("Seed")]
        [Tooltip("0 = a random garden every time the game starts.")]
        [SerializeField, Min(0)] private int startSeed;
        [SerializeField, Min(1)] private int minRandomSeed = 1;
        [SerializeField, Min(2)] private int maxRandomSeed = 100000;
        [SerializeField] private KeyCode newGardenKey = KeyCode.R;

        [Header("Assets")]
        [SerializeField] private TerrainLayer[] layers;
        [SerializeField] private Material terrainMaterial;
        [SerializeField] private GameObject[] treePrefabs;
        [SerializeField] private GameObject[] bushPrefabs;
        [SerializeField] private GameObject[] flowerPrefabs;
        [SerializeField] private GameObject[] rockPrefabs;
        [SerializeField] private GameObject gatePrefab;
        [SerializeField] private GameObject bedPrefab;

        [Header("Journey")]
        [Tooltip("Exercise repetitions needed to walk from the gate to the flower bed.")]
        [SerializeField, Min(1)] private int repetitionsToReachBed = 8;

        [Header("Scene objects")]
        [SerializeField] private GardenerWalker walker;
        [SerializeField] private ExerciseJourney journey;
        [SerializeField] private FollowCamera followCamera;
        [SerializeField] private BirdController bird;
        [SerializeField] private GardenHud hud;

        [Header("Placement (meters)")]
        [Tooltip("How far the bird starts from the gate, along the path.")]
        [SerializeField] private float birdStartAhead = 6f;
        [Tooltip("Props keep this many extra cells away from the gate and the bed, on top of the pad radius.")]
        [SerializeField, Min(0f)] private float exclusionPadding = 3f;

        private Transform worldRoot;
        private GoalBed goalBed;

        public int CurrentSeed { get; private set; }

        public Terrain CurrentTerrain { get; private set; }

        public IReadOnlyList<Vector2> LastPath { get; private set; }

        private void OnEnable()
        {
            if (hud != null)
                hud.NewGardenRequested += GenerateRandom;
        }

        private void OnDisable()
        {
            if (hud != null)
                hud.NewGardenRequested -= GenerateRandom;
        }

        private void Start()
        {
            Generate(startSeed > 0 ? startSeed : RandomSeed());
        }

        private void Update()
        {
            if (Input.GetKeyDown(newGardenKey))
                GenerateRandom();
        }

        public void GenerateRandom() => Generate(RandomSeed());

        /// <summary>Builds the whole garden for a seed. The same seed always gives the same garden.</summary>
        public void Generate(int seed)
        {
            CurrentSeed = seed;
            ClearWorld();
            worldRoot = new GameObject("Garden World").transform;
            worldRoot.SetParent(transform, false);

            // 1. Random hills and the mountain ring.
            heightmap.seed = seed;
            props.seed = seed;
            float[,] heights = HeightmapGenerator.Generate(heightmap);
            int resolution = heightmap.resolution;

            // 2. Find a walkable route from the gate to the bed on a coarse grid.
            GardenLayout plan = GardenLayoutPlanner.Plan(seed, pathfinding.coarseCells, heightmap.ringWidth, layout);
            int factor = GridDownsampler.Factor(resolution, pathfinding.coarseCells);
            var finder = new GridPathfinder(GridDownsampler.Downsample(heights, pathfinding.coarseCells), pathfinding);
            List<Vector2Int> cells = finder.FindPathRelaxing(plan.Gate, plan.Bed, out _);
            if (cells == null)
            {
                Debug.LogWarning("No walkable route found; using a straight path.", this);
                cells = new List<Vector2Int> { plan.Gate, plan.Bed };
            }
            List<Vector2> path = PathSmoother.Chaikin(PathSmoother.ToHeightmapCoordinates(cells, factor), carve.smoothingIterations);
            LastPath = path;

            // 3. Carve the path and level a pad at each end.
            float[,] mask = PathCarver.Carve(heights, path, carve);
            Vector2 gateCell = path[0];
            Vector2 bedCell = path[path.Count - 1];
            PathCarver.FlattenDisc(heights, mask, gateCell, carve.padRadiusCells, carve.padFalloffCells);
            PathCarver.FlattenDisc(heights, mask, bedCell, carve.padRadiusCells, carve.padFalloffCells);

            // 4. Paint the ground and build the terrain.
            float[,,] alphamap = SplatMapBuilder.Build(heights, mask, splat, scale);
            CurrentTerrain = TerrainFactory.Create(heights, alphamap, layers, scale, terrainMaterial, worldRoot);
            Physics.SyncTransforms();   // make the new terrain collider known to physics right away

            // 5. Scatter trees, bushes, rocks and flowers.
            float keepClear = carve.padRadiusCells + exclusionPadding;
            var exclusions = new List<ExclusionZone>
            {
                new ExclusionZone { Center = gateCell, Radius = keepClear },
                new ExclusionZone { Center = bedCell, Radius = keepClear }
            };
            List<PropInstance> placed = PropPlacer.Place(heights, mask, path, exclusions, props, scale);
            var spawner = new PropSpawner(treePrefabs, bushPrefabs, flowerPrefabs, rockPrefabs);
            Transform propRoot = new GameObject("Props").transform;
            propRoot.SetParent(worldRoot, false);
            spawner.Spawn(placed, CurrentTerrain, resolution, propRoot);
            if (Application.isPlaying)
                StaticBatchingUtility.Combine(propRoot.gameObject);

            // 6. Gate, flower bed, the exercise journey, the bird.
            Vector3 gate = TerrainSpace.CellToWorld(CurrentTerrain, resolution, gateCell);
            Vector3 bed = TerrainSpace.CellToWorld(CurrentTerrain, resolution, bedCell);
            var route = new RoutePath(ToGroundPoints(path, resolution));
            route.Evaluate(0f, out _, out Vector2 firstDirection);
            float yaw = Mathf.Atan2(firstDirection.x, firstDirection.y) * Mathf.Rad2Deg;
            Instantiate(gatePrefab, gate, Quaternion.Euler(0f, yaw, 0f), worldRoot);
            GameObject bedObject = Instantiate(bedPrefab, bed, Quaternion.identity, worldRoot);
            goalBed = bedObject.GetComponent<GoalBed>();

            journey.Begin(route, repetitionsToReachBed, CurrentTerrain);
            followCamera.SetTarget(walker.transform);
            followCamera.Snap(yaw);
            route.Evaluate(birdStartAhead, out Vector2 birdSpot, out _);
            bird.Setup(CurrentTerrain, walker.transform, new Vector3(birdSpot.x, 0f, birdSpot.y));

            if (goalBed != null)
            {
                goalBed.Watch(walker.transform);
                goalBed.Reached += OnGoalReached;
            }
            if (hud != null)
            {
                hud.ShowSeed(seed);
                hud.HideMessage();
            }
        }

        private void OnGoalReached()
        {
            if (hud != null)
                hud.ShowGoalMessage();
        }

        /// <summary>The path as points on the ground (world x and z), in meters.</summary>
        private List<Vector2> ToGroundPoints(IReadOnlyList<Vector2> cells, int resolution)
        {
            var points = new List<Vector2>(cells.Count);
            foreach (Vector2 cell in cells)
            {
                Vector3 world = TerrainSpace.CellToWorld(CurrentTerrain, resolution, cell);
                points.Add(new Vector2(world.x, world.z));
            }
            return points;
        }

        private int RandomSeed() => Random.Range(minRandomSeed, maxRandomSeed);

        private void ClearWorld()
        {
            if (goalBed != null)
                goalBed.Reached -= OnGoalReached;
            goalBed = null;
            if (worldRoot == null)
                return;
            if (CurrentTerrain != null && CurrentTerrain.terrainData != null)
                Release(CurrentTerrain.terrainData);
            Release(worldRoot.gameObject);
            worldRoot = null;
        }

        // Destroy() does not work in edit mode, which the build tool and screenshot tool use.
        private static void Release(Object target)
        {
            if (Application.isPlaying)
                Destroy(target);
            else
                DestroyImmediate(target);
        }
    }
}
