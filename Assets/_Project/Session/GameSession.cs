using System;
using Cybertrap.Content.Saves;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Events;
using Cybertrap.Core.Loop;
using Cybertrap.Core.Market;
using Cybertrap.Core.Model;
using Cybertrap.Core.Randomness;
using Cybertrap.Core.State;
using Cybertrap.Economy;
using Cybertrap.Simulation.Alerts;
using Cybertrap.Simulation.Hosts;
using Cybertrap.Simulation.Propagation;

namespace Cybertrap.Session
{
    /// <summary>
    /// A game running on this machine: the parts of the simulation wired on one clock and one seed,
    /// driven by frames, saved and loaded as a whole. Screens read it and send it commands.
    /// </summary>
    public sealed class GameSession : IDisposable
    {
        private readonly EventBus _events = new EventBus();
        private readonly SimulationLoop _loop;
        private readonly GameState _state;
        private readonly HostTable _hosts;
        private readonly AlertDesk _desk;
        private readonly HostSuspicion _suspicion;
        private readonly HostStateAlerts _hostStateAlerts;
        private readonly StockModel _stock;

        public GameSession(SessionSetup setup)
        {
            if (setup == null)
            {
                throw new ArgumentNullException(nameof(setup));
            }

            Model = setup.Model;
            Catalog = setup.Catalog;
            Clock = new GameClock(setup.Clock);
            Commands = new CommandBus(() => Clock.StepCount);
            var random = new SimRandom(setup.Seed);
            _loop = new SimulationLoop(Clock, Commands, _events, random);
            _hosts = new HostTable(setup.Model.Hosts.Count);
            _desk = new AlertDesk(setup.Catalog, setup.Model.Hosts.Count, _events);
            var automaton = new HostAutomaton(_hosts, _events);
            _suspicion = new HostSuspicion(_desk, _events, automaton, _hosts);
            _hostStateAlerts = new HostStateAlerts(
                _events, setup.Script.AlertByHostState, _desk, setup.Model.Hosts,
                setup.Propagation.DetectionAlertsPerVlan);
            var scenario = new ScriptedScenarioSystem(setup.Script, setup.Clock.StepsPerGameSecond, _desk, automaton);
            ClockCommands.Register(Commands, Clock, setup.TeamMode);
            AlertCommands.Register(Commands, _desk, _suspicion);
            _loop.AddSystem(SimulationPhase.ScenarioTriggers, scenario);
            _state = new GameState(Clock, random, Commands, _events);
            AddStateParts(scenario);
            AddPropagation(setup, automaton);
            _stock = new StockModel(
                setup.Model, setup.Economy.Stock, setup.Clock.StepsPerGameSecond, _hosts, _events);
            _loop.AddSystem(SimulationPhase.Economy, _stock);
            _state.Add(StatePart.Of<StockState>(SessionStateKeys.Stock, _stock.Capture, _stock.Restore));
        }

        public ItModel Model { get; }

        public AlertCatalog Catalog { get; }

        public GameClock Clock { get; }

        /// <summary>The only way to change the game.</summary>
        public CommandBus Commands { get; }

        public IEventStream Events => _events;

        public IHostStates Hosts => _hosts;

        public IAlertFeed Alerts => _desk;

        public IStockTicker Stock => _stock;

        /// <summary>One frame: the waiting commands, then the steps that are due. Returns how many ran.</summary>
        public int RunFrame(double realSeconds)
        {
            return _loop.RunFrame(realSeconds);
        }

        /// <summary>The whole game as text. The commands still waiting are run first, so none is lost.</summary>
        public string Save()
        {
            _loop.RunFrame(0);
            return GameSnapshotJson.Write(_state.Capture());
        }

        /// <summary>Puts a saved game in place of this one. A text that does not fit changes nothing.</summary>
        public bool TryLoad(string save, out string error)
        {
            if (!GameSnapshotJson.TryRead(save, _state.Parts, out GameSnapshot snapshot, out error))
            {
                return false;
            }

            _loop.RunFrame(0);
            GameSnapshot before = _state.Capture();
            try
            {
                _state.Restore(snapshot);
                return true;
            }
            catch (ArgumentException exception)
            {
                _state.Restore(before);
                error = exception.Message;
                return false;
            }
        }

        public void Dispose()
        {
            _hostStateAlerts.Dispose();
            _suspicion.Dispose();
            _stock.Dispose();
        }

        // The compromised hosts are followed first, so the spread sees what has just been infected.
        private void AddPropagation(SessionSetup setup, HostAutomaton automaton)
        {
            int stepsPerGameSecond = setup.Clock.StepsPerGameSecond;
            var links = new LinkStates(setup.Model.Network.Links.Count);
            var compromise = new CompromiseSystem(
                setup.Model, setup.Propagation, stepsPerGameSecond, _hosts, automaton);
            var spread = new SpreadSystem(
                setup.Model, setup.Propagation, stepsPerGameSecond, _hosts, automaton, links, compromise);
            _loop.AddSystem(SimulationPhase.Propagation, compromise);
            _loop.AddSystem(SimulationPhase.Propagation, spread);
            _state.Add(StatePart.Of<CompromiseState>(
                SessionStateKeys.Compromise, compromise.Capture, compromise.Restore));
            _state.Add(StatePart.Of<LinkStatesState>(SessionStateKeys.Links, links.Capture, links.Restore));
        }

        private void AddStateParts(ScriptedScenarioSystem scenario)
        {
            _state.Add(StatePart.Of<HostTableState>(SessionStateKeys.Hosts, _hosts.Capture, _hosts.Restore));
            _state.Add(StatePart.Of<AlertDeskState>(SessionStateKeys.Alerts, _desk.Capture, _desk.Restore));
            _state.Add(StatePart.Of<HostSuspicionState>(
                SessionStateKeys.Suspicion, _suspicion.Capture, _suspicion.Restore));
            _state.Add(StatePart.Of<ScriptedScenarioState>(
                SessionStateKeys.Scenario, scenario.Capture, scenario.Restore));
        }
    }
}
