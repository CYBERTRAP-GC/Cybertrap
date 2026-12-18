namespace Cybertrap.Core.Clock
{
    /// <summary>
    /// Bounds a clock setting must stay within. They are technical limits that keep the clock
    /// well-defined (no zero or huge rate), not balance values: the tuned values are in clock.json.
    /// </summary>
    public static class ClockLimits
    {
        public const int MinStepsPerGameSecond = 1;
        public const int MaxStepsPerGameSecond = 1000;

        public const double MinBaseTempo = 0.001;
        public const double MaxBaseTempo = 1000;

        public const int MinSpeedLevelCount = 1;
        public const int MaxSpeedLevelCount = 8;
        public const double MinSpeedLevel = 0.001;
        public const double MaxSpeedLevel = 100;

        public const int MinStepsPerAdvance = 1;
        public const int MaxStepsPerAdvance = 10000;
    }
}
