using System;
using Garden.Core;
using NUnit.Framework;
using UnityEngine;

namespace Garden.Tests
{
    public class SplatMapBuilderTests
    {
        private const int Size = 65;

        private static SplatSettings Settings() => new SplatSettings { alphamapResolution = 32 };

        [Test]
        public void WeightsAlwaysSumToOne()
        {
            float[,] heights = HeightmapGenerator.Generate(TestGrids.SmallHeightmap(4));
            float[,] mask = new float[Size, Size];
            mask[30, 30] = 0.5f;
            float[,,] alphamap = SplatMapBuilder.Build(heights, mask, Settings(), TestGrids.Scale());
            for (int y = 0; y < alphamap.GetLength(0); y++)
                for (int x = 0; x < alphamap.GetLength(1); x++)
                {
                    float sum = 0f;
                    for (int layer = 0; layer < SplatMapBuilder.LayerCount; layer++)
                        sum += alphamap[y, x, layer];
                    Assert.AreEqual(1f, sum, 1e-4f);
                }
        }

        [Test]
        public void FlatLowGround_IsGrass()
        {
            float[,,] alphamap = SplatMapBuilder.Build(
                TestGrids.Flat(Size), new float[Size, Size], Settings(), TestGrids.Scale());
            Assert.AreEqual(1f, alphamap[10, 10, SplatMapBuilder.GrassLayer], 1e-4f);
        }

        [Test]
        public void ThePathMask_ShowsThePathTexture()
        {
            float[,] mask = TestGrids.Flat(Size, 1f);
            float[,,] alphamap = SplatMapBuilder.Build(TestGrids.Flat(Size), mask, Settings(), TestGrids.Scale());
            Assert.AreEqual(1f, alphamap[10, 10, SplatMapBuilder.PathLayer], 1e-4f);
        }

        [Test]
        public void HighGround_IsRock()
        {
            float[,,] alphamap = SplatMapBuilder.Build(
                TestGrids.Flat(Size, 0.95f), new float[Size, Size], Settings(), TestGrids.Scale());
            Assert.AreEqual(1f, alphamap[10, 10, SplatMapBuilder.RockLayer], 1e-4f);
        }

        [Test]
        public void SteepGround_IsRock()
        {
            float[,] ramp = new float[Size, Size];
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                    ramp[y, x] = 0.1f + 0.8f * x / (Size - 1);   // 0.5 m rise per 0.31 m cell, about 58 degrees
            TerrainScale steep = new TerrainScale { widthMeters = 20f, depthMeters = 20f, heightMeters = 40f };
            float[,,] alphamap = SplatMapBuilder.Build(ramp, new float[Size, Size], Settings(), steep);
            Assert.Greater(alphamap[10, 16, SplatMapBuilder.RockLayer], 0.9f);
        }
    }

    public class GridDownsamplerTests
    {
        [Test]
        public void Factor_For257And33_Is8()
        {
            Assert.AreEqual(8, GridDownsampler.Factor(257, 33));
        }

        [Test]
        public void UnevenSizes_Throw()
        {
            Assert.Throws<ArgumentException>(() => GridDownsampler.Factor(257, 30));
        }

        [Test]
        public void Downsample_KeepsTheCornerValues()
        {
            float[,] fine = new float[17, 17];
            fine[0, 0] = 0.1f;
            fine[16, 16] = 0.9f;
            fine[0, 16] = 0.5f;
            float[,] coarse = GridDownsampler.Downsample(fine, 5);
            Assert.AreEqual(5, HeightGrid.Columns(coarse));
            Assert.AreEqual(0.1f, coarse[0, 0]);
            Assert.AreEqual(0.9f, coarse[4, 4]);
            Assert.AreEqual(0.5f, coarse[0, 4]);
        }
    }

    public class HeightGridTests
    {
        [Test]
        public void Sample_InterpolatesBetweenCells()
        {
            float[,] grid = { { 0f, 1f }, { 0f, 1f } };
            Assert.AreEqual(0.25f, HeightGrid.Sample(grid, 0.25f, 0f), 1e-5f);
        }

        [Test]
        public void Sample_ClampsOutsideTheGrid()
        {
            float[,] grid = { { 0f, 1f }, { 0f, 1f } };
            Assert.AreEqual(1f, HeightGrid.Sample(grid, 50f, 50f), 1e-5f);
            Assert.AreEqual(0f, HeightGrid.Sample(grid, -5f, -5f), 1e-5f);
        }

        [Test]
        public void FlatGround_HasZeroSlope()
        {
            Assert.AreEqual(0f, HeightGrid.SlopeDegrees(TestGrids.Flat(9), 4, 4, 40f, 1f), 1e-5f);
        }

        [Test]
        public void ARampOfOneMeterPerMeter_Is45Degrees()
        {
            float[,] ramp = new float[9, 9];
            for (int y = 0; y < 9; y++)
                for (int x = 0; x < 9; x++)
                    ramp[y, x] = x * 0.1f;   // 0.1 * 10 m per cell = 1 m rise per 1 m
            Assert.AreEqual(45f, HeightGrid.SlopeDegrees(ramp, 4, 4, 10f, 1f), 0.01f);
        }
    }

    public class MovementMathTests
    {
        private const float Tolerance = 1e-4f;

        [Test]
        public void Forward_WithYawZero_WalksAlongPositiveZ()
        {
            Vector3 move = MovementMath.CameraRelative(Vector2.up, 0f);
            Assert.AreEqual(0f, move.x, Tolerance);
            Assert.AreEqual(1f, move.z, Tolerance);
        }

        [Test]
        public void Forward_WithCameraTurnedNinetyDegrees_WalksAlongPositiveX()
        {
            Vector3 move = MovementMath.CameraRelative(Vector2.up, 90f);
            Assert.AreEqual(1f, move.x, Tolerance);
            Assert.AreEqual(0f, move.z, Tolerance);
        }

        [Test]
        public void Diagonal_IsNotFasterThanStraight()
        {
            Assert.LessOrEqual(MovementMath.CameraRelative(new Vector2(1f, 1f), 30f).magnitude, 1f + Tolerance);
        }

        [Test]
        public void NoInput_MeansNoMovement()
        {
            Assert.AreEqual(Vector3.zero, MovementMath.CameraRelative(Vector2.zero, 123f));
        }

        [Test]
        public void MovementStaysOnTheGround()
        {
            Assert.AreEqual(0f, MovementMath.CameraRelative(new Vector2(0.3f, 0.9f), 200f).y, Tolerance);
        }
    }
}
