namespace Cybertrap.Core.Propagation
{
    /// <summary>The bounds that keep a balance file meaningful. Not balance values.</summary>
    public static class PropagationLimits
    {
        public const int MinTickPeriodGameSeconds = 1;
        public const int MaxTickPeriodGameSeconds = 3600;
        public const double MaxRatePerGameMinute = 100;

        /// <summary>A day of crisis time.</summary>
        public const int MaxDelayGameSeconds = 86400;

        public const int MaxPercent = 100;
        public const int MaxAlertsPerVlan = 10000;
    }
}
