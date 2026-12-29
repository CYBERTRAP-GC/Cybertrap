using System.Linq;
using System.Text;
using Cybertrap.Content.Alerts;
using Cybertrap.Content.Balance;
using Cybertrap.Content.Schema;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Market;
using Cybertrap.Core.Model;
using Cybertrap.Session;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.State
{
    /// <summary>A game on the real data files, saved and loaded back.</summary>
    public sealed class GameSessionTests
    {
        private const ulong Seed = 20270104;

        // One second of real time is ten steps at the first speed of clock.json.
        private const double FrameSeconds = 1;
        private const int FramesBeforeSave = 9;
        private const int FramesAfterSave = 60;

        // The script infects its first host after 48 frames: by this one the attack has spread.
        private const int FramesIntoTheOutbreak = 300;

        private static readonly Actor Analyst = new Actor(ActorRole.SocAnalyst, "p1");

        private static GameSession NewSession(ulong seed = Seed)
        {
            ItModel model = ItModelLoader.Load(DataFiles.Read(DataFiles.ItModelPath)).Model;
            AlertCatalog catalog = AlertCatalogCsvReader.Read(DataFiles.Read(DataFiles.PrototypeAlertsPath)).Value;
            var clock = ClockBalanceLoader.Load(
                new BalanceSource("clock.json", DataFiles.Read("_Project/Data/Balance/clock.json")));
            var propagation = PropagationBalanceLoader.Load(new BalanceSource(
                "propagation.json", DataFiles.Read("_Project/Data/Balance/propagation.json")));
            var economy = EconomyBalanceLoader.Load(
                new BalanceSource("economy.json", DataFiles.Read("_Project/Data/Balance/economy.json")));
            return new GameSession(new SessionSetup
            {
                Model = model,
                Catalog = catalog,
                Script = AlertScriptLoader.Load(
                    DataFiles.Read(DataFiles.PrototypeAlertScriptPath), catalog, model).Value,
                Clock = clock.Settings,
                Propagation = propagation.Settings,
                Economy = economy.Settings,
                Seed = seed,
            });
        }

        private static void Run(GameSession session, int frames)
        {
            for (int i = 0; i < frames; i++)
            {
                session.RunFrame(FrameSeconds);
            }
        }

        /// <summary>A game far enough for alerts to be there, with one of them held true.</summary>
        private static GameSession PlayedSession()
        {
            GameSession session = NewSession();
            Run(session, FramesBeforeSave);
            session.Commands.Submit(Analyst, new QualifyAlertCommand(2, AlertVerdict.TruePositive));
            session.RunFrame(FrameSeconds);
            return session;
        }

        private static string Describe(GameSession session)
        {
            var text = new StringBuilder();
            text.Append(session.Clock.StepCount);
            session.Stock.TryRead(out StockQuote quote);
            text.Append($"|{quote.Price:R}");
            for (int i = 0; i < session.Alerts.Count; i++)
            {
                AlertEntry alert = session.Alerts.At(i);
                text.Append($"|{alert.Number} {alert.AlertId} {alert.HostIndex} {alert.Step} ");
                text.Append(session.Alerts.VerdictOf(alert.Number));
            }

            for (int i = 0; i < session.Hosts.Count; i++)
            {
                if (session.Hosts.StateOf(i) != HostState.Healthy)
                {
                    text.Append($"|{i}:{session.Hosts.StateOf(i)}");
                }
            }

            foreach (CommandRecord record in session.Commands.Journal)
            {
                text.Append($"|{record.Sequence} {record.Step} {record.TypeId}");
            }

            return text.ToString();
        }

        [Test]
        public void Load_ASaveInANewSession_GivesTheSameGameAndItGoesOnTheSame()
        {
            GameSession played = PlayedSession();
            string save = played.Save();
            GameSession loaded = NewSession(1);

            Assert.That(loaded.TryLoad(save, out string error), Is.True, error);
            Assert.That(Describe(loaded), Is.EqualTo(Describe(played)));
            Run(played, FramesAfterSave);
            Run(loaded, FramesAfterSave);

            Assert.That(Describe(loaded), Is.EqualTo(Describe(played)));
        }

        [Test]
        public void Load_ASaveWhilePlaying_GoesBackToIt()
        {
            GameSession session = PlayedSession();
            string save = session.Save();
            string atSave = Describe(session);
            Run(session, FramesAfterSave);
            Assert.That(Describe(session), Is.Not.EqualTo(atSave));
            int revision = session.Alerts.Revision;

            Assert.That(session.TryLoad(save, out string error), Is.True, error);

            Assert.That(Describe(session), Is.EqualTo(atSave));
            Assert.That(session.Alerts.Revision, Is.Not.EqualTo(revision));
        }

        [Test]
        public void Load_ASaveInTheMiddleOfTheOutbreak_SpreadsTheSame()
        {
            GameSession played = NewSession();
            Run(played, FramesIntoTheOutbreak);
            Assert.That(Held(played), Is.GreaterThan(1));
            GameSession loaded = NewSession(1);
            Assert.That(loaded.TryLoad(played.Save(), out string error), Is.True, error);

            Run(played, FramesAfterSave);
            Run(loaded, FramesAfterSave);

            Assert.That(Describe(loaded), Is.EqualTo(Describe(played)));
        }

        [Test]
        public void RunFrame_DuringTheOutbreak_TheSharePriceFalls()
        {
            GameSession session = NewSession();
            session.Stock.TryRead(out StockQuote before);

            Run(session, FramesIntoTheOutbreak);

            session.Stock.TryRead(out StockQuote after);
            Assert.That(after.Price, Is.LessThan(before.Price));
        }

        private static int Held(GameSession session)
        {
            return Enumerable.Range(0, session.Hosts.Count).Count(i =>
                session.Hosts.StateOf(i) == HostState.Infected || session.Hosts.StateOf(i) == HostState.Encrypted);
        }

        [Test]
        public void Save_TheSameGameTwice_GivesTheSameText()
        {
            Assert.That(PlayedSession().Save(), Is.EqualTo(PlayedSession().Save()));
        }

        [TestCase("not json", "not a save")]
        [TestCase("{ \"schemaVersion\": 2 }", "schemaVersion")]
        [TestCase("{ \"schemaVersion\": 1 }", "not a save")]
        public void Load_BadText_ChangesNothing(string save, string expected)
        {
            GameSession session = PlayedSession();
            string before = Describe(session);

            Assert.That(session.TryLoad(save, out string error), Is.False);

            Assert.That(error, Does.Contain(expected));
            Assert.That(Describe(session), Is.EqualTo(before));
        }

        [Test]
        public void Load_ASaveWithAnAlertThisGameDoesNotHave_ChangesNothing()
        {
            GameSession session = PlayedSession();
            string save = session.Save().Replace("\"AL001\"", "\"AL999\"");
            Run(session, FramesAfterSave);
            string before = Describe(session);

            Assert.That(session.TryLoad(save, out string error), Is.False);

            Assert.That(error, Is.Not.Empty);
            Assert.That(Describe(session), Is.EqualTo(before));
        }

        [Test]
        public void Save_RunsTheWaitingCommandsFirst()
        {
            GameSession session = PlayedSession();
            int journal = session.Commands.Journal.Count;
            session.Commands.Submit(Analyst, new QualifyAlertCommand(1, AlertVerdict.FalsePositive));

            string save = session.Save();
            GameSession loaded = NewSession();
            loaded.TryLoad(save, out _);

            Assert.That(loaded.Commands.Journal.Count, Is.EqualTo(journal + 1));
            Assert.That(loaded.Alerts.VerdictOf(1), Is.EqualTo(AlertVerdict.FalsePositive));
            Assert.That(loaded.Commands.Journal.Last().Actor.PlayerId, Is.EqualTo("p1"));
        }
    }
}
