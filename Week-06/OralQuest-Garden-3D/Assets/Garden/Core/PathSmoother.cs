using System.Collections.Generic;
using UnityEngine;

namespace Garden.Core
{
    /// <summary>
    /// The A* route follows grid cells and has sharp corners. Chaikin corner cutting
    /// replaces every corner by two points placed a quarter of the way along each side,
    /// which gives a smooth curve that keeps the first and the last point.
    /// </summary>
    public static class PathSmoother
    {
        private const float NearPoint = 0.25f;
        private const float FarPoint = 0.75f;

        public static List<Vector2> Chaikin(IReadOnlyList<Vector2> points, int iterations)
        {
            var current = new List<Vector2>(points);
            for (int pass = 0; pass < iterations && current.Count > 2; pass++)
            {
                var next = new List<Vector2> { current[0] };
                for (int i = 0; i < current.Count - 1; i++)
                {
                    next.Add(Vector2.Lerp(current[i], current[i + 1], NearPoint));
                    next.Add(Vector2.Lerp(current[i], current[i + 1], FarPoint));
                }
                next.Add(current[current.Count - 1]);
                current = next;
            }
            return current;
        }

        /// <summary>Converts coarse grid cells to fine heightmap coordinates.</summary>
        public static List<Vector2> ToHeightmapCoordinates(IReadOnlyList<Vector2Int> cells, int factor)
        {
            var points = new List<Vector2>(cells.Count);
            foreach (Vector2Int cell in cells)
                points.Add(new Vector2(cell.x * factor, cell.y * factor));
            return points;
        }
    }
}
