using System;

namespace Garden.Core
{
    /// <summary>
    /// Counts completed exercise repetitions on the way to the flower bed.
    /// Each repetition moves the gardener to the next waypoint; after the last one the journey is over.
    /// Extra repetitions after arrival are ignored.
    /// </summary>
    public sealed class JourneyProgress
    {
        public int Total { get; }

        public int Completed { get; private set; }

        public bool IsComplete => Completed >= Total;

        public JourneyProgress(int totalRepetitions)
        {
            if (totalRepetitions < 1)
                throw new ArgumentOutOfRangeException(nameof(totalRepetitions), "At least one repetition is needed.");
            Total = totalRepetitions;
        }

        /// <summary>Records one repetition. Returns true if it moved the gardener on, false if the journey was already over.</summary>
        public bool Register()
        {
            if (IsComplete)
                return false;
            Completed++;
            return true;
        }

        public void Reset() => Completed = 0;
    }
}
