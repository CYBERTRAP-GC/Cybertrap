using System.Collections.Generic;
using Cybertrap.App.Placeholders;
using Cybertrap.Content.Balance;
using Cybertrap.Content.Text;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Events;
using Cybertrap.Core.Loop;
using Cybertrap.Core.Randomness;
using Cybertrap.Core.Text;
using Cybertrap.UI.Shell;
using Cybertrap.UI.Theme;
using UnityEngine;

namespace Cybertrap.App
{
    /// <summary>
    /// The boot scene: it stays loaded for the whole game, runs the clock and draws the shared
    /// interface (decision D6). Its session is the smallest that makes the clock turn; the game
    /// session replaces it.
    /// </summary>
    public sealed class ShellBoot : MonoBehaviour
    {
        // Nothing draws a random number yet, the loop still wants a generator.
        private const ulong Seed = 1;

        // The solo player, until the lobby gives names and roles (T118).
        private const string PlayerId = "solo";

        [SerializeField] private TextAsset _textFile;
        [SerializeField] private TextAsset _clockFile;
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

        private void Start()
        {
            TextTableLoadResult texts = TextTableCsvReader.Read(_textFile.text, TextFileConstants.DefaultLanguage);
            var clock = ClockBalanceLoader.Load(new BalanceSource(_clockFile.name, _clockFile.text));
            if (Check(_textFile, texts.Errors) & Check(_clockFile, clock.Errors))
            {
                Open(texts.Table, clock.Settings);
            }
        }

        private void Update()
        {
            _loop?.RunFrame(Time.unscaledDeltaTime);
        }

        private void Open(TextTable texts, ClockSettings settings)
        {
            var clock = new GameClock(settings);
            var commands = new CommandBus(() => clock.StepCount);
            ClockCommands.Register(commands, clock, _teamMode);
            _loop = new SimulationLoop(clock, commands, new EventBus(), new SimRandom(Seed));

            var context = new ShellContext
            {
                Texts = texts,
                Clock = clock,
                Stock = new UnlistedStock(),
                Acts = new OpeningAct(),
                Commands = commands,
                Actor = new Actor(_playerRole, PlayerId),
            };
            PaletteSet palette = _crisisPalette ? _theme.Crisis : _theme.Day;
            _backgroundCamera.backgroundColor = palette.Night;
            _shell.Show(context, palette);
        }

        private bool Check(TextAsset file, IReadOnlyList<string> errors)
        {
            if (errors.Count == 0)
            {
                return true;
            }

            Debug.LogError($"{file.name} could not be loaded:\n" + string.Join("\n", errors), this);
            return false;
        }
    }
}
