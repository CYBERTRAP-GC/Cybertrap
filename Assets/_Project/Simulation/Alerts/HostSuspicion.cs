using System;
using System.Collections.Generic;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Events;
using Cybertrap.Core.Model;
using Cybertrap.Simulation.Hosts;

namespace Cybertrap.Simulation.Alerts
{
    /// <summary>
    /// What the verdicts do to the hosts: a host is suspect while one of its alerts is held true.
    /// It only takes back a suspicion it raised itself, and it never heals: the automaton refuses
    /// to clear an infected or encrypted host.
    /// </summary>
    public sealed class HostSuspicion : IDisposable
    {
        // Lookup only, never enumerated.
        private readonly HashSet<int> _flagged = new HashSet<int>();
        private readonly IAlertFeed _feed;
        private readonly HostAutomaton _automaton;
        private readonly IHostStates _hosts;
        private readonly IDisposable _subscription;

        public HostSuspicion(IAlertFeed feed, IEventStream events, HostAutomaton automaton, IHostStates hosts)
        {
            _feed = feed ?? throw new ArgumentNullException(nameof(feed));
            _automaton = automaton ?? throw new ArgumentNullException(nameof(automaton));
            _hosts = hosts ?? throw new ArgumentNullException(nameof(hosts));
            _subscription = (events ?? throw new ArgumentNullException(nameof(events)))
                .Subscribe<HostStateChanged>(OnHostStateChanged);
        }

        /// <param name="hostIndex">The host to bring in line with its verdicts; no host does nothing.</param>
        public void Review(int hostIndex)
        {
            if (hostIndex == AlertRaised.NoHost)
            {
                return;
            }

            if (HasTrueAlert(hostIndex))
            {
                if (_automaton.TryApply(hostIndex, HostTrigger.Flag))
                {
                    _flagged.Add(hostIndex);
                }
            }
            else if (_flagged.Contains(hostIndex) && _automaton.TryApply(hostIndex, HostTrigger.Clear))
            {
                _flagged.Remove(hostIndex);
            }
        }

        public HostSuspicionState Capture()
        {
            var flagged = new List<int>(_flagged);
            flagged.Sort();
            return new HostSuspicionState { Flagged = flagged };
        }

        public void Restore(HostSuspicionState state)
        {
            if (state?.Flagged == null)
            {
                throw new ArgumentException("no list of flagged hosts", nameof(state));
            }

            _flagged.Clear();
            _flagged.UnionWith(state.Flagged);
        }

        public void Dispose()
        {
            _subscription.Dispose();
        }

        // Reads the state as it is now: events arrive at the end of a step, after several changes maybe.
        private void OnHostStateChanged(HostStateChanged change)
        {
            HostState state = _hosts.StateOf(change.HostIndex);
            if (state != HostState.Suspect && state != HostState.Isolated)
            {
                _flagged.Remove(change.HostIndex);
            }

            // A verdict given while the host was cut off could not apply then.
            if (change.Previous == HostState.Isolated)
            {
                Review(change.HostIndex);
            }
        }

        private bool HasTrueAlert(int hostIndex)
        {
            for (int i = 0; i < _feed.Count; i++)
            {
                AlertEntry entry = _feed.At(i);
                if (entry.HostIndex == hostIndex && _feed.VerdictOf(entry.Number) == AlertVerdict.TruePositive)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
