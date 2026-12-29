using System;
using System.Collections.Generic;
using Cybertrap.Core.Events;
using Cybertrap.Core.Model;

namespace Cybertrap.Simulation.Alerts
{
    /// <summary>
    /// The alerts the engine raises on its own (US25): when a host reaches a state the script names,
    /// the SOC is told. An infection is told when a tool detects it, the other states at once.
    /// Releasing a host from isolation says nothing new, so it raises nothing. One VLAN gets a limited
    /// number of alerts of one kind, so that a spreading attack does not drown the feed.
    /// </summary>
    public sealed class HostStateAlerts : IDisposable
    {
        private readonly IEventStream _events;
        private readonly IReadOnlyDictionary<HostState, string> _alertByState;
        private readonly AlertDesk _desk;
        private readonly IReadOnlyList<Host> _hosts;
        private readonly int _maxPerVlan;
        private readonly IDisposable _stateSubscription;
        private readonly IDisposable _detectionSubscription;

        public HostStateAlerts(
            IEventStream events, IReadOnlyDictionary<HostState, string> alertByState, AlertDesk desk,
            IReadOnlyList<Host> hosts, int maxPerVlan)
        {
            _events = events ?? throw new ArgumentNullException(nameof(events));
            _alertByState = alertByState ?? throw new ArgumentNullException(nameof(alertByState));
            _desk = desk ?? throw new ArgumentNullException(nameof(desk));
            _hosts = hosts ?? throw new ArgumentNullException(nameof(hosts));
            _maxPerVlan = maxPerVlan;
            _stateSubscription = events.Subscribe<HostStateChanged>(OnHostStateChanged);
            _detectionSubscription = events.Subscribe<InfectionDetected>(
                detection => Raise(HostState.Infected, detection.HostIndex));
        }

        public void Dispose()
        {
            _stateSubscription.Dispose();
            _detectionSubscription.Dispose();
        }

        private void OnHostStateChanged(HostStateChanged change)
        {
            if (change.Previous != HostState.Isolated && change.Current != HostState.Infected)
            {
                Raise(change.Current, change.HostIndex);
            }
        }

        private void Raise(HostState state, int hostIndex)
        {
            if (_alertByState.TryGetValue(state, out string alertId) && CountAround(alertId, hostIndex) < _maxPerVlan)
            {
                _desk.Raise(alertId, hostIndex, _events.CurrentStep);
            }
        }

        // Read from the feed itself, so there is nothing more to save.
        private int CountAround(string alertId, int hostIndex)
        {
            int vlan = _hosts[hostIndex].VlanIndex;
            int count = 0;
            for (int i = 0; i < _desk.Count; i++)
            {
                int other = _desk.At(i).HostIndex;
                if (other != AlertRaised.NoHost && _desk.At(i).AlertId == alertId && _hosts[other].VlanIndex == vlan)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
