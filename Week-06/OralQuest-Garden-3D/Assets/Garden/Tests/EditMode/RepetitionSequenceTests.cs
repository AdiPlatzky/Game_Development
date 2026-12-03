using Garden.Core;
using NUnit.Framework;

namespace Garden.Tests
{
    public class RepetitionSequenceTests
    {
        private RepetitionThresholds thresholds;
        private RepetitionSequence sequence;

        private const float WideOpenJaw = 0.9f;
        private const float ClosedJaw = 0.1f;
        private const float NoPucker = 0.1f;
        private const float StrongPucker = 0.9f;

        [SetUp]
        public void CreateSequence()
        {
            thresholds = new RepetitionThresholds();
            sequence = new RepetitionSequence(thresholds);
        }

        [Test]
        public void OpenThenPucker_CompletesOneRepetition()
        {
            Assert.IsFalse(sequence.Feed(true, WideOpenJaw, NoPucker));
            Assert.AreEqual(RepetitionSequence.Stage.WaitPucker, sequence.Current);
            Assert.IsTrue(sequence.Feed(true, ClosedJaw, StrongPucker));
            Assert.AreEqual(RepetitionSequence.Stage.WaitOpen, sequence.Current);
        }

        [Test]
        public void PuckerWithoutOpening_DoesNotCount()
        {
            Assert.IsFalse(sequence.Feed(true, ClosedJaw, StrongPucker));
            Assert.AreEqual(RepetitionSequence.Stage.WaitOpen, sequence.Current);
        }

        [Test]
        public void LosingTheFace_ResetsTheSequence()
        {
            sequence.Feed(true, WideOpenJaw, NoPucker);
            sequence.Feed(false, 0f, 0f);
            Assert.AreEqual(RepetitionSequence.Stage.WaitOpen, sequence.Current);
            Assert.IsFalse(sequence.Feed(true, ClosedJaw, StrongPucker));
        }

        [Test]
        public void TwoFullRepetitions_AreCountedSeparately()
        {
            int completed = 0;
            for (int i = 0; i < 2; i++)
            {
                sequence.Feed(true, WideOpenJaw, NoPucker);
                if (sequence.Feed(true, ClosedJaw, StrongPucker)) completed++;
            }
            Assert.AreEqual(2, completed);
        }

        [Test]
        public void ExactThresholdValues_Count()
        {
            sequence.Feed(true, thresholds.openJawThreshold, thresholds.openPuckerMax);
            Assert.AreEqual(RepetitionSequence.Stage.WaitPucker, sequence.Current);
            Assert.IsTrue(sequence.Feed(true, thresholds.puckerJawMax, thresholds.puckerThreshold));
        }

        [Test]
        public void OpenMouthWhilePuckered_IsNotAnOpenMouth()
        {
            sequence.Feed(true, WideOpenJaw, StrongPucker);
            Assert.AreEqual(RepetitionSequence.Stage.WaitOpen, sequence.Current);
        }

        [Test]
        public void LowerThresholds_AcceptSmallerMovements()
        {
            thresholds.openJawThreshold = 0.2f;
            sequence.Feed(true, 0.25f, NoPucker);
            Assert.AreEqual(RepetitionSequence.Stage.WaitPucker, sequence.Current);
        }

        [Test]
        public void Reset_ReturnsToWaitingForOpen()
        {
            sequence.Feed(true, WideOpenJaw, NoPucker);
            sequence.Reset();
            Assert.AreEqual(RepetitionSequence.Stage.WaitOpen, sequence.Current);
        }

        [Test]
        public void NullThresholds_Throw()
        {
            Assert.Throws<System.ArgumentNullException>(() => new RepetitionSequence(null));
        }
    }
}
