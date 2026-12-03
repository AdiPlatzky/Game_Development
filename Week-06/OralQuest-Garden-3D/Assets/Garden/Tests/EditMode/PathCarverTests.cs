using System.Collections.Generic;
using Garden.Core;
using NUnit.Framework;
using UnityEngine;

namespace Garden.Tests
{
    public class PathCarverTests
    {
        private const int Size = 65;
        private const float FarAwayRow = 60f;
        private static readonly CarveSettings Settings = new CarveSettings
        {
            smoothingIterations = 0,
            halfWidthCells = 3f,
            falloffCells = 6f,
            depression = 0f,
            heightSmoothingWindow = 9,
            padRadiusCells = 4f,
            padFalloffCells = 4f
        };

        private static float[,] Bumpy()
        {
            float[,] grid = TestGrids.Flat(Size);
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                    grid[y, x] = 0.2f + 0.05f * Mathf.Sin(x * 0.7f) * Mathf.Cos(y * 0.9f);
            return grid;
        }

        private static List<Vector2> HorizontalPath(float row)
        {
            return new List<Vector2> { new Vector2(8f, row), new Vector2(32f, row), new Vector2(56f, row) };
        }

        [Test]
        public void Mask_IsFullOnThePathAndZeroFarAway()
        {
            float[,] heights = Bumpy();
            float[,] mask = PathCarver.Carve(heights, HorizontalPath(20f), Settings);
            Assert.AreEqual(1f, mask[20, 32], 1e-5f);
            Assert.AreEqual(0f, mask[(int)FarAwayRow, 32], 1e-5f);
        }

        [Test]
        public void HeightsFarFromThePath_AreNotChanged()
        {
            float[,] heights = Bumpy();
            float expected = heights[(int)FarAwayRow, 32];
            PathCarver.Carve(heights, HorizontalPath(20f), Settings);
            Assert.AreEqual(expected, heights[(int)FarAwayRow, 32], 1e-6f);
        }

        [Test]
        public void ThePathStrip_IsLevelAcrossItsWidth()
        {
            float[,] heights = Bumpy();
            PathCarver.Carve(heights, HorizontalPath(20f), Settings);
            // Inside the half width, every cell of one column has the same height.
            float reference = heights[20, 32];
            for (int y = 18; y <= 22; y++)
                Assert.AreEqual(reference, heights[y, 32], 1e-5f);
        }

        [Test]
        public void ThePathStrip_IsSmootherThanTheOriginalGround()
        {
            float[,] original = Bumpy();
            float[,] carved = Bumpy();
            PathCarver.Carve(carved, HorizontalPath(20f), Settings);
            Assert.Less(Roughness(carved, 20), Roughness(original, 20));
        }

        [Test]
        public void TheDepression_LowersThePath()
        {
            float[,] flat = TestGrids.Flat(Size);
            CarveSettings deep = new CarveSettings
            {
                smoothingIterations = 0, halfWidthCells = 3f, falloffCells = 6f, depression = 0.02f,
                heightSmoothingWindow = 9
            };
            PathCarver.Carve(flat, HorizontalPath(20f), deep);
            Assert.AreEqual(TestGrids.FlatHeight - deep.depression, flat[20, 32], 1e-5f);
        }

        [Test]
        public void ASinglePoint_ChangesNothing()
        {
            float[,] heights = Bumpy();
            float before = heights[20, 20];
            float[,] mask = PathCarver.Carve(heights, new List<Vector2> { new Vector2(20f, 20f) }, Settings);
            Assert.AreEqual(before, heights[20, 20]);
            Assert.AreEqual(0f, mask[20, 20]);
        }

        [Test]
        public void FlattenDisc_LevelsThePadAndMarksTheMask()
        {
            float[,] heights = Bumpy();
            float[,] mask = new float[Size, Size];
            var center = new Vector2(30f, 30f);
            float level = HeightGrid.Sample(heights, center.x, center.y);
            PathCarver.FlattenDisc(heights, mask, center, 4f, 4f);
            Assert.AreEqual(level, heights[30, 33], 1e-5f);
            Assert.AreEqual(1f, mask[30, 30], 1e-5f);
            Assert.AreEqual(0f, mask[5, 5], 1e-5f);
        }

        private static float Roughness(float[,] grid, int row)
        {
            float sum = 0f;
            for (int x = 10; x < 54; x++)
                sum += Mathf.Abs(grid[row, x + 1] - grid[row, x]);
            return sum;
        }
    }

    public class PathSmootherTests
    {
        [Test]
        public void Chaikin_KeepsTheFirstAndLastPoint()
        {
            var corner = new List<Vector2> { Vector2.zero, new Vector2(10f, 0f), new Vector2(10f, 10f) };
            List<Vector2> smooth = PathSmoother.Chaikin(corner, 3);
            Assert.AreEqual(corner[0], smooth[0]);
            Assert.AreEqual(corner[2], smooth[smooth.Count - 1]);
        }

        [Test]
        public void Chaikin_AddsPointsAndRoundsTheCorner()
        {
            var corner = new List<Vector2> { Vector2.zero, new Vector2(10f, 0f), new Vector2(10f, 10f) };
            List<Vector2> smooth = PathSmoother.Chaikin(corner, 2);
            Assert.Greater(smooth.Count, corner.Count);
            Assert.IsFalse(smooth.Contains(new Vector2(10f, 0f)), "The sharp corner should be cut off.");
        }

        [Test]
        public void ZeroIterations_ReturnsTheSamePoints()
        {
            var points = new List<Vector2> { Vector2.zero, Vector2.one, new Vector2(2f, 0f) };
            Assert.AreEqual(points, PathSmoother.Chaikin(points, 0));
        }

        [Test]
        public void ToHeightmapCoordinates_MultipliesByTheFactor()
        {
            var cells = new List<Vector2Int> { new Vector2Int(1, 2), new Vector2Int(3, 4) };
            List<Vector2> points = PathSmoother.ToHeightmapCoordinates(cells, 8);
            Assert.AreEqual(new Vector2(8f, 16f), points[0]);
            Assert.AreEqual(new Vector2(24f, 32f), points[1]);
        }
    }
}
