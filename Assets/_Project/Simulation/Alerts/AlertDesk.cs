using System;
using System.Collections.Generic;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Events;

namespace Cybertrap.Simulation.Alerts
{
    /// <summary>
    /// The only writer of the alert feed. Every source (scenario, engine, later the attacker) raises an
    /// alert here: it is recorded with its number and step, and <see cref="AlertRaised"/> is queued.
    /// </summary>
    public sealed class AlertDesk : IAlertFeed
    {
        private readonly List<AlertEntry> _entries = new List<AlertEntry>();
        private readonly List<AlertVerdict> _verdicts = new List<AlertVerdict>();
        private readonly AlertCatalog _catalog;
        private readonly int _hostCount;
        private readonly IEventPublisher _events;

        public AlertDesk(AlertCatalog catalog, int hostCount, IEventPublisher events)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _events = events ?? throw new ArgumentNullException(nameof(events));
            if (hostCount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(hostCount), hostCount, "cannot be negative");
            }

            _hostCount = hostCount;
        }

        public int Count => _entries.Count;

        public int Revision { get; private set; }

        public AlertDeskState Capture()
        {
            var state = new AlertDeskState { Alerts = new List<SavedAlert>(_entries.Count) };
            for (int i = 0; i < _entries.Count; i++)
            {
                AlertEntry entry = _entries[i];
                state.Alerts.Add(new SavedAlert
                {
                    Alert = entry.AlertId,
                    Host = entry.HostIndex,
                    Step = entry.Step,
                    Verdict = _verdicts[i],
                });
            }

            return state;
        }

        /// <summary>Takes a captured feed back. It publishes nothing; <see cref="Revision"/> moves so screens redraw.</summary>
        public void Restore(AlertDeskState state)
        {
            if (state?.Alerts == null)
            {
                throw new ArgumentException("no alert list", nameof(state));
            }

            foreach (SavedAlert saved in state.Alerts)
            {
                if (saved == null || !_catalog.Contains(saved.Alert) || !IsHost(saved.Host)
                    || !Enum.IsDefined(typeof(AlertVerdict), saved.Verdict))
                {
                    throw new ArgumentException("a saved alert does not fit this game", nameof(state));
                }
            }

            _entries.Clear();
            _verdicts.Clear();
            foreach (SavedAlert saved in state.Alerts)
            {
                _entries.Add(new AlertEntry(_entries.Count + 1, saved.Alert, saved.Host, saved.Step));
                _verdicts.Add(saved.Verdict);
            }

            Revision++;
        }

        public AlertEntry At(int index)
        {
            return _entries[index];
        }

        public AlertVerdict VerdictOf(int number)
        {
            return _verdicts[number - 1];
        }

        /// <summary>Records a verdict and queues <see cref="AlertQualified"/>.</summary>
        /// <returns>False when the alert already had this verdict.</returns>
        public bool Qualify(int number, AlertVerdict verdict)
        {
            if (number < 1 || number > _entries.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(number), number, "no alert has this number");
            }

            if (_verdicts[number - 1] == verdict)
            {
                return false;
            }

            _verdicts[number - 1] = verdict;
            Revision++;
            AlertEntry entry = _entries[number - 1];
            _events.Publish(new AlertQualified(number, entry.AlertId, entry.HostIndex, verdict));
            return true;
        }

        /// <param name="alertId">Id in the catalog.</param>
        /// <param name="hostIndex">The host it is about, or <see cref="AlertRaised.NoHost"/>.</param>
        /// <param name="step">The simulation step it is raised at.</param>
        /// <returns>The number of the new entry.</returns>
        public int Raise(string alertId, int hostIndex, long step)
        {
            if (!_catalog.Contains(alertId))
            {
                throw new ArgumentException($"Unknown alert id '{alertId}'.", nameof(alertId));
            }

            if (!IsHost(hostIndex))
            {
                throw new ArgumentOutOfRangeException(nameof(hostIndex), hostIndex, "unknown host");
            }

            var entry = new AlertEntry(_entries.Count + 1, alertId, hostIndex, step);
            _entries.Add(entry);
            _verdicts.Add(AlertVerdict.Unqualified);
            Revision++;
            _events.Publish(new AlertRaised(entry.Number, alertId, hostIndex));
            return entry.Number;
        }

        private bool IsHost(int hostIndex)
        {
            return hostIndex == AlertRaised.NoHost || (hostIndex >= 0 && hostIndex < _hostCount);
        }
    }
}
