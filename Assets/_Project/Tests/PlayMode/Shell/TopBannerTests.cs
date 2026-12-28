using Cybertrap.Core.Acts;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Market;
using Cybertrap.Core.Text;
using Cybertrap.UI.Shell;
using Cybertrap.UI.Theme;
using NUnit.Framework;
using UnityEngine.UIElements;

namespace Cybertrap.Tests.PlayMode.Shell
{
    public sealed class TopBannerTests
    {
        private static readonly Actor Player = new Actor(ActorRole.CrisisLead, "test");

        private TextTable _texts;
        private GameClock _clock;
        private CommandBus _commands;
        private FakeStock _stock;
        private FakeActs _acts;

        [SetUp]
        public void SetUp()
        {
            _texts = TestTexts.Load();
            _clock = new GameClock(new ClockSettings(1, 1, new[] { 1.0 }, 0, 1000));
            _commands = new CommandBus(() => _clock.StepCount);
            _stock = new FakeStock();
            _acts = new FakeActs { CurrentAct = ActNumbers.First };
        }

        [Test]
        public void TextTable_EveryBannerKey_IsDefined()
        {
            string[] keys =
            {
                ShellTextKeys.Company, ShellTextKeys.PriceCaption, ShellTextKeys.Price, ShellTextKeys.PriceUnknown,
                ShellTextKeys.ChangeUp, ShellTextKeys.ChangeDown, ShellTextKeys.ChangeFlat, ShellTextKeys.Act,
                ShellTextKeys.ClockCaption, ShellTextKeys.Pause, ShellTextKeys.Resume, ShellTextKeys.DecimalSeparator,
                ShellTextKeys.EmptyScreen,
            };
            foreach (string key in keys)
            {
                Assert.That(_texts.Contains(key), Is.True, $"'{key}' is missing.");
            }

            for (int act = ActNumbers.First; act <= ActNumbers.Last; act++)
            {
                Assert.That(_texts.Contains(ShellTextKeys.ActName(act)), Is.True, $"act {act} has no name.");
            }
        }

        [Test]
        public void Refresh_NoQuote_ShowsAPlaceholderAndNoChange()
        {
            TopBanner banner = NewBanner(teamMode: false);

            Assert.That(Text(banner, TopBanner.PriceName), Is.EqualTo("—,— €"));
            Assert.That(Label(banner, TopBanner.ChangeName).parent.style.display.value, Is.EqualTo(DisplayStyle.None));
        }

        [TestCase(96.1, 0.4, "96,10 €", "+0,4 %", "quote--up")]
        [TestCase(84.2, -12.4, "84,20 €", "−12,4 %", "quote--down")]
        public void Refresh_Quote_ShowsPriceAndSignedChange(
            double price, double change, string expectedPrice, string expectedChange, string expectedClass)
        {
            TopBanner banner = NewBanner(teamMode: false);

            _stock.Quote = new StockQuote(price, change);
            banner.Refresh();

            Assert.That(Text(banner, TopBanner.PriceName), Is.EqualTo(expectedPrice));
            Assert.That(Text(banner, TopBanner.ChangeName), Is.EqualTo(expectedChange));
            Assert.That(Label(banner, TopBanner.ChangeName).parent.ClassListContains(expectedClass), Is.True);
        }

        [Test]
        public void Refresh_ActAndClockMoved_AreRedrawn()
        {
            TopBanner banner = NewBanner(teamMode: false);

            _acts.CurrentAct = 3;
            _clock.Advance(75);
            banner.Refresh();

            Assert.That(Text(banner, TopBanner.ActName), Is.EqualTo("Acte 3 · Crise déclarée"));
            Assert.That(Text(banner, TopBanner.TimeName), Is.EqualTo("00:01:15"));
        }

        [Test]
        public void TogglePause_Twice_PausesThenResumesThroughCommands()
        {
            TopBanner banner = NewBanner(teamMode: false);

            banner.TogglePause();
            _commands.ExecutePending();
            banner.Refresh();

            Assert.That(_clock.IsPaused, Is.True);
            Assert.That(Text(banner, TopBanner.PauseTextName), Is.EqualTo(_texts.Get(ShellTextKeys.Resume)));

            banner.TogglePause();
            _commands.ExecutePending();
            banner.Refresh();

            Assert.That(_clock.IsPaused, Is.False);
            Assert.That(Text(banner, TopBanner.PauseTextName), Is.EqualTo(_texts.Get(ShellTextKeys.Pause)));
            Assert.That(_commands.Journal.Count, Is.EqualTo(2));
        }

        [TestCase(false, Visibility.Visible)]
        [TestCase(true, Visibility.Hidden)]
        public void PauseButton_TeamMode_IsOnlyShownToWhoMayPause(bool teamMode, Visibility expected)
        {
            TopBanner banner = NewBanner(teamMode);

            var button = banner.Root.Q<Button>(TopBanner.PauseName);

            Assert.That(button.style.visibility.value, Is.EqualTo(expected));
        }

        private TopBanner NewBanner(bool teamMode)
        {
            ClockCommands.Register(_commands, _clock, teamMode);
            var context = new ShellContext
            {
                Texts = _texts,
                Clock = _clock,
                Stock = _stock,
                Acts = _acts,
                Commands = _commands,
                Actor = Player,
            };
            var banner = new TopBanner(context, new PaletteSet());
            banner.Refresh();
            return banner;
        }

        private static Label Label(TopBanner banner, string name)
        {
            return banner.Root.Q<Label>(name);
        }

        private static string Text(TopBanner banner, string name)
        {
            return Label(banner, name).text;
        }

        private sealed class FakeStock : IStockTicker
        {
            public StockQuote? Quote { get; set; }

            public bool TryRead(out StockQuote quote)
            {
                quote = Quote.GetValueOrDefault();
                return Quote.HasValue;
            }
        }

        private sealed class FakeActs : IActProgress
        {
            public int CurrentAct { get; set; }
        }
    }
}
