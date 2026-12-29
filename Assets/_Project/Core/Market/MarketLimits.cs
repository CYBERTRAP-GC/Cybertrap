namespace Cybertrap.Core.Market
{
    /// <summary>The bounds that keep a balance file meaningful. Not balance values.</summary>
    public static class MarketLimits
    {
        public const double MaxPrice = 10000;
        public const int MaxBudgetUnits = 1000000;

        /// <summary>A day of crisis time.</summary>
        public const int MaxDurationGameSeconds = 86400;

        public const double MaxSpeedFactor = 100;
    }
}
