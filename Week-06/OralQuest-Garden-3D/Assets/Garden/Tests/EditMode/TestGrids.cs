using Garden.Core;

namespace Garden.Tests
{
    /// <summary>Small hand-made grids so the tests do not depend on noise.</summary>
    internal static class TestGrids
    {
        public const float FlatHeight = 0.2f;

        public static float[,] Flat(int size, float height = FlatHeight)
        {
            var grid = new float[size, size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    grid[y, x] = height;
            return grid;
        }

        /// <summary>A flat grid with a tall wall across column <paramref name="column"/>, optionally with a gap row.</summary>
        public static float[,] WallAtColumn(int size, int column, float wallHeight, int gapRow = -1)
        {
            float[,] grid = Flat(size);
            for (int y = 0; y < size; y++)
                if (y != gapRow)
                    grid[y, column] = wallHeight;
            return grid;
        }

        public static PathfindingSettings Pathfinding(float maxRise = 0.05f) => new PathfindingSettings
        {
            coarseCells = 9,
            maxRisePerStep = maxRise,
            slopeWeight = 6f,
            relaxFactor = 2f,
            maxRelaxations = 4
        };

        public static HeightmapSettings SmallHeightmap(int seed) => new HeightmapSettings
        {
            resolution = 65,
            seed = seed
        };

        public static TerrainScale Scale() => new TerrainScale();
    }
}
