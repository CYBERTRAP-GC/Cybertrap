using System;
using Cybertrap.Core.Events;
using Cybertrap.Core.Loop;
using Cybertrap.Core.Market;
using Cybertrap.Core.Model;

namespace Cybertrap.Economy
{
    /// <summary>
    /// The share price (US33, record 0006). It falls while hosts are unavailable and when they get
    /// encrypted, comes back a little when they are restored, and moves once on each piece of news.
    /// </summary>
    public sealed class StockModel : ISimulationSystem, IStockTicker, IDisposable
    {
        private readonly ItModel _model;
        private readonly StockSettings _settings;
        private readonly IHostStates _hosts;
        private readonly HostSurvey _survey;
        private readonly double _minutesPerStep;
        private readonly IDisposable _newsSubscription;
        private readonly bool[] _sitesHit;
        private double _price;
        private double _encryptedShare;
        private int _originSite = ItModel.NoSite;
        private bool _spreadStopped;
        private bool _ransomNoteSeen;
        private bool _crisisDeclared;

        public StockModel(
            ItModel model, StockSettings settings, int stepsPerGameSecond, IHostStates hosts, IEventStream events)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _hosts = hosts ?? throw new ArgumentNullException(nameof(hosts));
            _survey = new HostSurvey(model);
            _sitesHit = new bool[model.Sites.Count];
            _minutesPerStep = 1 / (stepsPerGameSecond * EconomyConstants.SecondsPerMinute);
            _price = settings.Levels.Start;
            _newsSubscription = (events ?? throw new ArgumentNullException(nameof(events)))
                .Subscribe<MarketNewsPublished>(published => Hear(published.News));
        }

        public double Price => _price;

        public bool TryRead(out StockQuote quote)
        {
            double start = _settings.Levels.Start;
            quote = new StockQuote(_price, (_price - start) / start * EconomyConstants.PercentPerUnit);
            return true;
        }

        public void Step(in StepContext context)
        {
            _survey.Look(_hosts);
            if (_originSite == ItModel.NoSite)
            {
                _originSite = _survey.CompromisedSite;
            }

            FollowHosts();
            HitNewSites();
            NoticeTheSpreadStopping();
        }

        public void Dispose()
        {
            _newsSubscription.Dispose();
        }

        public StockState Capture()
        {
            return new StockState
            {
                Price = _price,
                EncryptedShare = _encryptedShare,
                OriginSite = _originSite,
                SitesHit = (bool[])_sitesHit.Clone(),
                SpreadStopped = _spreadStopped,
                RansomNoteSeen = _ransomNoteSeen,
                CrisisDeclared = _crisisDeclared,
            };
        }

        public void Restore(StockState state)
        {
            if (state?.SitesHit?.Length != _sitesHit.Length
                || state.OriginSite < ItModel.NoSite || state.OriginSite >= _sitesHit.Length)
            {
                throw new ArgumentException($"the saved price is not for {_sitesHit.Length} sites", nameof(state));
            }

            _price = state.Price;
            _encryptedShare = state.EncryptedShare;
            _originSite = state.OriginSite;
            state.SitesHit.CopyTo(_sitesHit, 0);
            _spreadStopped = state.SpreadStopped;
            _ransomNoteSeen = state.RansomNoteSeen;
            _crisisDeclared = state.CrisisDeclared;
        }

        private void FollowHosts()
        {
            StockRates rates = _settings.Rates;
            double newlyEncrypted = _survey.EncryptedShare - _encryptedShare;
            _encryptedShare = _survey.EncryptedShare;
            double change = -rates.OutageLossPerGameMinute * _survey.UnavailableShare * _minutesPerStep;
            change -= newlyEncrypted * (newlyEncrypted > 0 ? rates.EncryptionLoss : rates.RestorationGain);
            Move(change);
        }

        private void HitNewSites()
        {
            foreach (Site site in _model.Sites)
            {
                if (site.Index != _originSite && !_sitesHit[site.Index] && _survey.IsEncryptedAt(site.Index))
                {
                    _sitesHit[site.Index] = true;
                    Move(site.IsMarketCritical ? _settings.Changes.MarketSiteHit : _settings.Changes.NewSiteHit);
                }
            }
        }

        // Once per game: there was an attack and nothing the attacker holds is still connected.
        private void NoticeTheSpreadStopping()
        {
            if (!_spreadStopped && _originSite != ItModel.NoSite && !_survey.AttackerActive)
            {
                _spreadStopped = true;
                Move(_settings.Changes.SpreadStopped);
            }
        }

        private void Hear(MarketNews news)
        {
            if (news == MarketNews.CrisisDeclared)
            {
                _crisisDeclared = true;
                return;
            }

            if (news == MarketNews.RansomNote)
            {
                if (_ransomNoteSeen)
                {
                    return;
                }

                _ransomNoteSeen = true;
            }

            Move(_settings.ChangeFor(news));
        }

        // The ceiling stops a rise; it never pushes down a price that is already above it.
        private void Move(double change)
        {
            double next = _price + change;
            if (change > 0 && _crisisDeclared)
            {
                next = Math.Min(next, Math.Max(_price, _settings.Levels.RecoveryCeiling));
            }

            _price = Math.Max(0, next);
        }
    }
}
