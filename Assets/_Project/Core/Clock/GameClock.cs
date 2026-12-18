using System;

namespace Cybertrap.Core.Clock
{
    /// <summary>
    /// The game clock. Real time goes in, whole simulation steps come out: the caller runs the
    /// steps, the clock only counts them. Time is an integer step counter, so a replay or a
    /// network peer gets the same steps whatever the frame rate was.
    /// Pause is a flag kept apart from the speed level: resuming restores the level it had.
    /// </summary>
    public sealed class GameClock
    {
        private readonly ClockSettings _settings;
        private long _stepCount;
        private int _speedLevelIndex;
        private bool _isPaused;
        private double _pendingSteps;

        public GameClock(ClockSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _speedLevelIndex = settings.DefaultSpeedLevelIndex;
        }

        public ClockSettings Settings => _settings;

        /// <summary>Steps handed out since the game started.</summary>
        public long StepCount => _stepCount;

        /// <summary>Game time elapsed, in game seconds.</summary>
        public double GameSeconds => (double)_stepCount / _settings.StepsPerGameSecond;

        public int SpeedLevelIndex => _speedLevelIndex;

        /// <summary>The multiplier of the current speed level (the base tempo is not included).</summary>
        public double SpeedLevel => _settings.SpeedLevels[_speedLevelIndex];

        public bool IsPaused => _isPaused;

        /// <summary>Game seconds per real second right now: 0 while paused.</summary>
        public double EffectiveSpeed => _isPaused ? 0 : _settings.GameSecondsPerRealSecond(_speedLevelIndex);

        /// <summary>
        /// Adds elapsed real time and returns how many steps are now due (the caller runs them).
        /// Nothing is earned while paused. A NaN, infinite or negative delta is ignored: a timer
        /// glitch must not crash or rewind the game. More than the step cap is dropped, not
        /// postponed, so a long freeze does not trigger a burst of catch-up.
        /// </summary>
        public int Advance(double realSeconds)
        {
            if (_isPaused || !(realSeconds > 0) || double.IsInfinity(realSeconds))
            {
                return 0;
            }

            double due = _pendingSteps + realSeconds * _settings.StepsPerRealSecond(_speedLevelIndex);
            if (double.IsInfinity(due))
            {
                due = _settings.MaxStepsPerAdvance;
            }

            double whole = Math.Floor(due);
            int steps = (int)Math.Min(whole, _settings.MaxStepsPerAdvance);
            _pendingSteps = due - whole;
            _stepCount += steps;
            return steps;
        }

        public void Pause()
        {
            _isPaused = true;
        }

        public void Resume()
        {
            _isPaused = false;
        }

        public void SetSpeedLevel(int speedLevelIndex)
        {
            CheckSpeedLevelIndex(speedLevelIndex, nameof(speedLevelIndex));
            _speedLevelIndex = speedLevelIndex;
        }

        public ClockState Capture()
        {
            return new ClockState(_stepCount, _speedLevelIndex, _isPaused, _pendingSteps);
        }

        /// <summary>Puts the clock back in a captured state. Throws, leaving the clock unchanged, if it does not fit these settings.</summary>
        public void Restore(ClockState state)
        {
            if (state.StepCount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(state), "the step count cannot be negative");
            }

            CheckSpeedLevelIndex(state.SpeedLevelIndex, nameof(state));
            if (!(state.PendingSteps >= 0 && state.PendingSteps < 1))
            {
                throw new ArgumentOutOfRangeException(nameof(state), "the pending steps must be in [0, 1)");
            }

            _stepCount = state.StepCount;
            _speedLevelIndex = state.SpeedLevelIndex;
            _isPaused = state.IsPaused;
            _pendingSteps = state.PendingSteps;
        }

        private void CheckSpeedLevelIndex(int index, string paramName)
        {
            if (index < 0 || index >= _settings.SpeedLevels.Count)
            {
                throw new ArgumentOutOfRangeException(paramName, index, "no such speed level");
            }
        }
    }
}
