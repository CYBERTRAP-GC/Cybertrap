using System.Collections.Generic;
using System.Linq;
using Cybertrap.Content.Schema;
using Cybertrap.Core.Events;
using Cybertrap.Core.Loop;
using Cybertrap.Core.Model;
using Cybertrap.Core.Propagation;
using Cybertrap.Core.Randomness;
using Cybertrap.Simulation.Hosts;
using Cybertrap.Simulation.Propagation;

namespace Cybertrap.Tests.EditMode.Propagation
{
    /// <summary>
    /// The small two-site model of the version 2 tests, with the two systems of the spread on it, at one
    /// step per game second. Paris: user, server and IT VLANs. London: a user VLAN behind a VPN.
    /// </summary>
    internal sealed class SpreadWorld
    {
        public const ulong Seed = 20270111;

        /// <summary>A rate at which a few ticks are enough to reach every host that can be reached.</summary>
        public const double Certain = 100;

        /// <summary>Far beyond what a test runs.</summary>
        public const int NeverSeconds = PropagationLimits.MaxDelayGameSeconds;

        private const string ModelPath = "_Project/Tests/EditMode/Model/TestData/it-model.v2.test-data.json";

        private readonly SimRandom _random;
        private readonly SpreadSystem _spread;
        private long _step;

        public SpreadWorld(PropagationSettings settings, ulong seed = Seed, string modelJson = null)
        {
            Model = ItModelLoader.Load(modelJson ?? ModelJson()).Model;
            Hosts = new HostTable(Model.Hosts.Count);
            Events = new EventBus();
            Automaton = new HostAutomaton(Hosts, Events);
            Links = new LinkStates(Model.Network.Links.Count);
            Compromise = new CompromiseSystem(Model, settings, 1, Hosts, Automaton);
            _spread = new SpreadSystem(Model, settings, 1, Hosts, Automaton, Links, Compromise);
            _random = new SimRandom(seed);
        }

        public ItModel Model { get; }

        public HostTable Hosts { get; }

        public EventBus Events { get; }

        public HostAutomaton Automaton { get; }

        public LinkStates Links { get; }

        public CompromiseSystem Compromise { get; }

        public static string ModelJson()
        {
            return DataFiles.Read(ModelPath);
        }

        /// <summary>Settings where nothing happens except what a test asks for.</summary>
        public static PropagationSettings Settings(
            double sameVlan = 0, double allowedFlow = 0, double interSite = 0, double deployment = 0,
            int deploymentDelay = 0, double edrFactor = 1, int encryptAfter = NeverSeconds,
            int alertChance = 0, int alertDelay = 0)
        {
            return new PropagationSettings(
                10, new SpreadRates(sameVlan, allowedFlow, interSite, deployment), deploymentDelay, edrFactor,
                new DelayRange(encryptAfter, encryptAfter), alertChance, new DelayRange(alertDelay, alertDelay), 1);
        }

        public int Index(string hostId)
        {
            return Model.Hosts.Single(host => host.Id == hostId).Index;
        }

        public HostState State(string hostId)
        {
            return Hosts.StateOf(Index(hostId));
        }

        public void Apply(string hostId, HostTrigger trigger)
        {
            Automaton.TryApply(Index(hostId), trigger);
        }

        public void Run(int steps)
        {
            for (int i = 0; i < steps; i++)
            {
                var context = new StepContext(++_step, _random, Events, null);
                Compromise.Step(context);
                _spread.Step(context);
                Events.Flush(_step);
            }
        }

        /// <summary>The hosts the attacker holds, by name.</summary>
        public IEnumerable<string> Held()
        {
            return Model.Hosts
                .Where(host => Hosts.StateOf(host.Index) == HostState.Infected
                               || Hosts.StateOf(host.Index) == HostState.Encrypted)
                .Select(host => host.Id);
        }
    }
}
