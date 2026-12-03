using UnityEngine;

namespace Garden.Core
{
    /// <summary>
    /// Small helpers for a height grid stored as float[row, column], the layout
    /// that <c>TerrainData.SetHeights</c> expects. Column = x, row = y (world z).
    /// </summary>
    public static class HeightGrid
    {
        public static int Columns(float[,] grid) => grid.GetLength(1);

        public static int Rows(float[,] grid) => grid.GetLength(0);

        /// <summary>Bilinear sample. Coordinates are in cells and are clamped to the grid.</summary>
        public static float Sample(float[,] grid, float x, float y)
        {
            int maxX = Columns(grid) - 1;
            int maxY = Rows(grid) - 1;
            x = Mathf.Clamp(x, 0f, maxX);
            y = Mathf.Clamp(y, 0f, maxY);
            int x0 = Mathf.Min((int)x, Mathf.Max(maxX - 1, 0));
            int y0 = Mathf.Min((int)y, Mathf.Max(maxY - 1, 0));
            int x1 = Mathf.Min(x0 + 1, maxX);
            int y1 = Mathf.Min(y0 + 1, maxY);
            float tx = x - x0;
            float ty = y - y0;
            float bottom = Mathf.Lerp(grid[y0, x0], grid[y0, x1], tx);
            float top = Mathf.Lerp(grid[y1, x0], grid[y1, x1], tx);
            return Mathf.Lerp(bottom, top, ty);
        }

        /// <summary>Steepness in degrees at a cell, from central differences.</summary>
        public static float SlopeDegrees(float[,] grid, int x, int y, float heightMeters, float cellMeters)
        {
            int maxX = Columns(grid) - 1;
            int maxY = Rows(grid) - 1;
            float dx = (grid[y, Mathf.Min(x + 1, maxX)] - grid[y, Mathf.Max(x - 1, 0)]) * 0.5f;
            float dy = (grid[Mathf.Min(y + 1, maxY), x] - grid[Mathf.Max(y - 1, 0), x]) * 0.5f;
            float rise = Mathf.Sqrt(dx * dx + dy * dy) * heightMeters;
            return Mathf.Atan2(rise, cellMeters) * Mathf.Rad2Deg;
        }
    }
}
