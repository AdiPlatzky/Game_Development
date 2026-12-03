using System;

namespace Garden.Core
{
    /// <summary>
    /// Shrinks the fine heightmap to the coarse grid the path search runs on.
    /// A 257 x 257 map becomes 33 x 33, which A* solves instantly.
    /// </summary>
    public static class GridDownsampler
    {
        /// <summary>Heightmap cells between two coarse cells. Throws if the sizes do not divide evenly.</summary>
        public static int Factor(int fineResolution, int coarseCells)
        {
            int fineSteps = fineResolution - 1;
            int coarseSteps = coarseCells - 1;
            if (coarseSteps < 1 || fineSteps % coarseSteps != 0)
                throw new ArgumentException(
                    $"Heightmap resolution {fineResolution} cannot be reduced to {coarseCells} cells.");
            return fineSteps / coarseSteps;
        }

        public static float[,] Downsample(float[,] fine, int coarseCells)
        {
            int factor = Factor(HeightGrid.Columns(fine), coarseCells);
            var coarse = new float[coarseCells, coarseCells];
            for (int y = 0; y < coarseCells; y++)
                for (int x = 0; x < coarseCells; x++)
                    coarse[y, x] = fine[y * factor, x * factor];
            return coarse;
        }
    }
}
