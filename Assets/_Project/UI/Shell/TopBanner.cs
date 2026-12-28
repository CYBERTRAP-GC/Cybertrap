using Cybertrap.Core.Clock;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Market;
using Cybertrap.UI.Kit;
using Cybertrap.UI.Theme;
using UnityEngine.UIElements;
using KitElements = Cybertrap.UI.Kit.Kit;

namespace Cybertrap.UI.Shell
{
    /// <summary>
    /// The banner above every screen (US42): the share price and its change, the current act, the
    /// crisis clock, and the pause button for who may pause.
    /// </summary>
    public sealed class TopBanner
    {
        public const string PriceName = "banner-price";
        public const string ChangeName = "banner-change";
        public const string ActName = "banner-act";
        public const string TimeName = "banner-time";
        public const string PauseName = "banner-pause";
        public const string PauseTextName = "banner-pause-text";

        private const string UpClass = "quote--up";
        private const string DownClass = "quote--down";

        // Built once: the icons change while the game runs.
        private static readonly string PriceUpIcon = KitClass.IconOf(KitIconId.PriceUp);
        private static readonly string PriceDownIcon = KitClass.IconOf(KitIconId.PriceDown);
        private static readonly string PlayIcon = KitClass.IconOf(KitIconId.Play);
        private static readonly string PauseIcon = KitClass.IconOf(KitIconId.Pause);

        private readonly ShellContext _context;
        private readonly Label _price;
        private readonly VisualElement _changeGroup;
        private readonly VisualElement _arrow;
        private readonly Label _change;
        private readonly Label _act;
        private readonly Label _time;
        private readonly VisualElement _pauseIcon;
        private readonly Label _pauseText;

        // What is on screen now, so a frame where nothing moved writes and allocates nothing.
        private bool _isDrawn;
        private bool _shownHasQuote;
        private StockQuote _shownQuote;
        private int _shownAct;
        private long _shownStep;
        private bool _shownPaused;

        public TopBanner(ShellContext context, PaletteSet palette)
        {
            _context = context;
            Root = Box("banner");
            Root.style.backgroundColor = palette.Slate;
            Root.style.borderBottomColor = palette.Rule;
            Root.style.color = palette.Text;

            Root.Add(NewBrand(context));

            _price = Text(string.Empty, "banner__price", PriceName);
            _arrow = KitElements.Icon(KitIconId.PriceUp, "banner__arrow");
            _change = Text(string.Empty, "banner__change", ChangeName);
            _changeGroup = Group(_arrow, _change);
            Root.Add(Group(_price, _changeGroup));

            VisualElement dot = Box("banner__act-dot");
            dot.style.backgroundColor = palette.AccentText;
            _act = Text(string.Empty, "banner__act", ActName);
            Root.Add(Group(dot, _act));

            VisualElement clockIcon = KitElements.Icon(KitIconId.Clock, "banner__clock-icon");
            clockIcon.style.unityBackgroundImageTintColor = palette.AccentText;
            _time = Text(string.Empty, "banner__time", TimeName);
            Label caption = Text(context.Texts.Get(ShellTextKeys.ClockCaption), "banner__clock-caption", null);
            Root.Add(Group(clockIcon, _time, caption));

            _pauseIcon = KitElements.Icon(KitIconId.Pause);
            _pauseIcon.style.unityBackgroundImageTintColor = palette.Text;
            _pauseText = Text(string.Empty, "banner__pause-text", PauseTextName);
            Root.Add(NewPauseButton(palette));
        }

        public VisualElement Root { get; }

        /// <summary>Brings the banner up to date with the game. Cheap when nothing changed.</summary>
        public void Refresh()
        {
            RefreshQuote();
            RefreshAct();
            RefreshClock();
            _isDrawn = true;
        }

        /// <summary>Asks for the pause or the resume. The clock changes when the command bus runs it.</summary>
        public void TogglePause()
        {
            ICommand command = _context.Clock.IsPaused
                ? (ICommand)new ResumeClockCommand()
                : new PauseClockCommand();
            _context.Commands.Submit(_context.Actor, command);
        }

        private void RefreshQuote()
        {
            bool hasQuote = _context.Stock.TryRead(out StockQuote quote);
            if (_isDrawn && hasQuote == _shownHasQuote && quote.Price == _shownQuote.Price
                && quote.ChangePercent == _shownQuote.ChangePercent)
            {
                return;
            }

            _shownHasQuote = hasQuote;
            _shownQuote = quote;
            string separator = _context.Texts.Get(ShellTextKeys.DecimalSeparator);
            string price = hasQuote
                ? StockQuoteNumbers.Price(quote.Price, separator)
                : _context.Texts.Get(ShellTextKeys.PriceUnknown);
            _price.text = _context.Texts.Format(ShellTextKeys.Price, price);

            _changeGroup.style.display = hasQuote ? DisplayStyle.Flex : DisplayStyle.None;
            if (hasQuote)
            {
                ShowChange(quote.ChangePercent, separator);
            }
        }

        private void ShowChange(double changePercent, string separator)
        {
            StockTrend trend = StockQuoteNumbers.Trend(changePercent);
            _changeGroup.EnableInClassList(UpClass, trend == StockTrend.Up);
            _changeGroup.EnableInClassList(DownClass, trend == StockTrend.Down);

            // The arrow and the sign say the direction too, so it never rests on the color alone.
            string key = ShellTextKeys.ChangeFlat;
            if (trend == StockTrend.Up)
            {
                key = ShellTextKeys.ChangeUp;
            }
            else if (trend == StockTrend.Down)
            {
                key = ShellTextKeys.ChangeDown;
            }

            // A flat price keeps the room of the arrow, so that the figures do not move.
            _arrow.style.visibility = trend == StockTrend.Flat ? Visibility.Hidden : Visibility.Visible;
            _arrow.EnableInClassList(PriceUpIcon, trend == StockTrend.Up);
            _arrow.EnableInClassList(PriceDownIcon, trend == StockTrend.Down);

            _change.text = _context.Texts.Format(key, StockQuoteNumbers.Change(changePercent, separator));
        }

        private void RefreshAct()
        {
            int act = _context.Acts.CurrentAct;
            if (_isDrawn && act == _shownAct)
            {
                return;
            }

            _shownAct = act;
            _act.text = _context.Texts.Format(
                ShellTextKeys.Act, act, _context.Texts.Get(ShellTextKeys.ActName(act)));
        }

        private void RefreshClock()
        {
            GameClock clock = _context.Clock;
            if (!_isDrawn || clock.StepCount != _shownStep)
            {
                _shownStep = clock.StepCount;
                _time.text = CrisisTime.Format(clock.StepCount, clock.Settings.StepsPerGameSecond);
            }

            if (!_isDrawn || clock.IsPaused != _shownPaused)
            {
                _shownPaused = clock.IsPaused;
                _pauseIcon.EnableInClassList(PlayIcon, clock.IsPaused);
                _pauseIcon.EnableInClassList(PauseIcon, !clock.IsPaused);
                _pauseText.text = _context.Texts.Get(clock.IsPaused ? ShellTextKeys.Resume : ShellTextKeys.Pause);
            }
        }

        private VisualElement NewPauseButton(PaletteSet palette)
        {
            var button = new Button(TogglePause) { name = PauseName };
            button.AddToClassList("banner__pause");
            button.style.backgroundColor = palette.Surface;
            button.style.color = palette.Text;
            button.style.borderTopColor = palette.Rule;
            button.style.borderRightColor = palette.Rule;
            button.style.borderBottomColor = palette.Rule;
            button.style.borderLeftColor = palette.Rule;
            button.Add(_pauseIcon);
            button.Add(_pauseText);

            // In team mode only the trainer may pause (ADR 0003). The place stays, the button does not.
            bool mayPause = _context.Commands.Check(_context.Actor, new PauseClockCommand()) == CommandRejection.None;
            button.style.visibility = mayPause ? Visibility.Visible : Visibility.Hidden;
            return button;
        }

        private static VisualElement NewBrand(ShellContext context)
        {
            VisualElement mark = Box("banner__mark");
            mark.Add(KitElements.Icon(KitIconId.Alert));

            VisualElement names = Box("banner__names");
            names.Add(Text(context.Texts.Get(ShellTextKeys.Company), "banner__company", null));
            names.Add(Text(context.Texts.Get(ShellTextKeys.PriceCaption), "banner__caption", null));
            return Group(mark, names);
        }

        private static VisualElement Box(string className)
        {
            var box = new VisualElement();
            box.AddToClassList(className);
            return box;
        }

        private static VisualElement Group(params VisualElement[] children)
        {
            VisualElement group = Box("banner__group");
            foreach (VisualElement child in children)
            {
                group.Add(child);
            }

            return group;
        }

        private static Label Text(string text, string className, string name)
        {
            var label = new Label(text) { name = name };
            label.AddToClassList(className);
            return label;
        }
    }
}
