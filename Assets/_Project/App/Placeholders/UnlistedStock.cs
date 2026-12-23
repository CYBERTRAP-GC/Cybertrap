using Cybertrap.Core.Market;

namespace Cybertrap.App.Placeholders
{
    /// <summary>Stands for the stock model until it exists (T039): it has no quote, and the banner says so.</summary>
    internal sealed class UnlistedStock : IStockTicker
    {
        public bool TryRead(out StockQuote quote)
        {
            quote = default;
            return false;
        }
    }
}
