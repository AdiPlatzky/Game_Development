using Garden.Core;
using NUnit.Framework;

namespace Garden.Tests
{
    public class HeightmapGeneratorTests
    {
        private const int SeedA = 11;
        private const int SeedB = 12;

        [Test]
        public void SameSeed_GivesIdenticalHeights()
        {
            float[,] first = HeightmapGenerator.Generate(TestGrids.SmallHeightmap(SeedA));
            float[,] second = HeightmapGenerator.Generate(TestGrids.SmallHeightmap(SeedA));
            Assert.AreEqual(first, second);
        }

        [Test]
        public void DifferentSeeds_GiveDifferentHeights()
        {
            float[,] first = HeightmapGenerator.Generate(TestGrids.SmallHeightmap(SeedA));
            float[,] second = HeightmapGenerator.Generate(TestGrids.SmallHeightmap(SeedB));
            Assert.AreNotEqual(first, second);
        }

        [Test]
        public void GridSizeMatchesResolution()
        {
            HeightmapSettings settings = TestGrids.SmallHeightmap(SeedA);
            float[,] heights = HeightmapGenerator.Generate(settings);
            Assert.AreEqual(settings.resolution, HeightGrid.Rows(heights));
            Assert.AreEqual(settings.resolution, HeightGrid.Columns(heights));
        }

        [Test]
        public void AllHeightsAreBetweenZeroAndOne()
        {
            float[,] heights = HeightmapGenerator.Generate(TestGrids.SmallHeightmap(SeedA));
            foreach (float height in heights)
                Assert.That(height, Is.InRange(0f, 1f));
        }

        [Test]
        public void MountainRing_MakesTheEdgeHigherThanTheCenter()
        {
            HeightmapSettings settings = TestGrids.SmallHeightmap(SeedA);
            float[,] heights = HeightmapGenerator.Generate(settings);
            int last = settings.resolution - 1;
            int mid = last / 2;
            float edge = 0f;
            float center = 0f;
            for (int i = 0; i <= last; i++)
            {
                edge += heights[0, i] + heights[last, i] + heights[i, 0] + heights[i, last];
                center += heights[mid, i] + heights[i, mid];
            }
            Assert.Greater(edge / (4 * (last + 1)), center / (2 * (last + 1)));
        }

        [Test]
        public void WithoutRingAndBumps_TheGroundIsFlatAtBaseHeight()
        {
            HeightmapSettings settings = TestGrids.SmallHeightmap(SeedA);
            settings.bumpAmplitude = 0f;
            settings.ringHeight = 0f;
            float[,] heights = HeightmapGenerator.Generate(settings);
            foreach (float height in heights)
                Assert.AreEqual(settings.baseHeight, height, 1e-5f);
        }
    }
}
