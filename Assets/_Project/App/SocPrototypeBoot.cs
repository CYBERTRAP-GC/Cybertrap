using System.Collections.Generic;
using Cybertrap.Content.Alerts;
using Cybertrap.Content.Balance;
using Cybertrap.Content.Schema;
using Cybertrap.Content.Text;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Events;
using Cybertrap.Core.Loop;
using Cybertrap.Core.Model;
using Cybertrap.Core.Randomness;
using Cybertrap.Core.Text;
using Cybertrap.Screens.Soc.View;
using Cybertrap.Simulation.Alerts;
using Cybertrap.Simulation.Hosts;
using Cybertrap.UI.Theme;
using UnityEngine;

namespace Cybertrap.App
{
    /// <summary>
    /// Opens the SOC screen prototype (T023) on its own: loads the data files, builds the part of the
    /// simulation that raises alerts, and runs it on the real clock and event bus. The real boot scene
    /// and the game session replace this.
    /// </summary>
    public sealed class SocPrototypeBoot : MonoBehaviour
    {
        // The prototype draws no random number yet, the loop still wants a generator.
        private const ulong Seed = 1;

        // The solo player, until the lobby gives names and roles (T118).
        private const string PlayerId = "solo";

        [SerializeField] private TextAsset _itModelFile;
        [SerializeField] private TextAsset _textFile;
        [SerializeField] private TextAsset _clockFile;
        [SerializeField] private TextAsset _alertFile;
        [SerializeField] private TextAsset _alertScriptFile;
        [SerializeField] private UITheme _theme;
        [SerializeField] private SocScreen _screen;

        [Tooltip("Paint the screen with the crisis palette instead of the day palette.")]
        [SerializeField] private bool _crisisPalette = true;

        private SimulationLoop _loop;
        private HostStateAlerts _hostStateAlerts;
        private HostSuspicion _suspicion;

        private void Start()
        {
            ItModelLoadResult model = ItModelLoader.Load(_itModelFile.text);
            TextTableLoadResult texts = TextTableCsvReader.Read(_textFile.text, TextFileConstants.DefaultLanguage);
            var clock = ClockBalanceLoader.Load(new BalanceSource(_clockFile.name, _clockFile.text));
            AlertLoadResult<AlertCatalog> catalog = AlertCatalogCsvReader.Read(_alertFile.text);
            if (!Check(_itModelFile, model.Errors) | !Check(_textFile, texts.Errors) | !Check(_clockFile, clock.Errors)
                | !Check(_alertFile, catalog.Errors))
            {
                return;
            }

            AlertLoadResult<AlertScript> script =
                AlertScriptLoader.Load(_alertScriptFile.text, catalog.Value, model.Model);
            if (Check(_alertScriptFile, script.Errors))
            {
                Open(model.Model, texts.Table, clock.Settings, catalog.Value, script.Value);
            }
        }

        private void Update()
        {
            _loop?.RunFrame(Time.unscaledDeltaTime);
        }

        private void OnDestroy()
        {
            _hostStateAlerts?.Dispose();
            _suspicion?.Dispose();
        }

        private void Open(
            ItModel model, TextTable texts, ClockSettings settings, AlertCatalog catalog, AlertScript script)
        {
            var clock = new GameClock(settings);
            var events = new EventBus();
            var commands = new CommandBus(() => clock.StepCount);
            var hosts = new HostTable(model.Hosts.Count);
            var desk = new AlertDesk(catalog, model.Hosts.Count, events);
            var automaton = new HostAutomaton(hosts, events);
            var scenario = new ScriptedScenarioSystem(script, settings.StepsPerGameSecond, desk, automaton);
            _suspicion = new HostSuspicion(desk, events, automaton, hosts);
            AlertCommands.Register(commands, desk, _suspicion);
            _hostStateAlerts = new HostStateAlerts(events, script.AlertByHostState, desk);
            _loop = new SimulationLoop(clock, commands, events, new SimRandom(Seed));
            _loop.AddSystem(SimulationPhase.ScenarioTriggers, scenario);

            var context = new SocContext
            {
                Alerts = desk,
                Catalog = catalog,
                Model = model,
                Hosts = hosts,
                Events = events,
                Texts = texts,
                Commands = commands,
                Actor = new Actor(ActorRole.SocAnalyst, PlayerId),
                StepsPerGameSecond = settings.StepsPerGameSecond,
            };
            _screen.Show(context, _crisisPalette ? _theme.Crisis : _theme.Day);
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
