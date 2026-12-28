using System;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>
    /// Crisis01: 0 on a normal day, 1 once the crisis is declared, moving at a constant speed in between.
    /// The 3D light and the interface both read this one value. Presentation only, not a simulation state.
    /// </summary>
    public sealed class CrisisBlend
    {
        private readonly float _durationSeconds;

        public CrisisBlend(float durationSeconds)
        {
            if (!(durationSeconds > 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(durationSeconds), durationSeconds, "Must be positive.");
            }

            _durationSeconds = durationSeconds;
        }

        public bool Declared { get; set; }

        public float Value { get; private set; }

        public void Advance(float seconds)
        {
            var step = seconds / _durationSeconds;
            Value = Declared ? Math.Min(1f, Value + step) : Math.Max(0f, Value - step);
        }
    }
}
