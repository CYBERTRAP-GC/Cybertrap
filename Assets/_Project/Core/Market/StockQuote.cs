namespace Cybertrap.Core.Market
{
    /// <summary>The price of the share and how far it moved since its reference price.</summary>
    public readonly struct StockQuote
    {
        public StockQuote(double price, double changePercent)
        {
            Price = price;
            ChangePercent = changePercent;
        }

        /// <summary>In euros.</summary>
        public double Price { get; }

        public double ChangePercent { get; }
    }
}
