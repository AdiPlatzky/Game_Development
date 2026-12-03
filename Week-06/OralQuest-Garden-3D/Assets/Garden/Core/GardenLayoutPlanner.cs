using UnityEngine;

namespace Garden.Core
{
    /// <summary>Where the walk starts and ends, chosen from the seed.</summary>
    public struct GardenLayout
    {
        /// <summary>Start of the path, on the coarse grid (low y = the south edge).</summary>
        public Vector2Int Gate;
        /// <summary>The flower bed, on the coarse grid (high y = the north edge).</summary>
        public Vector2Int Bed;
    }

    /// <summary>Picks the gate on one side of the garden and the flower bed on the opposite side.</summary>
    public static class GardenLayoutPlanner
    {
        public static GardenLayout Plan(int seed, int coarseCells, float ringWidth, LayoutSettings settings)
        {
            var random = new System.Random(seed);
            int ringCells = Mathf.CeilToInt(ringWidth * (coarseCells - 1));
            int edgeInset = Mathf.Min(ringCells + settings.insetBeyondRingCells, (coarseCells - 1) / 2);
            return new GardenLayout
            {
                Gate = new Vector2Int(RandomColumn(random, coarseCells, settings), edgeInset),
                Bed = new Vector2Int(RandomColumn(random, coarseCells, settings), coarseCells - 1 - edgeInset)
            };
        }

        private static int RandomColumn(System.Random random, int coarseCells, LayoutSettings settings)
        {
            float fraction = Mathf.Lerp(settings.lateralMin, settings.lateralMax, (float)random.NextDouble());
            return Mathf.RoundToInt(fraction * (coarseCells - 1));
        }
    }
}
