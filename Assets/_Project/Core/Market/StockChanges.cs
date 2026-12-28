namespace Cybertrap.Core.Market
{
    /// <summary>The one-off moves of the price, each with its sign.</summary>
    public sealed class StockChanges
    {
        public double RansomNote { get; set; }

        /// <summary>The first encrypted host of a site the attack did not start in.</summary>
        public double NewSiteHit { get; set; }

        /// <summary>The same, for the site the market watches.</summary>
        public double MarketSiteHit { get; set; }

        public double DataLeak { get; set; }

        public double ClumsyStatement { get; set; }

        public double LateNotification { get; set; }

        public double GoodCommunication { get; set; }

        public double SpreadStopped { get; set; }

        public double BossStepPassed { get; set; }
    }
}
