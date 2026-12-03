using System.Collections.Generic;
using Garden.Core;
using NUnit.Framework;
using UnityEngine;

namespace Garden.Tests
{
    public class GridPathfinderTests
    {
        private const int Size = 9;
        private const float TallWall = 1f;
        private static readonly Vector2Int Start = new Vector2Int(0, 4);
        private static readonly Vector2Int Goal = new Vector2Int(8, 4);

        [Test]
        public void FlatGrid_FindsAPathFromStartToGoal()
        {
            var finder = new GridPathfinder(TestGrids.Flat(Size), TestGrids.Pathfinding());
            List<Vector2Int> path = finder.FindPath(Start, Goal);
            Assert.IsNotNull(path);
            Assert.AreEqual(Start, path[0]);
            Assert.AreEqual(Goal, path[path.Count - 1]);
        }

        [Test]
        public void Path_MovesOneCellAtATime()
        {
            var finder = new GridPathfinder(TestGrids.Flat(Size), TestGrids.Pathfinding());
            List<Vector2Int> path = finder.FindPath(Start, Goal);
            for (int i = 1; i < path.Count; i++)
            {
                Vector2Int step = path[i] - path[i - 1];
                Assert.LessOrEqual(Mathf.Abs(step.x), 1);
                Assert.LessOrEqual(Mathf.Abs(step.y), 1);
            }
        }

        [Test]
        public void StartEqualsGoal_ReturnsASingleCell()
        {
            var finder = new GridPathfinder(TestGrids.Flat(Size), TestGrids.Pathfinding());
            List<Vector2Int> path = finder.FindPath(Start, Start);
            Assert.AreEqual(1, path.Count);
        }

        [Test]
        public void SolidWall_BlocksEveryRoute()
        {
            float[,] grid = TestGrids.WallAtColumn(Size, 4, TallWall);
            var finder = new GridPathfinder(grid, TestGrids.Pathfinding());
            Assert.IsNull(finder.FindPath(Start, Goal));
        }

        [Test]
        public void WallWithGap_RouteGoesThroughTheGap()
        {
            const int gapRow = 7;
            float[,] grid = TestGrids.WallAtColumn(Size, 4, TallWall, gapRow);
            var finder = new GridPathfinder(grid, TestGrids.Pathfinding());
            List<Vector2Int> path = finder.FindPath(Start, Goal);
            Assert.IsNotNull(path);
            Assert.IsTrue(path.Contains(new Vector2Int(4, gapRow)));
        }

        [Test]
        public void Route_NeverClimbsMoreThanTheLimit()
        {
            const float limit = 0.05f;
            float[,] grid = TestGrids.WallAtColumn(Size, 4, TallWall, 1);
            var finder = new GridPathfinder(grid, TestGrids.Pathfinding(limit));
            List<Vector2Int> path = finder.FindPath(Start, Goal);
            for (int i = 1; i < path.Count; i++)
            {
                float rise = Mathf.Abs(grid[path[i].y, path[i].x] - grid[path[i - 1].y, path[i - 1].x]);
                Assert.LessOrEqual(rise, limit + 1e-5f);
            }
        }

        [Test]
        public void OutOfBoundsStart_ReturnsNull()
        {
            var finder = new GridPathfinder(TestGrids.Flat(Size), TestGrids.Pathfinding());
            Assert.IsNull(finder.FindPath(new Vector2Int(-1, 0), Goal));
        }

        [Test]
        public void Relaxing_FindsARouteOverALowWallAndReportsTheLooserLimit()
        {
            // The wall is 0.12 higher than the ground: blocked at 0.05, passable after two relaxations.
            float[,] grid = TestGrids.WallAtColumn(Size, 4, TestGrids.FlatHeight + 0.12f);
            PathfindingSettings settings = TestGrids.Pathfinding();
            var finder = new GridPathfinder(grid, settings);
            Assert.IsNull(finder.FindPath(Start, Goal));
            List<Vector2Int> path = finder.FindPathRelaxing(Start, Goal, out float used);
            Assert.IsNotNull(path);
            Assert.Greater(used, settings.maxRisePerStep);
        }

        [Test]
        public void MinHeap_PopsInPriorityOrder()
        {
            var heap = new MinHeap();
            heap.Push(3f, 30);
            heap.Push(1f, 10);
            heap.Push(2f, 20);
            Assert.AreEqual(10, heap.Pop());
            Assert.AreEqual(20, heap.Pop());
            Assert.AreEqual(30, heap.Pop());
            Assert.AreEqual(0, heap.Count);
        }
    }
}
