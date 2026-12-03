using System.Collections.Generic;
using UnityEngine;

namespace Garden.Core
{
    /// <summary>
    /// Step 3: carves the route into the terrain. Along the path the ground becomes a gently
    /// climbing strip; beside it the strip blends smoothly back into the hills (smoothstep falloff).
    /// The returned mask (0 = untouched, 1 = path) is later used to paint the path texture
    /// and to keep trees and rocks off the path.
    /// </summary>
    public static class PathCarver
    {
        /// <summary>Lowers or raises the heights along <paramref name="path"/>. Points are in heightmap cells.</summary>
        public static float[,] Carve(float[,] heights, IReadOnlyList<Vector2> path, CarveSettings settings)
        {
            int columns = HeightGrid.Columns(heights);
            int rows = HeightGrid.Rows(heights);
            var mask = new float[rows, columns];
            if (path.Count < 2)
                return mask;

            float[] pathHeights = SmoothedPathHeights(heights, path, settings.heightSmoothingWindow);
            float reach = settings.halfWidthCells + settings.falloffCells;
            var target = new float[rows, columns];

            for (int i = 0; i < path.Count - 1; i++)
            {
                Vector2 a = path[i];
                Vector2 b = path[i + 1];
                int minX = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, b.x) - reach));
                int maxX = Mathf.Min(columns - 1, Mathf.CeilToInt(Mathf.Max(a.x, b.x) + reach));
                int minY = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, b.y) - reach));
                int maxY = Mathf.Min(rows - 1, Mathf.CeilToInt(Mathf.Max(a.y, b.y) + reach));

                for (int y = minY; y <= maxY; y++)
                {
                    for (int x = minX; x <= maxX; x++)
                    {
                        float along = ProjectOnSegment(new Vector2(x, y), a, b, out float distance);
                        if (distance > reach)
                            continue;
                        float weight = distance <= settings.halfWidthCells
                            ? 1f
                            : Mathf.SmoothStep(1f, 0f, (distance - settings.halfWidthCells) / settings.falloffCells);
                        if (weight <= mask[y, x])
                            continue;
                        mask[y, x] = weight;
                        target[y, x] = Mathf.Lerp(pathHeights[i], pathHeights[i + 1], along) - settings.depression * weight;
                    }
                }
            }

            for (int y = 0; y < rows; y++)
                for (int x = 0; x < columns; x++)
                    if (mask[y, x] > 0f)
                        heights[y, x] = Mathf.Clamp01(Mathf.Lerp(heights[y, x], target[y, x], mask[y, x]));
            return mask;
        }

        /// <summary>
        /// Levels a round pad (for the gate and the flower bed) to the height at its centre.
        /// The mask is raised to the pad weight so props stay off the pad as well.
        /// </summary>
        public static void FlattenDisc(float[,] heights, float[,] mask, Vector2 center, float radius, float falloff)
        {
            int columns = HeightGrid.Columns(heights);
            int rows = HeightGrid.Rows(heights);
            float level = HeightGrid.Sample(heights, center.x, center.y);
            float reach = radius + falloff;
            int minX = Mathf.Max(0, Mathf.FloorToInt(center.x - reach));
            int maxX = Mathf.Min(columns - 1, Mathf.CeilToInt(center.x + reach));
            int minY = Mathf.Max(0, Mathf.FloorToInt(center.y - reach));
            int maxY = Mathf.Min(rows - 1, Mathf.CeilToInt(center.y + reach));

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    if (distance > reach)
                        continue;
                    float weight = distance <= radius
                        ? 1f
                        : Mathf.SmoothStep(1f, 0f, (distance - radius) / falloff);
                    heights[y, x] = Mathf.Lerp(heights[y, x], level, weight);
                    mask[y, x] = Mathf.Max(mask[y, x], weight);
                }
            }
        }

        /// <summary>Terrain height under each path point, averaged over a window so the path has no steps.</summary>
        private static float[] SmoothedPathHeights(float[,] heights, IReadOnlyList<Vector2> path, int window)
        {
            var raw = new float[path.Count];
            for (int i = 0; i < raw.Length; i++)
                raw[i] = HeightGrid.Sample(heights, path[i].x, path[i].y);

            var smoothed = new float[raw.Length];
            int half = window / 2;
            for (int i = 0; i < raw.Length; i++)
            {
                int from = Mathf.Max(0, i - half);
                int to = Mathf.Min(raw.Length - 1, i + half);
                float sum = 0f;
                for (int k = from; k <= to; k++)
                    sum += raw[k];
                smoothed[i] = sum / (to - from + 1);
            }
            // The ends must keep their real height, or the gate and the bed would float or sink.
            smoothed[0] = raw[0];
            smoothed[raw.Length - 1] = raw[raw.Length - 1];
            return smoothed;
        }

        /// <summary>Returns 0..1, how far along a→b the closest point to p is, and the distance to it.</summary>
        private static float ProjectOnSegment(Vector2 p, Vector2 a, Vector2 b, out float distance)
        {
            Vector2 ab = b - a;
            float lengthSquared = ab.sqrMagnitude;
            float t = lengthSquared > 0f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / lengthSquared) : 0f;
            distance = Vector2.Distance(p, a + ab * t);
            return t;
        }
    }
}
