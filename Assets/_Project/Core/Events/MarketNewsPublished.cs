using Cybertrap.Core.Market;

namespace Cybertrap.Core.Events
{
    public readonly struct MarketNewsPublished : IGameEvent
    {
        public MarketNewsPublished(MarketNews news)
        {
            News = news;
        }

        public MarketNews News { get; }
    }
}
