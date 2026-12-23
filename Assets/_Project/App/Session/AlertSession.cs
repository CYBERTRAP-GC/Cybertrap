using System;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Events;
using Cybertrap.Core.Loop;
using Cybertrap.Core.Text;
using Cybertrap.Screens.Soc.View;
using Cybertrap.Simulation.Alerts;
using Cybertrap.Simulation.Hosts;

namespace Cybertrap.App.Session
{
    /// <summary>
    /// The part of the simulation that raises and qualifies alerts, played from the alert script on the
    /// loop it is given. The game session replaces it.
    /// </summary>
    internal sealed class AlertSession : IDisposable
    {
        private readonly AlertData _data;
        private readonly EventBus _events;
        private readonly CommandBus _commands;
        private readonly int _stepsPerGameSecond;
        private readonly HostTable _hosts;
        private readonly AlertDesk _desk;
        private readonly HostSuspicion _suspicion;
        private readonly HostStateAlerts _hostStateAlerts;

        public AlertSession(
            AlertData data, SimulationLoop loop, EventBus events, CommandBus commands, int stepsPerGameSecond)
        {
            _data = data;
            _events = events;
            _commands = commands;
            _stepsPerGameSecond = stepsPerGameSecond;
            _hosts = new HostTable(data.Model.Hosts.Count);
            _desk = new AlertDesk(data.Catalog, data.Model.Hosts.Count, events);
            var automaton = new HostAutomaton(_hosts, events);
            _suspicion = new HostSuspicion(_desk, events, automaton, _hosts);
            AlertCommands.Register(commands, _desk, _suspicion);
            _hostStateAlerts = new HostStateAlerts(events, data.Script.AlertByHostState, _desk);
            loop.AddSystem(
                SimulationPhase.ScenarioTriggers,
                new ScriptedScenarioSystem(data.Script, stepsPerGameSecond, _desk, automaton));
        }

        /// <summary>What the SOC screen reads of this session.</summary>
        public SocContext NewSocContext(TextTable texts, Actor actor)
        {
            return new SocContext
            {
                Alerts = _desk,
                Catalog = _data.Catalog,
                Model = _data.Model,
                Hosts = _hosts,
                Events = _events,
                Texts = texts,
                Commands = _commands,
                Actor = actor,
                StepsPerGameSecond = _stepsPerGameSecond,
            };
        }

        public void Dispose()
        {
            _hostStateAlerts.Dispose();
            _suspicion.Dispose();
        }
    }
}
