namespace Cybertrap.Core.Market
{
    /// <summary>
    /// What the market learns from outside the hosts. The module that makes it happen publishes it; what
    /// the stock model can see for itself (sites hit, spread stopped) is not listed.
    /// </summary>
    public enum MarketNews
    {
        /// <summary>From then on the price cannot recover above its ceiling.</summary>
        CrisisDeclared,

        /// <summary>Counts once per game.</summary>
        RansomNote,

        /// <summary>A partial leak of data.</summary>
        DataLeak,

        ClumsyStatement,
        LateNotification,
        GoodCommunication,
        BossStepPassed,
    }
}
