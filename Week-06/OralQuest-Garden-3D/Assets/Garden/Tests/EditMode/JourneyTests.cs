using System;
using System.Collections.Generic;
using Garden.Core;
using NUnit.Framework;
using UnityEngine;

namespace Garden.Tests
{
    public class RoutePathTests
    {
        private const float Tolerance = 1e-4f;

        /// <summary>An L-shaped route: 10 m east, then 10 m north. Total length 20 m.</summary>
        private static RoutePath LShape() => new RoutePath(new List<Vector2>
        {
            Vector2.zero, new Vector2(10f, 0f), new Vector2(10f, 10f)
        });

        [Test]
        public void TotalLength_IsTheSumOfTheSegments()
        {
            Assert.AreEqual(20f, LShape().TotalLength, Tolerance);
        }

        [Test]
        public void Evaluate_AtTheStart_ReturnsTheFirstPoint()
        {
            LShape().Evaluate(0f, out Vector2 position, out Vector2 direction);
            Assert.AreEqual(Vector2.zero, position);
            Assert.AreEqual(Vector2.right, direction);
        }

        [Test]
        public void Evaluate_InTheSecondSegment_FollowsTheCorner()
        {
            LShape().Evaluate(15f, out Vector2 position, out Vector2 direction);
            Assert.AreEqual(10f, position.x, Tolerance);
            Assert.AreEqual(5f, position.y, Tolerance);
            Assert.AreEqual(Vector2.up, direction);
        }

        [Test]
        public void Evaluate_BeyondTheEnd_IsClampedToTheLastPoint()
        {
            LShape().Evaluate(999f, out Vector2 position, out _);
            Assert.AreEqual(new Vector2(10f, 10f), position);
        }

        [Test]
        public void Evaluate_BeforeTheStart_IsClampedToTheFirstPoint()
        {
            LShape().Evaluate(-5f, out Vector2 position, out _);
            Assert.AreEqual(Vector2.zero, position);
        }

        [Test]
        public void Waypoints_AreEvenlySpacedAndEndAtTheBed()
        {
            RoutePath route = LShape();
            const int count = 4;
            float previous = route.WaypointDistance(0, count, 0f);
            Assert.AreEqual(0f, previous, Tolerance);
            for (int i = 1; i <= count; i++)
            {
                float distance = route.WaypointDistance(i, count, 0f);
                Assert.AreEqual(route.TotalLength / count, distance - previous, Tolerance);
                previous = distance;
            }
            Assert.AreEqual(route.TotalLength, previous, Tolerance);
        }

        [Test]
        public void Waypoints_StartAfterTheStartOffset()
        {
            RoutePath route = LShape();
            Assert.AreEqual(2f, route.WaypointDistance(0, 8, 2f), Tolerance);
            Assert.AreEqual(route.TotalLength, route.WaypointDistance(8, 8, 2f), Tolerance);
        }

        [Test]
        public void Waypoints_NeverGoBackwards()
        {
            RoutePath route = LShape();
            for (int i = 1; i <= 8; i++)
                Assert.GreaterOrEqual(route.WaypointDistance(i, 8, 1f), route.WaypointDistance(i - 1, 8, 1f));
        }

        [Test]
        public void TooFewPoints_Throw()
        {
            Assert.Throws<ArgumentException>(() => new RoutePath(new List<Vector2> { Vector2.zero }));
        }

        [Test]
        public void ZeroWaypointCount_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => LShape().WaypointDistance(1, 0, 0f));
        }
    }

    public class JourneyProgressTests
    {
        [Test]
        public void StartsAtZero_AndIsNotComplete()
        {
            var progress = new JourneyProgress(8);
            Assert.AreEqual(0, progress.Completed);
            Assert.IsFalse(progress.IsComplete);
        }

        [Test]
        public void EachRepetition_MovesOneStepOn()
        {
            var progress = new JourneyProgress(3);
            Assert.IsTrue(progress.Register());
            Assert.AreEqual(1, progress.Completed);
            Assert.IsTrue(progress.Register());
            Assert.AreEqual(2, progress.Completed);
        }

        [Test]
        public void TheLastRepetition_CompletesTheJourney()
        {
            var progress = new JourneyProgress(2);
            progress.Register();
            Assert.IsFalse(progress.IsComplete);
            progress.Register();
            Assert.IsTrue(progress.IsComplete);
        }

        [Test]
        public void RepetitionsAfterArrival_AreIgnored()
        {
            var progress = new JourneyProgress(1);
            Assert.IsTrue(progress.Register());
            Assert.IsFalse(progress.Register());
            Assert.AreEqual(1, progress.Completed);
        }

        [Test]
        public void Reset_StartsTheJourneyAgain()
        {
            var progress = new JourneyProgress(2);
            progress.Register();
            progress.Register();
            progress.Reset();
            Assert.AreEqual(0, progress.Completed);
            Assert.IsFalse(progress.IsComplete);
        }

        [Test]
        public void ZeroRepetitions_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new JourneyProgress(0));
        }

        [Test]
        public void TheDefaultEightRepetitions_ReachTheBedExactlyOnTheEighth()
        {
            const int total = 8;
            var progress = new JourneyProgress(total);
            for (int i = 1; i < total; i++)
            {
                progress.Register();
                Assert.IsFalse(progress.IsComplete, $"complete too early after {i}");
            }
            progress.Register();
            Assert.IsTrue(progress.IsComplete);
        }
    }

    public class ChimeSynthTests
    {
        private const int Rate = 8000;

        [Test]
        public void Length_MatchesTheRequestedDuration()
        {
            Assert.AreEqual(Rate / 2, ChimeSynth.Generate(Rate, 440f, 0.5f, 0.3f, 0.01f).Length);
        }

        [Test]
        public void Samples_StayInsideMinusOneAndOne()
        {
            foreach (float sample in ChimeSynth.Generate(Rate, 523f, 0.4f, 0.5f, 0.01f))
                Assert.That(sample, Is.InRange(-1f, 1f));
        }

        [Test]
        public void TheSound_FadesOutToSilence()
        {
            float[] samples = ChimeSynth.Generate(Rate, 440f, 0.5f, 0.3f, 0.01f);
            Assert.Less(Math.Abs(samples[samples.Length - 1]), 0.01f);
        }

        [Test]
        public void TheSound_StartsWithoutAClick()
        {
            float[] samples = ChimeSynth.Generate(Rate, 440f, 0.5f, 0.3f, 0.05f);
            Assert.AreEqual(0f, samples[0], 1e-5f);
        }
    }
}
