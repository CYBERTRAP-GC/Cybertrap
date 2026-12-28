using System;
using System.Linq;
using Cybertrap.Content.Schema;
using Cybertrap.Core.Events;
using Cybertrap.Core.Loop;
using Cybertrap.Core.Market;
using Cybertrap.Core.Model;
using Cybertrap.Economy;
using Cybertrap.Simulation.Hosts;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Market
{
    public sealed class StockModelTests
    {
        private const string ModelPath = "_Project/Tests/EditMode/Model/TestData/it-model.v2.test-data.json";

        // One step per game second, so a minute is sixty steps.
        private const int Minute = 60;
        private const double Start = 100;
        private const double OutageLoss = 1;
        private const double EncryptionLoss = 40;
        private const double RestorationGain = 10;
        private const double RansomNote = -5;
        private const double NewSite = -4;
        private const double MarketSite = -7;
        private const double Clumsy = -6;
        private const double Good = 3;
        private const double Stopped = 2;
        private const double Ceiling = 85;
        private const double Within = 1e-9;

        // Paris weighs 60 of 100 and has eight hosts; London weighs 40 and has three.
        private const double ParisHost = 0.6 / 8;
        private const double LondonHost = 0.4 / 3;

        private ItModel _model;
        private HostTable _hosts;
        private EventBus _events;
        private HostAutomaton _automaton;
        private StockModel _stock;
        private long _step;

        [SetUp]
        public void SetUp()
        {
            _model = ItModelLoader.Load(DataFiles.Read(ModelPath)).Model;
            _hosts = new HostTable(_model.Hosts.Count);
            _events = new EventBus();
            _automaton = new HostAutomaton(_hosts, _events);
            _stock = NewStock(outageLoss: 0);
            _step = 0;
        }

        private StockModel NewStock(double outageLoss)
        {
            var changes = new StockChanges
            {
                RansomNote = RansomNote,
                NewSiteHit = NewSite,
                MarketSiteHit = MarketSite,
                ClumsyStatement = Clumsy,
                GoodCommunication = Good,
                SpreadStopped = Stopped,
            };
            var settings = new StockSettings(
                new StockLevels(Start, 60, Ceiling), new StockRates(outageLoss, EncryptionLoss, RestorationGain),
                changes);
            return new StockModel(_model, settings, 1, _hosts, _events);
        }

        private void Apply(string hostId, params HostTrigger[] triggers)
        {
            foreach (HostTrigger trigger in triggers)
            {
                _automaton.TryApply(_model.Hosts.Single(host => host.Id == hostId).Index, trigger);
            }
        }

        private void Encrypt(string hostId)
        {
            Apply(hostId, HostTrigger.Infect, HostTrigger.Encrypt);
        }

        private void Run(int steps = 1)
        {
            for (int i = 0; i < steps; i++)
            {
                _stock.Step(new StepContext(++_step, null, _events, null));
                _events.FlushUntilEmpty(_step);
            }
        }

        private void Hear(params MarketNews[] news)
        {
            foreach (MarketNews one in news)
            {
                _events.Publish(new MarketNewsPublished(one));
            }

            _events.FlushUntilEmpty(_step);
        }

        [Test]
        public void TryRead_BeforeAnything_QuotesTheStartPrice()
        {
            Run(Minute);

            Assert.That(_stock.TryRead(out StockQuote quote), Is.True);
            Assert.That(quote.Price, Is.EqualTo(Start));
            Assert.That(quote.ChangePercent, Is.Zero);
        }

        [Test]
        public void Step_UnavailableHosts_CostTheirWeightedShareEachMinute()
        {
            _stock.Dispose();
            _stock = NewStock(OutageLoss);
            Apply("LON-WS-001", HostTrigger.Isolate);

            Run(Minute);

            Assert.That(_stock.Price, Is.EqualTo(Start - OutageLoss * LondonHost).Within(Within));
        }

        [Test]
        public void Step_NewlyEncryptedHost_CostsItsShareOnce()
        {
            Encrypt("PAR-WS-001");

            Run(Minute);

            Assert.That(_stock.Price, Is.EqualTo(Start - EncryptionLoss * ParisHost).Within(Within));
        }

        [Test]
        public void Step_IsolatingAnEncryptedHost_GivesNothingBack()
        {
            Encrypt("PAR-WS-001");
            Run();
            double encrypted = _stock.Price;

            Apply("PAR-WS-001", HostTrigger.Isolate);
            Run();

            // The attacker no longer holds anything that is connected: the spread is stopped.
            Assert.That(_stock.Price, Is.EqualTo(encrypted + Stopped).Within(Within));
        }

        [Test]
        public void Step_RestoredHost_GivesBackPartOfItsShare()
        {
            Encrypt("PAR-WS-001");
            Encrypt("PAR-WS-002");
            Run();
            double encrypted = _stock.Price;

            Apply("PAR-WS-001", HostTrigger.Clean);
            Run();

            Assert.That(_stock.Price, Is.EqualTo(encrypted + RestorationGain * ParisHost).Within(Within));
        }

        [Test]
        public void Step_FirstEncryptionOfAnotherSite_HitsOnce()
        {
            Encrypt("LON-WS-001");
            Run();
            double start = _stock.Price;

            // Paris is not where it started, and it is not the site the market watches.
            Encrypt("PAR-WS-001");
            Run();
            Encrypt("PAR-WS-002");
            Run();

            Assert.That(
                _stock.Price,
                Is.EqualTo(start + NewSite - EncryptionLoss * 2 * ParisHost).Within(Within));
        }

        [Test]
        public void Step_TheMarketSiteHit_CostsMore()
        {
            Encrypt("PAR-WS-001");
            Run();
            double start = _stock.Price;

            Encrypt("LON-WS-001");
            Run();

            Assert.That(
                _stock.Price, Is.EqualTo(start + MarketSite - EncryptionLoss * LondonHost).Within(Within));
        }

        [Test]
        public void Step_SpreadStopped_CountsOncePerGame()
        {
            Apply("PAR-WS-001", HostTrigger.Infect);
            Run();
            Apply("PAR-WS-001", HostTrigger.Isolate);
            Run(2);
            Apply("PAR-WS-001", HostTrigger.Release);
            Run();
            Apply("PAR-WS-001", HostTrigger.Isolate);
            Run();

            Assert.That(_stock.Price, Is.EqualTo(Start + Stopped).Within(Within));
        }

        [Test]
        public void News_RansomNoteCountsOnceAndStatementsEachTime()
        {
            Hear(MarketNews.RansomNote, MarketNews.RansomNote, MarketNews.ClumsyStatement, MarketNews.ClumsyStatement);

            Assert.That(_stock.Price, Is.EqualTo(Start + RansomNote + 2 * Clumsy).Within(Within));
        }

        [Test]
        public void News_AfterTheCrisisIsDeclared_CannotLiftThePriceAboveTheCeiling()
        {
            Hear(MarketNews.GoodCommunication);
            Assert.That(_stock.Price, Is.EqualTo(Start + Good), "no ceiling before the declaration");

            Hear(MarketNews.CrisisDeclared, MarketNews.GoodCommunication);
            Assert.That(_stock.Price, Is.EqualTo(Start + Good), "the ceiling never pushes a price down");

            Hear(MarketNews.ClumsyStatement, MarketNews.ClumsyStatement, MarketNews.ClumsyStatement);
            Hear(MarketNews.GoodCommunication, MarketNews.GoodCommunication, MarketNews.GoodCommunication);
            Assert.That(_stock.Price, Is.EqualTo(Ceiling).Within(Within));
        }

        [Test]
        public void Price_NeverGoesUnderZero()
        {
            for (int i = 0; i < Minute; i++)
            {
                Hear(MarketNews.ClumsyStatement);
            }

            Assert.That(_stock.Price, Is.Zero);
        }

        [Test]
        public void Restore_CapturedPrice_GoesOnFromIt()
        {
            Encrypt("PAR-WS-001");
            Hear(MarketNews.RansomNote, MarketNews.CrisisDeclared);
            Run();
            StockState state = _stock.Capture();
            double price = _stock.Price;
            StockModel loaded = NewStock(outageLoss: 0);

            loaded.Restore(state);
            _stock.Dispose();
            _stock = loaded;
            Run();
            Hear(MarketNews.RansomNote);

            Assert.That(_stock.Price, Is.EqualTo(price).Within(Within));
        }

        [Test]
        public void Restore_PriceOfAnotherModel_Throws()
        {
            var state = new StockState { SitesHit = new bool[1] };

            Assert.Throws<ArgumentException>(() => _stock.Restore(state));
        }
    }
}
