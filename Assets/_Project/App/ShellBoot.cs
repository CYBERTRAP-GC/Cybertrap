using System;
using Cybertrap.App.Placeholders;
using Cybertrap.App.Screens;
using Cybertrap.App.Session;
using Cybertrap.Content.Screens;
using Cybertrap.Content.Text;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Screens;
using Cybertrap.Core.Text;
using Cybertrap.Screens.Floors3D;
using Cybertrap.Screens.Soc.View;
using Cybertrap.Session;
using Cybertrap.Session.Network;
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
        [SerializeField] private TextAsset _economyFile;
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
        private TeamLink _link;
        private QuickSave _quickSave;
        private TextTable _texts;
        private ScreenDirector _screens;

        private void Start()
        {
            TextTableLoadResult texts = TextTableCsvReader.Read(_textFile.text, TextFileConstants.DefaultLanguage);
            BalanceData balance = BalanceData.Load(_clockFile, _propagationFile, _economyFile, this);
            ScreenTableLoadResult screens = ScreenTableLoader.Load(_screenFile.text);
            AlertData alerts = AlertData.Load(_itModelFile, _alertFile, _alertScriptFile, this);
            NetworkLaunchOptions network = ReadNetworkOptions();
            if (LoadErrors.Check(_textFile, texts.Errors, this) & LoadErrors.Check(_screenFile, screens.Errors, this)
                & balance != null & alerts != null)
            {
                Open(texts.Table, alerts.NewSetup(balance, Seed, _teamMode));
                _link = TeamLink.Open(_session, network);
                ShowInterface(NewContext(texts.Table, screens.Table), alerts);
            }
        }

        // A team game is asked for on the command line until the lobby exists (T118).
        private NetworkLaunchOptions ReadNetworkOptions()
        {
            NetworkLaunchOptions options = NetworkLaunchOptions.Parse(Environment.GetCommandLineArgs(), out string error);
            if (error != null)
            {
                Debug.LogError(error);
            }

            if (options.Mode != NetworkMode.Solo)
            {
                _teamMode = true;
                _playerRole = options.Role;
            }

            return options;
        }

        private void Update()
        {
            if (_session == null)
            {
                return;
            }

            Notify(_quickSave.Tick());
            if (_link.RunsTheGame)
            {
                _session.RunFrame(Time.unscaledDeltaTime);
            }

            Notify(_link.Tick(Time.unscaledDeltaTime));
            _screens?.Tick();
        }

        private void Notify(string textKey)
        {
            if (textKey != null)
            {
                _shell.ShowNotice(_texts.Get(textKey));
            }
        }

        private void OnDestroy()
        {
            _link?.Dispose();
            _session?.Dispose();
        }

        private void Open(TextTable texts, SessionSetup setup)
        {
            _texts = texts;
            _session = new GameSession(setup);
            _quickSave = new QuickSave(_session, !_teamMode || _playerRole == ActorRole.Trainer);
        }

        private ShellContext NewContext(TextTable texts, ScreenTable screenTable)
        {
            var acts = new OpeningAct();

            // The trainer has no screen of their own: they follow every one.
            bool keptToOneScreen = _teamMode && _playerRole != ActorRole.Trainer;
            return new ShellContext
            {
                Texts = texts,
                Clock = _session.Clock,
                Stock = _session.Stock,
                Acts = acts,
                Screens = new ScreenNavigator(screenTable, acts, _playerRole, keptToOneScreen),
                NoticeSeconds = _theme.Shell.NoticeSeconds,
                Commands = _link.Commands,
                Actor = new Actor(_playerRole, PlayerId),
            };
        }

        private void ShowInterface(ShellContext context, AlertData data)
        {
            PaletteSet palette = _crisisPalette ? _theme.Crisis : _theme.Day;
            _backgroundCamera.backgroundColor = palette.Night;
            _shell.Show(context, palette);

            SocContext soc = SocContexts.Of(_session, context.Texts, context.Actor);
            soc.Commands = _link.Commands;
            var floors = new FloorsContext { Model = data.Model, Texts = context.Texts, Hosts = _session.Hosts };
            var feeder = new ScreenFeeder(data.Model, context.Texts, _theme, palette, soc, floors);
            _screens = new ScreenDirector(context.Screens, new ScreenStage(feeder.Feed), _shell, context.Texts);
        }
    }
}
