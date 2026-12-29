using System;

namespace Cybertrap.Core.Market
{
    /// <summary>Everything economy.json holds.</summary>
    public sealed class EconomySettings
    {
        public EconomySettings(StockSettings stock, PowerUpSettings powerUps)
        {
            Stock = stock ?? throw new ArgumentNullException(nameof(stock));
            PowerUps = powerUps ?? throw new ArgumentNullException(nameof(powerUps));
            powerUps.Check();
        }

        public StockSettings Stock { get; }

        public PowerUpSettings PowerUps { get; }
    }
}
