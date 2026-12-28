namespace Cybertrap.Core.Market
{
    /// <summary>The prices that matter.</summary>
    public sealed class StockLevels
    {
        public StockLevels(double start, double defeatBelow, double recoveryCeiling)
        {
            Start = SettingsCheck.Range(start, 1, MarketLimits.MaxPrice, "startPrice");
            DefeatBelow = SettingsCheck.Range(defeatBelow, 0, start, "defeatBelowPrice");
            RecoveryCeiling = SettingsCheck.Range(recoveryCeiling, defeatBelow, start, "recoveryCeilingPrice");
        }

        public double Start { get; }

        /// <summary>Under this price the game is lost.</summary>
        public double DefeatBelow { get; }

        /// <summary>The highest a recovery can take the price once the crisis is declared.</summary>
        public double RecoveryCeiling { get; }
    }
}
