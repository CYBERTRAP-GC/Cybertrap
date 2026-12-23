namespace Cybertrap.Core.Market
{
    /// <summary>Where the current quote is read. The stock model of the Economy module implements it (T039).</summary>
    public interface IStockTicker
    {
        /// <returns>False while there is no quote to show.</returns>
        bool TryRead(out StockQuote quote);
    }
}
