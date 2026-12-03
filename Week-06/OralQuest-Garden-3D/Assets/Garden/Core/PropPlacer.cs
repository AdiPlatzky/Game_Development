using System.Collections.Generic;
using UnityEngine;

namespace Garden.Core
{
    public enum PropKind { Tree, Bush, Flower, Rock }

    /// <summary>One thing to plant. Position is in heightmap cells.</summary>
    public struct PropInstance
    {
        public PropKind Kind;
        public Vector2 Position;
        public float Scale;
        public float YawDegrees;
        /// <summary>Random number used to pick one of several prefabs of the same kind.</summary>
        public int Variant;
    }

    /// <summary>A round area where nothing may be planted (the gate and the flower bed).</summary>
    public struct ExclusionZone
    {
        public Vector2 Center;
        public float Radius;
    }

    /// <summary>
    /// Step 4: scatters trees, bushes, flowers and rocks. Candidate positions are random but
    /// seeded, and each one is checked against height, slope, spacing and the path mask,
    /// so nothing grows on the path, on a cliff, or on top of another prop.
    /// </summary>
    public static class PropPlacer
    {
        // Spatial hash cell size, in multiples of the largest spacing: neighbours are in the 3x3 block.
        private const int NeighbourBlock = 1;
        // Step between the samples that test the clearance around a candidate position.
        private const int ClearanceStep = 1;

        public static List<PropInstance> Place(
            float[,] heights,
            float[,] pathMask,
            IReadOnlyList<Vector2> pathPoints,
            IReadOnlyList<ExclusionZone> exclusions,
            PropPlacementSettings settings,
            TerrainScale scale)
        {
            var random = new System.Random(settings.seed);
            float bucketSize = Mathf.Max(
                Mathf.Max(settings.treeSpacing, settings.bushSpacing),
                Mathf.Max(settings.flowerSpacing, settings.rockSpacing));
            var context = new Context(heights, pathMask, pathPoints, exclusions, settings, scale, random, bucketSize);

            var result = new List<PropInstance>();
            Scatter(context, PropKind.Tree, settings.treeCount, settings.treeSpacing, settings.treeMaxHeight, true, result);
            Scatter(context, PropKind.Bush, settings.bushCount, settings.bushSpacing, settings.bushMaxHeight, true, result);
            Scatter(context, PropKind.Rock, settings.rockCount, settings.rockSpacing, 1f, false, result);
            Scatter(context, PropKind.Flower, settings.flowerCount, settings.flowerSpacing, settings.flowerMaxHeight, true, result);
            return result;
        }

        private static void Scatter(Context c, PropKind kind, int count, float spacing, float maxHeight,
            bool needsGentleSlope, List<PropInstance> result)
        {
            for (int i = 0; i < count; i++)
            {
                for (int attempt = 0; attempt < c.Settings.attemptsPerProp; attempt++)
                {
                    Vector2 position = CandidatePosition(c, kind);
                    if (!IsAllowed(c, position, spacing, maxHeight, needsGentleSlope))
                        continue;
                    var prop = new PropInstance
                    {
                        Kind = kind,
                        Position = position,
                        Scale = Mathf.Lerp(c.Settings.minScale, c.Settings.maxScale, (float)c.Random.NextDouble()),
                        YawDegrees = (float)c.Random.NextDouble() * 360f,
                        Variant = c.Random.Next(int.MaxValue)
                    };
                    result.Add(prop);
                    c.Remember(position);
                    break;
                }
            }
        }

        private static Vector2 CandidatePosition(Context c, PropKind kind)
        {
            bool alongPath = kind == PropKind.Flower
                && c.PathPoints.Count > 0
                && c.Random.NextDouble() < c.Settings.flowerNearPathChance;
            if (alongPath)
            {
                Vector2 onPath = c.PathPoints[c.Random.Next(c.PathPoints.Count)];
                float angle = (float)c.Random.NextDouble() * Mathf.PI * 2f;
                float distance = Mathf.Lerp(c.Settings.flowerPathOffsetMin, c.Settings.flowerPathOffsetMax,
                    (float)c.Random.NextDouble());
                return onPath + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;
            }
            float min = c.Settings.edgeMarginCells;
            float maxX = c.Columns - 1 - c.Settings.edgeMarginCells;
            float maxY = c.Rows - 1 - c.Settings.edgeMarginCells;
            return new Vector2(
                Mathf.Lerp(min, maxX, (float)c.Random.NextDouble()),
                Mathf.Lerp(min, maxY, (float)c.Random.NextDouble()));
        }

        private static bool IsAllowed(Context c, Vector2 p, float spacing, float maxHeight, bool needsGentleSlope)
        {
            float margin = c.Settings.edgeMarginCells;
            if (p.x < margin || p.y < margin || p.x > c.Columns - 1 - margin || p.y > c.Rows - 1 - margin)
                return false;
            foreach (ExclusionZone zone in c.Exclusions)
                if (Vector2.Distance(p, zone.Center) < zone.Radius)
                    return false;
            if (HeightGrid.Sample(c.Heights, p.x, p.y) > maxHeight)
                return false;
            if (needsGentleSlope)
            {
                float slope = HeightGrid.SlopeDegrees(c.Heights, Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y),
                    c.Scale.heightMeters, c.CellMeters);
                if (slope > c.Settings.maxSlopeDegrees)
                    return false;
            }
            return !TouchesPath(c, p) && c.IsFarFromOthers(p, spacing);
        }

        /// <summary>True when any path-mask sample within the clearance radius is above the limit.</summary>
        public static bool TouchesPath(float[,] pathMask, Vector2 p, int clearanceCells, float limit)
        {
            for (int dy = -clearanceCells; dy <= clearanceCells; dy += ClearanceStep)
            {
                for (int dx = -clearanceCells; dx <= clearanceCells; dx += ClearanceStep)
                {
                    if (HeightGrid.Sample(pathMask, p.x + dx, p.y + dy) > limit)
                        return true;
                }
            }
            return false;
        }

        private static bool TouchesPath(Context c, Vector2 p) =>
            TouchesPath(c.PathMask, p, c.Settings.pathClearanceCells, c.Settings.pathMaskLimit);

        /// <summary>Remembers placed props in a grid of buckets so the spacing test is fast.</summary>
        private sealed class Context
        {
            public readonly float[,] Heights;
            public readonly float[,] PathMask;
            public readonly IReadOnlyList<Vector2> PathPoints;
            public readonly IReadOnlyList<ExclusionZone> Exclusions;
            public readonly PropPlacementSettings Settings;
            public readonly TerrainScale Scale;
            public readonly System.Random Random;
            public readonly int Columns;
            public readonly int Rows;
            public readonly float CellMeters;
            private readonly float bucketSize;
            private readonly Dictionary<Vector2Int, List<Vector2>> buckets = new Dictionary<Vector2Int, List<Vector2>>();

            public Context(float[,] heights, float[,] pathMask, IReadOnlyList<Vector2> pathPoints,
                IReadOnlyList<ExclusionZone> exclusions, PropPlacementSettings settings, TerrainScale scale,
                System.Random random, float bucketSize)
            {
                Heights = heights;
                PathMask = pathMask;
                PathPoints = pathPoints;
                Exclusions = exclusions;
                Settings = settings;
                Scale = scale;
                Random = random;
                this.bucketSize = bucketSize;
                Columns = HeightGrid.Columns(heights);
                Rows = HeightGrid.Rows(heights);
                CellMeters = scale.CellMeters(Columns);
            }

            public void Remember(Vector2 p)
            {
                Vector2Int key = Bucket(p);
                if (!buckets.TryGetValue(key, out List<Vector2> list))
                    buckets[key] = list = new List<Vector2>();
                list.Add(p);
            }

            public bool IsFarFromOthers(Vector2 p, float spacing)
            {
                Vector2Int key = Bucket(p);
                for (int dy = -NeighbourBlock; dy <= NeighbourBlock; dy++)
                {
                    for (int dx = -NeighbourBlock; dx <= NeighbourBlock; dx++)
                    {
                        if (!buckets.TryGetValue(new Vector2Int(key.x + dx, key.y + dy), out List<Vector2> others))
                            continue;
                        foreach (Vector2 other in others)
                            if (Vector2.Distance(p, other) < spacing)
                                return false;
                    }
                }
                return true;
            }

            private Vector2Int Bucket(Vector2 p) =>
                new Vector2Int(Mathf.FloorToInt(p.x / bucketSize), Mathf.FloorToInt(p.y / bucketSize));
        }
    }
}
