using Garden.Core;
using NUnit.Framework;
using UnityEngine;

namespace Garden.Tests
{
    public class BirdStateMachineTests
    {
        private const float Near = 2f;
        private const float Far = 100f;
        private const float Step = 0.5f;

        private static readonly BirdSettings Settings = new BirdSettings
        {
            followRadius = 10f, loseRadius = 20f,
            idleSeconds = 2f, wanderSeconds = 3f, restSeconds = 4f, maxFollowSeconds = 5f
        };

        private static void Run(BirdStateMachine bird, float seconds, float distance)
        {
            for (float t = 0f; t < seconds; t += Step)
                bird.Tick(Step, distance);
        }

        [Test]
        public void StartsIdle()
        {
            Assert.AreEqual(BirdState.Idle, new BirdStateMachine(Settings).State);
        }

        [Test]
        public void Idle_BecomesWander_AfterIdleSeconds_WhenThePlayerIsFar()
        {
            var bird = new BirdStateMachine(Settings);
            Run(bird, Settings.idleSeconds - Step, Far);
            Assert.AreEqual(BirdState.Idle, bird.State);
            bird.Tick(Step, Far);
            Assert.AreEqual(BirdState.Wander, bird.State);
        }

        [Test]
        public void Idle_BecomesFollow_WhenThePlayerComesClose()
        {
            var bird = new BirdStateMachine(Settings);
            bird.Tick(Step, Near);
            Assert.AreEqual(BirdState.FollowPlayer, bird.State);
        }

        [Test]
        public void Wander_BecomesFollow_WhenThePlayerComesClose()
        {
            var bird = new BirdStateMachine(Settings, BirdState.Wander);
            bird.Tick(Step, Near);
            Assert.AreEqual(BirdState.FollowPlayer, bird.State);
        }

        [Test]
        public void Wander_ReturnsToIdle_AfterWanderSeconds()
        {
            var bird = new BirdStateMachine(Settings, BirdState.Wander);
            Run(bird, Settings.wanderSeconds, Far);
            Assert.AreEqual(BirdState.Idle, bird.State);
        }

        [Test]
        public void Follow_BecomesWander_WhenThePlayerIsTooFar()
        {
            var bird = new BirdStateMachine(Settings, BirdState.FollowPlayer);
            bird.Tick(Step, Settings.loseRadius + 1f);
            Assert.AreEqual(BirdState.Wander, bird.State);
        }

        [Test]
        public void Follow_StaysFollow_WhileThePlayerIsBetweenTheRadii()
        {
            var bird = new BirdStateMachine(Settings, BirdState.FollowPlayer);
            bird.Tick(Step, (Settings.followRadius + Settings.loseRadius) / 2f);
            Assert.AreEqual(BirdState.FollowPlayer, bird.State);
        }

        [Test]
        public void Follow_BecomesRest_AfterMaxFollowSeconds()
        {
            var bird = new BirdStateMachine(Settings, BirdState.FollowPlayer);
            Run(bird, Settings.maxFollowSeconds, Near);
            Assert.AreEqual(BirdState.Rest, bird.State);
        }

        [Test]
        public void Rest_IgnoresThePlayer_ThenReturnsToIdle()
        {
            var bird = new BirdStateMachine(Settings, BirdState.Rest);
            Run(bird, Settings.restSeconds - Step, Near);
            Assert.AreEqual(BirdState.Rest, bird.State);
            bird.Tick(Step, Near);
            Assert.AreEqual(BirdState.Idle, bird.State);
        }

        [Test]
        public void StateChanged_ReportsOldAndNewState_AndResetsTheTimer()
        {
            var bird = new BirdStateMachine(Settings);
            BirdState from = BirdState.Rest;
            BirdState to = BirdState.Rest;
            bird.StateChanged += (a, b) => { from = a; to = b; };
            bird.Tick(Step, Near);
            Assert.AreEqual(BirdState.Idle, from);
            Assert.AreEqual(BirdState.FollowPlayer, to);
            Assert.AreEqual(0f, bird.SecondsInState);
        }
    }

    public class GardenLayoutPlannerTests
    {
        private const int Cells = 33;
        private const float Ring = 0.2f;

        [Test]
        public void SameSeed_GivesTheSameLayout()
        {
            GardenLayout a = GardenLayoutPlanner.Plan(9, Cells, Ring, new LayoutSettings());
            GardenLayout b = GardenLayoutPlanner.Plan(9, Cells, Ring, new LayoutSettings());
            Assert.AreEqual(a.Gate, b.Gate);
            Assert.AreEqual(a.Bed, b.Bed);
        }

        [Test]
        public void TheGate_IsSouthOfTheBed_AndBothAreInsideTheRing()
        {
            int ringCells = Mathf.CeilToInt(Ring * (Cells - 1));
            for (int seed = 0; seed < 50; seed++)
            {
                GardenLayout layout = GardenLayoutPlanner.Plan(seed, Cells, Ring, new LayoutSettings());
                Assert.Less(layout.Gate.y, layout.Bed.y);
                Assert.GreaterOrEqual(layout.Gate.y, ringCells);
                Assert.LessOrEqual(layout.Bed.y, Cells - 1 - ringCells);
            }
        }

        [Test]
        public void SidewaysPositions_StayInsideTheConfiguredRange()
        {
            var settings = new LayoutSettings { lateralMin = 0.4f, lateralMax = 0.6f };
            for (int seed = 0; seed < 50; seed++)
            {
                GardenLayout layout = GardenLayoutPlanner.Plan(seed, Cells, Ring, settings);
                Assert.That(layout.Gate.x, Is.InRange(Mathf.FloorToInt(0.4f * (Cells - 1)), Mathf.CeilToInt(0.6f * (Cells - 1))));
                Assert.That(layout.Bed.x, Is.InRange(Mathf.FloorToInt(0.4f * (Cells - 1)), Mathf.CeilToInt(0.6f * (Cells - 1))));
            }
        }

        [Test]
        public void DifferentSeeds_EventuallyGiveDifferentLayouts()
        {
            GardenLayout first = GardenLayoutPlanner.Plan(0, Cells, Ring, new LayoutSettings());
            bool differs = false;
            for (int seed = 1; seed < 20 && !differs; seed++)
                differs = GardenLayoutPlanner.Plan(seed, Cells, Ring, new LayoutSettings()).Gate != first.Gate;
            Assert.IsTrue(differs);
        }
    }
}
