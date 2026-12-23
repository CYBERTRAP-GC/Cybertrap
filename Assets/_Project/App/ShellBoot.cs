using Cybertrap.App.Placeholders;
using Cybertrap.App.Screens;
using Cybertrap.App.Session;
using Cybertrap.Content.Balance;
using Cybertrap.Content.Screens;
using Cybertrap.Content.Text;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Events;
using Cybertrap.Core.Loop;
using Cybertrap.Core.Randomness;
using Cybertrap.Core.Screens;
using Cybertrap.Core.Text;
using Cybertrap.Screens.Soc.View;
using Cybertrap.UI.Shell;
using Cybertrap.UI.Theme;
using UnityEngine;

namespace Cybertrap.App
{
    /// <summary>
    /// The boot scene: it stays loaded for the whole game, runs the clock, draws the shared interface
    /// and loads the screens on top of itself (decision D6). Its session holds the clock and the scripted
    /// alerts; the game session replaces it.
    /// </summary>
    public sealed class ShellBoot : MonoBehaviour
    {
        // Nothing draws a random number yet, the loop still wants a generator.
        private const ulong Seed = 1;

        // The solo player, until the lobby gives names and roles (T118).
        private const string PlayerId = "solo";

        [SerializeField] private TextAsset _textFile;
        [SerializeField] private TextAsset _clockFile;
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

        private SimulationLoop _loop;
        private AlertSession _alerts;
        private ScreenDirector _screens;

        private void Start()
        {
            TextTableLoadResult texts = TextTableCsvReader.Read(_textFile.text, TextFileConstants.DefaultLanguage);
            var clock = ClockBalanceLoader.Load(new BalanceSource(_clockFile.name, _clockFile.text));
            ScreenTableLoadResult screens = ScreenTableLoader.Load(_screenFile.text);
            AlertData alerts = AlertData.Load(_itModelFile, _alertFile, _alertScriptFile, this);
            if (LoadErrors.Check(_textFile, texts.Errors, this) & LoadErrors.Check(_clockFile, clock.Errors, this)
                & LoadErrors.Check(_screenFile, screens.Errors, this) & alerts != null)
            {
                Open(texts.Table, clock.Settings, screens.Table, alerts);
            }
        }

        private void Update()
        {
            _loop?.RunFrame(Time.unscaledDeltaTime);
            _screens?.Tick();
        }

        private void OnDestroy()
        {
            _alerts?.Dispose();
        }

        private void Open(TextTable texts, ClockSettings settings, ScreenTable screenTable, AlertData data)
        {
            var clock = new GameClock(settings);
            var events = new EventBus();
            var commands = new CommandBus(() => clock.StepCount);
            ClockCommands.Register(commands, clock, _teamMode);
            _loop = new SimulationLoop(clock, commands, events, new SimRandom(Seed));
            _alerts = new AlertSession(data, _loop, events, commands, settings.StepsPerGameSecond);

            var acts = new OpeningAct();
            var context = new ShellContext
            {
                Texts = texts,
                Clock = clock,
                Stock = new UnlistedStock(),
                Acts = acts,
                Screens = new ScreenNavigator(screenTable, acts, _playerRole, _teamMode),
                NoticeSeconds = _theme.Shell.NoticeSeconds,
                Commands = commands,
                Actor = new Actor(_playerRole, PlayerId),
            };
            ShowInterface(context, data);
        }

        private void ShowInterface(ShellContext context, AlertData data)
        {
            PaletteSet palette = _crisisPalette ? _theme.Crisis : _theme.Day;
            _backgroundCamera.backgroundColor = palette.Night;
            _shell.Show(context, palette);

            SocContext soc = _alerts.NewSocContext(context.Texts, context.Actor);
            var feeder = new ScreenFeeder(data.Model, context.Texts, _theme, palette, soc);
            _screens = new ScreenDirector(context.Screens, new ScreenStage(feeder.Feed), _shell, context.Texts);
        }
    }
}
