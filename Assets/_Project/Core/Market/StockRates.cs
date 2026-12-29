namespace Cybertrap.Core.Market
{
    /// <summary>
    /// How the price follows the hosts. A share is the part of the hosts concerned, weighted by the
    /// activity of their site, from 0 to 1.
    /// </summary>
    public sealed class StockRates
    {
        public StockRates(double outageLossPerGameMinute, double encryptionLoss, double restorationGain)
        {
            OutageLossPerGameMinute = Check(outageLossPerGameMinute, "fullOutagePriceLossPerGameMinute");
            EncryptionLoss = Check(encryptionLoss, "fullEncryptionPriceLoss");
            RestorationGain = Check(restorationGain, "fullRestorationPriceGain");
        }

        /// <summary>Lost each game minute while everything is unavailable.</summary>
        public double OutageLossPerGameMinute { get; }

        /// <summary>Lost when everything gets encrypted.</summary>
        public double EncryptionLoss { get; }

        /// <summary>Regained when everything encrypted is restored.</summary>
        public double RestorationGain { get; }

        private static double Check(double value, string key)
        {
            return SettingsCheck.Range(value, 0, MarketLimits.MaxPrice, key);
        }
    }
}
