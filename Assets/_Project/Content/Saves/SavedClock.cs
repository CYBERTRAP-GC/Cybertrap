using Cybertrap.Core.Clock;

namespace Cybertrap.Content.Saves
{
    internal sealed class SavedClock
    {
        public long StepCount { get; set; }

        public int SpeedLevelIndex { get; set; }

        public bool IsPaused { get; set; }

        public double PendingSteps { get; set; }

        public static SavedClock From(ClockState state)
        {
            return new SavedClock
            {
                StepCount = state.StepCount,
                SpeedLevelIndex = state.SpeedLevelIndex,
                IsPaused = state.IsPaused,
                PendingSteps = state.PendingSteps,
            };
        }

        public ClockState ToState()
        {
            return new ClockState(StepCount, SpeedLevelIndex, IsPaused, PendingSteps);
        }
    }
}
