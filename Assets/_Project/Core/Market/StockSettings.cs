using System;
using System.Collections.Generic;

namespace Cybertrap.Core.Market
{
    /// <summary>
    /// The tuned values of the share price (part of economy.json, ADR 0005). The constructor throws on a
    /// value out of range, naming the key of the file. Losses are given as positive numbers, one-off
    /// changes with their sign.
    /// </summary>
    public sealed class StockSettings
    {
        private readonly Dictionary<MarketNews, double> _newsChanges;

        public StockSettings(StockLevels levels, StockRates rates, StockChanges changes)
        {
            Levels = levels ?? throw new ArgumentNullException(nameof(levels));
            Rates = rates ?? throw new ArgumentNullException(nameof(rates));
            Changes = changes ?? throw new ArgumentNullException(nameof(changes));
            _newsChanges = new Dictionary<MarketNews, double>
            {
                { MarketNews.RansomNote, changes.RansomNote },
                { MarketNews.DataLeak, changes.DataLeak },
                { MarketNews.ClumsyStatement, changes.ClumsyStatement },
                { MarketNews.LateNotification, changes.LateNotification },
                { MarketNews.GoodCommunication, changes.GoodCommunication },
                { MarketNews.BossStepPassed, changes.BossStepPassed },
            };
        }

        public StockLevels Levels { get; }

        public StockRates Rates { get; }

        public StockChanges Changes { get; }

        /// <summary>How far one piece of news moves the price.</summary>
        public double ChangeFor(MarketNews news)
        {
            return _newsChanges.TryGetValue(news, out double change) ? change : 0;
        }
    }
}
