using System;
using UnityEngine;

namespace Garden.Core
{
    // Every tunable of the generator lives in one of these plain serializable classes.
    // They show up in the Inspector of GardenBootstrap, so nothing is hard-coded in the algorithms.

    /// <summary>Size of the terrain in meters. All "cell" values are heightmap samples.</summary>
    [Serializable]
    public class TerrainScale
    {
        [Min(1f)] public float widthMeters = 120f;
        [Min(1f)] public float depthMeters = 120f;
        [Min(1f)] public float heightMeters = 40f;

        /// <summary>Meters between two neighbouring heightmap samples.</summary>
        public float CellMeters(int resolution) => widthMeters / (resolution - 1);
    }

    /// <summary>Shape of the random hills and the mountain ring around the garden.</summary>
    [Serializable]
    public class HeightmapSettings
    {
        [Tooltip("Heightmap samples per side. Terrain needs 2^n + 1 (129, 257, 513).")]
        [Min(17)] public int resolution = 257;
        [Tooltip("Same seed, same garden.")] public int seed = 1;
        [Tooltip("How many hills fit across the garden.")] [Min(0.1f)] public float bumpFrequency = 5f;
        [Range(1, 6)] public int octaves = 3;
        [Tooltip("How much each octave adds, compared with the one before.")]
        [Range(0f, 1f)] public float persistence = 0.5f;
        [Tooltip("How much finer each octave is, compared with the one before.")]
        [Min(1f)] public float lacunarity = 2f;
        [Tooltip("Height of the hills, as a fraction of the terrain height.")]
        [Range(0f, 1f)] public float bumpAmplitude = 0.22f;
        [Tooltip("Height of the flat ground, as a fraction of the terrain height.")]
        [Range(0f, 1f)] public float baseHeight = 0.14f;
        [Tooltip("Width of the mountain ring, as a fraction of the garden width.")]
        [Range(0.01f, 0.5f)] public float ringWidth = 0.2f;
        [Tooltip("Extra height of the mountain ring, as a fraction of the terrain height.")]
        [Range(0f, 1f)] public float ringHeight = 0.6f;
        [Tooltip("0 = a smooth wall of mountains, 1 = very uneven peaks.")]
        [Range(0f, 1f)] public float ringNoiseAmount = 0.45f;
        [Min(0.1f)] public float ringNoiseFrequency = 7f;
        [Tooltip("Perlin noise is sampled far from the origin so every seed looks different.")]
        [Min(1)] public int noiseOffsetRange = 10000;
    }

    /// <summary>How the walkable route from the gate to the flower bed is searched.</summary>
    [Serializable]
    public class PathfindingSettings
    {
        [Tooltip("Cells per side of the coarse grid. (heightmap resolution - 1) must divide by (this - 1).")]
        [Min(3)] public int coarseCells = 33;
        [Tooltip("Largest allowed height change between two neighbouring cells (fraction of terrain height).")]
        [Min(0.001f)] public float maxRisePerStep = 0.045f;
        [Tooltip("Higher = the route prefers flat ground even if it is longer.")]
        [Min(0f)] public float slopeWeight = 6f;
        [Tooltip("When no route exists the limit is multiplied by this and the search repeats.")]
        [Min(1.01f)] public float relaxFactor = 1.35f;
        [Min(0)] public int maxRelaxations = 6;
    }

    /// <summary>How the route is flattened into the terrain.</summary>
    [Serializable]
    public class CarveSettings
    {
        [Tooltip("Chaikin corner-cutting passes that round the route.")]
        [Range(0, 5)] public int smoothingIterations = 3;
        [Tooltip("Half of the flat walking strip, in heightmap cells.")]
        [Min(0.5f)] public float halfWidthCells = 4f;
        [Tooltip("Width of the slope on each side that blends back into the hills, in cells.")]
        [Min(0.5f)] public float falloffCells = 9f;
        [Tooltip("How much lower the path is than its surroundings (fraction of terrain height).")]
        [Min(0f)] public float depression = 0.004f;
        [Tooltip("Moving-average window (in route points) that makes the path climb gently.")]
        [Min(1)] public int heightSmoothingWindow = 31;
        [Tooltip("Radius of the flat pad around the gate and around the flower bed, in cells.")]
        [Min(1f)] public float padRadiusCells = 9f;
        [Min(0.5f)] public float padFalloffCells = 8f;
    }

    /// <summary>Where the gate and the flower bed are placed.</summary>
    [Serializable]
    public class LayoutSettings
    {
        [Tooltip("Cells between the mountain ring and the gate / flower bed, on the coarse grid.")]
        [Min(0)] public int insetBeyondRingCells = 2;
        [Tooltip("Smallest sideways position of the gate and the bed (0 = left edge, 1 = right edge).")]
        [Range(0f, 1f)] public float lateralMin = 0.25f;
        [Range(0f, 1f)] public float lateralMax = 0.75f;
    }

    /// <summary>How the ground texture is chosen.</summary>
    [Serializable]
    public class SplatSettings
    {
        [Tooltip("Terrain alphamap resolution (power of two).")]
        [Min(16)] public int alphamapResolution = 256;
        [Tooltip("From this slope (degrees) the grass starts to turn into rock.")]
        [Range(0f, 89f)] public float rockSlopeStartDegrees = 30f;
        [Range(0f, 89f)] public float rockSlopeEndDegrees = 46f;
        [Tooltip("Above this height (fraction of terrain height) the ground is rocky.")]
        [Range(0f, 1f)] public float rockHeightStart = 0.62f;
        [Range(0f, 1f)] public float rockHeightEnd = 0.85f;
        [Tooltip("Path mask value at which the path texture starts to show.")]
        [Range(0f, 1f)] public float pathMaskStart = 0.4f;
        [Tooltip("Path mask value at which the ground is fully path texture.")]
        [Range(0.01f, 1f)] public float pathFullMask = 0.9f;
    }

    /// <summary>How many props are scattered, and the rules they follow.</summary>
    [Serializable]
    public class PropPlacementSettings
    {
        public int seed = 1;
        [Min(0)] public int treeCount = 130;
        [Min(0)] public int bushCount = 80;
        [Min(0)] public int flowerCount = 220;
        [Min(0)] public int rockCount = 60;
        [Tooltip("Random positions tried for each prop before giving up on it.")]
        [Min(1)] public int attemptsPerProp = 15;
        [Tooltip("Minimum distance to another prop, in heightmap cells.")]
        [Min(0.1f)] public float treeSpacing = 7f;
        [Min(0.1f)] public float bushSpacing = 4f;
        [Min(0.1f)] public float flowerSpacing = 2.2f;
        [Min(0.1f)] public float rockSpacing = 6f;
        [Tooltip("Trees, bushes and flowers do not grow on slopes steeper than this.")]
        [Range(0f, 89f)] public float maxSlopeDegrees = 28f;
        [Range(0f, 1f)] public float treeMaxHeight = 0.42f;
        [Range(0f, 1f)] public float bushMaxHeight = 0.46f;
        [Range(0f, 1f)] public float flowerMaxHeight = 0.40f;
        [Tooltip("A prop is rejected when the path mask is above this value nearby.")]
        [Range(0f, 1f)] public float pathMaskLimit = 0.01f;
        [Tooltip("Cells around a prop that must be free of path.")]
        [Min(0)] public int pathClearanceCells = 3;
        [Tooltip("Cells kept free at the very edge of the terrain.")]
        [Min(0)] public int edgeMarginCells = 3;
        [Min(0.1f)] public float minScale = 0.8f;
        [Min(0.1f)] public float maxScale = 1.3f;
        [Tooltip("Chance that a flower is planted along the path instead of anywhere.")]
        [Range(0f, 1f)] public float flowerNearPathChance = 0.55f;
        [Tooltip("Distance range from the path centre for those flowers, in cells.")]
        [Min(0f)] public float flowerPathOffsetMin = 11f;
        [Min(0f)] public float flowerPathOffsetMax = 22f;
    }

    /// <summary>Distances and timings of the bird (Tzofit).</summary>
    [Serializable]
    public class BirdSettings
    {
        [Tooltip("Meters from the player at which the bird comes along.")]
        [Min(0.1f)] public float followRadius = 12f;
        [Tooltip("Meters from the player at which the bird gives up following.")]
        [Min(0.1f)] public float loseRadius = 28f;
        [Min(0f)] public float idleSeconds = 3f;
        [Min(0f)] public float wanderSeconds = 5f;
        [Min(0f)] public float restSeconds = 6f;
        [Min(0f)] public float maxFollowSeconds = 40f;
    }
}
