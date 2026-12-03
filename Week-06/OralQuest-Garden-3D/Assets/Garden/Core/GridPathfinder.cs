using System.Collections.Generic;
using UnityEngine;

namespace Garden.Core
{
    /// <summary>
    /// Step 2: A* search over the coarse height grid. A move is allowed only if the ground
    /// does not rise more than <see cref="PathfindingSettings.maxRisePerStep"/>, and steeper
    /// moves cost more, so the route winds around hills instead of climbing them.
    /// </summary>
    public sealed class GridPathfinder
    {
        // The 8 neighbours. Diagonal steps are longer, which the cost accounts for.
        private static readonly Vector2Int[] Neighbours =
        {
            new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1),
            new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1)
        };

        private readonly float[,] grid;
        private readonly PathfindingSettings settings;
        private readonly int columns;
        private readonly int rows;

        public GridPathfinder(float[,] coarseHeights, PathfindingSettings settings)
        {
            grid = coarseHeights;
            this.settings = settings;
            columns = HeightGrid.Columns(grid);
            rows = HeightGrid.Rows(grid);
        }

        /// <summary>Cells from start to goal, or null when the slope limit blocks every route.</summary>
        public List<Vector2Int> FindPath(Vector2Int start, Vector2Int goal)
        {
            return Search(start, goal, settings.maxRisePerStep);
        }

        /// <summary>
        /// Like <see cref="FindPath"/>, but if nothing is found the slope limit is relaxed step by step.
        /// Returns the limit that finally worked through <paramref name="usedMaxRise"/>.
        /// </summary>
        public List<Vector2Int> FindPathRelaxing(Vector2Int start, Vector2Int goal, out float usedMaxRise)
        {
            usedMaxRise = settings.maxRisePerStep;
            for (int attempt = 0; attempt <= settings.maxRelaxations; attempt++)
            {
                List<Vector2Int> path = Search(start, goal, usedMaxRise);
                if (path != null)
                    return path;
                usedMaxRise *= settings.relaxFactor;
            }
            return null;
        }

        private List<Vector2Int> Search(Vector2Int start, Vector2Int goal, float maxRise)
        {
            if (!InBounds(start) || !InBounds(goal))
                return null;

            int cellCount = columns * rows;
            var cost = new float[cellCount];
            var cameFrom = new int[cellCount];
            var closed = new bool[cellCount];
            for (int i = 0; i < cellCount; i++)
            {
                cost[i] = float.PositiveInfinity;
                cameFrom[i] = -1;
            }

            int startIndex = Index(start);
            int goalIndex = Index(goal);
            cost[startIndex] = 0f;
            var open = new MinHeap();
            open.Push(Heuristic(start, goal), startIndex);

            while (open.Count > 0)
            {
                int current = open.Pop();
                if (closed[current])
                    continue;
                if (current == goalIndex)
                    return Rebuild(cameFrom, goalIndex);
                closed[current] = true;

                Vector2Int cell = FromIndex(current);
                foreach (Vector2Int step in Neighbours)
                {
                    Vector2Int next = cell + step;
                    if (!InBounds(next))
                        continue;
                    int nextIndex = Index(next);
                    if (closed[nextIndex])
                        continue;

                    float distance = step.magnitude;
                    float rise = Mathf.Abs(grid[next.y, next.x] - grid[cell.y, cell.x]);
                    float risePerCell = rise / distance;
                    if (risePerCell > maxRise)
                        continue;

                    float stepCost = distance * (1f + settings.slopeWeight * risePerCell / maxRise);
                    float newCost = cost[current] + stepCost;
                    if (newCost >= cost[nextIndex])
                        continue;
                    cost[nextIndex] = newCost;
                    cameFrom[nextIndex] = current;
                    open.Push(newCost + Heuristic(next, goal), nextIndex);
                }
            }
            return null;
        }

        /// <summary>Straight-line distance allowing diagonals. Never larger than the real cost, so A* stays optimal.</summary>
        private static float Heuristic(Vector2Int a, Vector2Int b)
        {
            float dx = Mathf.Abs(a.x - b.x);
            float dy = Mathf.Abs(a.y - b.y);
            float diagonal = Mathf.Min(dx, dy);
            float straight = Mathf.Max(dx, dy) - diagonal;
            return diagonal * Mathf.Sqrt(2f) + straight;
        }

        private List<Vector2Int> Rebuild(int[] cameFrom, int goalIndex)
        {
            var path = new List<Vector2Int>();
            for (int index = goalIndex; index != -1; index = cameFrom[index])
                path.Add(FromIndex(index));
            path.Reverse();
            return path;
        }

        private bool InBounds(Vector2Int cell) => cell.x >= 0 && cell.y >= 0 && cell.x < columns && cell.y < rows;

        private int Index(Vector2Int cell) => cell.y * columns + cell.x;

        private Vector2Int FromIndex(int index) => new Vector2Int(index % columns, index / columns);
    }
}
