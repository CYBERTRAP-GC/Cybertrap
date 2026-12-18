namespace Cybertrap.Core.Clock
{
    /// <summary>
    /// What the clock needs to resume exactly where it was: for a snapshot (autosave, network join).
    /// Settings are not part of it, they come from the data files.
    /// </summary>
    public readonly struct ClockState
    {
        public ClockState(long stepCount, int speedLevelIndex, bool isPaused, double pendingSteps)
        {
            StepCount = stepCount;
            SpeedLevelIndex = speedLevelIndex;
            IsPaused = isPaused;
            PendingSteps = pendingSteps;
        }

        /// <summary>Steps handed out since the game started.</summary>
        public long StepCount { get; }

        public int SpeedLevelIndex { get; }

        public bool IsPaused { get; }

        /// <summary>The part of a step already earned but not yet due, in [0, 1).</summary>
        public double PendingSteps { get; }
    }
}
