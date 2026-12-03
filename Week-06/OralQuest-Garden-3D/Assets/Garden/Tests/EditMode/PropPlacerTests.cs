using System.Collections.Generic;
using Garden.Core;
using NUnit.Framework;
using UnityEngine;

namespace Garden.Tests
{
    public class PropPlacerTests
    {
        private const int Size = 129;
        private const int PathRow = 64;
        private const int PathHalfWidth = 5;

        private static PropPlacementSettings Settings(int seed = 3) => new PropPlacementSettings
        {
            seed = seed,
            treeCount = 40, bushCount = 30, flowerCount = 60, rockCount = 20,
            attemptsPerProp = 20,
            treeSpacing = 6f, bushSpacing = 4f, flowerSpacing = 2f, rockSpacing = 5f,
            maxSlopeDegrees = 80f,
            treeMaxHeight = 1f, bushMaxHeight = 1f, flowerMaxHeight = 1f,
            pathMaskLimit = 0.01f,
            pathClearanceCells = 3,
            edgeMarginCells = 3,
            minScale = 0.8f, maxScale = 1.3f,
            flowerNearPathChance = 0.5f, flowerPathOffsetMin = 10f, flowerPathOffsetMax = 20f
        };

        /// <summary>A horizontal strip of path through the middle of the map.</summary>
        private static float[,] PathStrip()
        {
            var mask = new float[Size, Size];
            for (int y = PathRow - PathHalfWidth; y <= PathRow + PathHalfWidth; y++)
                for (int x = 0; x < Size; x++)
                    mask[y, x] = 1f;
            return mask;
        }

        private static List<Vector2> PathPoints()
        {
            return new List<Vector2> { new Vector2(10f, PathRow), new Vector2(60f, PathRow), new Vector2(120f, PathRow) };
        }

        private static List<PropInstance> Run(PropPlacementSettings settings, float[,] heights = null,
            List<ExclusionZone> exclusions = null)
        {
            return PropPlacer.Place(heights ?? TestGrids.Flat(Size), PathStrip(), PathPoints(),
                exclusions ?? new List<ExclusionZone>(), settings, TestGrids.Scale());
        }

        [Test]
        public void NoPropIsPlacedOnThePath()
        {
            PropPlacementSettings settings = Settings();
            float[,] mask = PathStrip();
            foreach (PropInstance prop in Run(settings))
                Assert.IsFalse(
                    PropPlacer.TouchesPath(mask, prop.Position, settings.pathClearanceCells, settings.pathMaskLimit),
                    $"{prop.Kind} at {prop.Position} touches the path");
        }

        [Test]
        public void SameSeed_PlacesTheSameProps()
        {
            List<PropInstance> first = Run(Settings(5));
            List<PropInstance> second = Run(Settings(5));
            Assert.AreEqual(first.Count, second.Count);
            for (int i = 0; i < first.Count; i++)
                Assert.AreEqual(first[i].Position, second[i].Position);
        }

        [Test]
        public void DifferentSeeds_PlaceDifferentProps()
        {
            List<PropInstance> first = Run(Settings(5));
            List<PropInstance> second = Run(Settings(6));
            Assert.AreNotEqual(first[0].Position, second[0].Position);
        }

        [Test]
        public void NeverPlacesMoreThanRequested()
        {
            PropPlacementSettings settings = Settings();
            List<PropInstance> props = Run(settings);
            Assert.LessOrEqual(Count(props, PropKind.Tree), settings.treeCount);
            Assert.LessOrEqual(Count(props, PropKind.Flower), settings.flowerCount);
            Assert.Greater(props.Count, 0);
        }

        [Test]
        public void TreesKeepTheirSpacing()
        {
            PropPlacementSettings settings = Settings();
            List<PropInstance> trees = OfKind(Run(settings), PropKind.Tree);
            for (int i = 0; i < trees.Count; i++)
                for (int j = i + 1; j < trees.Count; j++)
                    Assert.GreaterOrEqual(Vector2.Distance(trees[i].Position, trees[j].Position), settings.treeSpacing);
        }

        [Test]
        public void ExclusionZone_StaysEmpty()
        {
            var zone = new ExclusionZone { Center = new Vector2(30f, 100f), Radius = 15f };
            foreach (PropInstance prop in Run(Settings(), null, new List<ExclusionZone> { zone }))
                Assert.GreaterOrEqual(Vector2.Distance(prop.Position, zone.Center), zone.Radius);
        }

        [Test]
        public void Trees_DoNotGrowAboveTheirMaximumHeight()
        {
            PropPlacementSettings settings = Settings();
            settings.treeMaxHeight = 0.3f;
            float[,] heights = TestGrids.Flat(Size);
            for (int y = 0; y < Size; y++)
                for (int x = Size / 2; x < Size; x++)
                    heights[y, x] = 0.9f;   // the right half is a high plateau
            foreach (PropInstance tree in OfKind(Run(settings, heights), PropKind.Tree))
                Assert.Less(tree.Position.x, Size / 2f + 1f);
        }

        [Test]
        public void AllPropsStayInsideTheEdgeMargin()
        {
            PropPlacementSettings settings = Settings();
            foreach (PropInstance prop in Run(settings))
            {
                Assert.GreaterOrEqual(prop.Position.x, settings.edgeMarginCells);
                Assert.LessOrEqual(prop.Position.x, Size - 1 - settings.edgeMarginCells);
                Assert.GreaterOrEqual(prop.Position.y, settings.edgeMarginCells);
                Assert.LessOrEqual(prop.Position.y, Size - 1 - settings.edgeMarginCells);
            }
        }

        private static int Count(List<PropInstance> all, PropKind kind) => OfKind(all, kind).Count;

        private static List<PropInstance> OfKind(List<PropInstance> all, PropKind kind)
        {
            return all.FindAll(p => p.Kind == kind);
        }
    }
}
