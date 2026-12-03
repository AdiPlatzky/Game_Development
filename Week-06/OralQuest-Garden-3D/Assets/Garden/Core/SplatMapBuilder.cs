using UnityEngine;

namespace Garden.Core
{
    /// <summary>
    /// Decides which ground texture shows where: path on the carved strip, rock on steep or high
    /// ground, grass everywhere else. The result is a Unity alphamap, float[y, x, layer].
    /// </summary>
    public static class SplatMapBuilder
    {
        public const int GrassLayer = 0;
        public const int PathLayer = 1;
        public const int RockLayer = 2;
        public const int LayerCount = 3;

        public static float[,,] Build(float[,] heights, float[,] pathMask, SplatSettings settings, TerrainScale scale)
        {
            int size = settings.alphamapResolution;
            int fineColumns = HeightGrid.Columns(heights);
            float cell = scale.CellMeters(fineColumns);
            float toFine = (fineColumns - 1f) / (size - 1f);
            var alphamap = new float[size, size, LayerCount];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float fx = x * toFine;
                    float fy = y * toFine;
                    float height = HeightGrid.Sample(heights, fx, fy);
                    float slope = HeightGrid.SlopeDegrees(
                        heights, Mathf.RoundToInt(fx), Mathf.RoundToInt(fy), scale.heightMeters, cell);

                    float pathAmount = Mathf.InverseLerp(settings.pathMaskStart, settings.pathFullMask, HeightGrid.Sample(pathMask, fx, fy));
                    float path = Mathf.SmoothStep(0f, 1f, pathAmount);
                    float rockBySlope = Mathf.InverseLerp(settings.rockSlopeStartDegrees, settings.rockSlopeEndDegrees, slope);
                    float rockByHeight = Mathf.InverseLerp(settings.rockHeightStart, settings.rockHeightEnd, height);
                    float rock = Mathf.Max(rockBySlope, rockByHeight) * (1f - path);
                    float grass = 1f - path - rock;

                    alphamap[y, x, GrassLayer] = Mathf.Max(grass, 0f);
                    alphamap[y, x, PathLayer] = path;
                    alphamap[y, x, RockLayer] = rock;
                }
            }
            return alphamap;
        }
    }
}
