using System;
using System.Collections.Generic;
using Cybertrap.Core.Events;

namespace Cybertrap.DevTools
{
    /// <summary>Listens to the sample events and keeps the last lines, the way the recorder or the alert feed will.</summary>
    internal sealed class EventLog : IDisposable
    {
        private const int Capacity = 6;

        private readonly List<string> _lines = new List<string>();
        private readonly List<IDisposable> _subscriptions = new List<IDisposable>();

        public EventLog(IEventStream stream)
        {
            _subscriptions.Add(stream.Subscribe<HostStateChanged>(e =>
                Add(stream, $"HostStateChanged host {e.HostIndex}: {e.Previous} -> {e.Current}")));
            _subscriptions.Add(stream.Subscribe<AlertRaised>(e =>
                Add(stream, $"AlertRaised {e.AlertId} host {e.HostIndex}")));
            _subscriptions.Add(stream.Subscribe<DecisionTaken>(e =>
                Add(stream, $"DecisionTaken {e.DecisionId} by {e.ActorId}")));
        }

        public IReadOnlyList<string> Lines => _lines;

        public void Clear()
        {
            _lines.Clear();
        }

        public void Dispose()
        {
            foreach (IDisposable subscription in _subscriptions)
            {
                subscription.Dispose();
            }
        }

        private void Add(IEventStream stream, string text)
        {
            if (_lines.Count == Capacity)
            {
                _lines.RemoveAt(0);
            }

            _lines.Add($"step {stream.CurrentStep}  {text}");
        }
    }
}
