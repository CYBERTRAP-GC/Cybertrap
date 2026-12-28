using Cybertrap.App.Placeholders;
using Cybertrap.App.Screens;
using Cybertrap.App.Session;
using Cybertrap.Content.Balance;
using Cybertrap.Content.Screens;
using Cybertrap.Content.Text;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Screens;
using Cybertrap.Core.Text;
using Cybertrap.Screens.Soc.View;
using Cybertrap.Session;
using Cybertrap.UI.Shell;
using Cybertrap.UI.Theme;
using UnityEngine;

namespace Cybertrap.App
{
    /// <summary>
    /// The boot scene: it stays loaded for the whole game, runs the clock, draws the shared interface
    /// and loads the screens on top of itself (decision D6). The game itself is in its session.
    /// </summary>
    public sealed class ShellBoot : MonoBehaviour
    {
        // Nothing draws a random number yet. The new-game screen will choose it.
        private const ulong Seed = 1;

        // The solo player, until the lobby gives names and roles (T118).
        private const string PlayerId = "solo";

        [SerializeField] private TextAsset _textFile;
        [SerializeField] private TextAsset _clockFile;
        [SerializeField] private TextAsset _propagationFile;
        [SerializeField] private TextAsset _screenFile;
        [SerializeField] private TextAsset _itModelFile;
        [SerializeField] private TextAsset _alertFile;
        [SerializeField] private TextAsset _alertScriptFile;
        [SerializeField] private UITheme _theme;
        [SerializeField] private ShellView _shell;

        [Tooltip("Clears the window behind the screens that do not draw on all of it.")]
        [SerializeField] private Camera _backgroundCamera;

        [Header("Until the lobby chooses them")]
        [Tooltip("Team mode: a player keeps to the screen of their role and cannot pause (ADR 0003).")]
        [SerializeField] private bool _teamMode;
        [SerializeField] private ActorRole _playerRole = ActorRole.CrisisLead;

        [Tooltip("Paint the interface with the crisis palette instead of the day palette.")]
        [SerializeField] private bool _crisisPalette;

        private GameSession _session;
        private QuickSave _quickSave;
        private TextTable _texts;
        private ScreenDirector _screens;

        private void Start()
        {
            TextTableLoadResult texts = TextTableCsvReader.Read(_textFile.text, TextFileConstants.DefaultLanguage);
            var clock = ClockBalanceLoader.Load(new BalanceSource(_clockFile.name, _clockFile.text));
            var propagation = PropagationBalanceLoader.Load(
                new BalanceSource(_propagationFile.name, _propagationFile.text));
            ScreenTableLoadResult screens = ScreenTableLoader.Load(_screenFile.text);
            AlertData alerts = AlertData.Load(_itModelFile, _alertFile, _alertScriptFile, this);
            if (LoadErrors.Check(_textFile, texts.Errors, this) & LoadErrors.Check(_clockFile, clock.Errors, this)
                & LoadErrors.Check(_propagationFile, propagation.Errors, this)
                & LoadErrors.Check(_screenFile, screens.Errors, this) & alerts != null)
            {
                SessionSetup setup = alerts.NewSetup(clock.Settings, propagation.Settings, Seed, _teamMode);
                Open(texts.Table, setup, screens.Table, alerts);
            }
        }

        private void Update()
        {
            if (_session == null)
            {
                return;
            }

            string notice = _quickSave.Tick();
            if (notice != null)
            {
                _shell.ShowNotice(_texts.Get(notice));
            }

            _session.RunFrame(Time.unscaledDeltaTime);
            _screens?.Tick();
        }

        private void OnDestroy()
        {
            _session?.Dispose();
        }

        private void Open(TextTable texts, SessionSetup setup, ScreenTable screenTable, AlertData data)
        {
            _texts = texts;
            _session = new GameSession(setup);
            _quickSave = new QuickSave(_session, !_teamMode || _playerRole == ActorRole.Trainer);

            var acts = new OpeningAct();
            var context = new ShellContext
            {
                Texts = texts,
                Clock = _session.Clock,
                Stock = new UnlistedStock(),
                Acts = acts,
                Screens = new ScreenNavigator(screenTable, acts, _playerRole, _teamMode),
                NoticeSeconds = _theme.Shell.NoticeSeconds,
                Commands = _session.Commands,
                Actor = new Actor(_playerRole, PlayerId),
            };
            ShowInterface(context, data);
        }

        private void ShowInterface(ShellContext context, AlertData data)
        {
            PaletteSet palette = _crisisPalette ? _theme.Crisis : _theme.Day;
            _backgroundCamera.backgroundColor = palette.Night;
            _shell.Show(context, palette);

            SocContext soc = SocContexts.Of(_session, context.Texts, context.Actor);
            var feeder = new ScreenFeeder(data.Model, context.Texts, _theme, palette, soc);
            _screens = new ScreenDirector(context.Screens, new ScreenStage(feeder.Feed), _shell, context.Texts);
        }
    }
}
