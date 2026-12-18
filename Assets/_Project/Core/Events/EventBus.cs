using System;
using System.Collections.Generic;

namespace Cybertrap.Core.Events
{
    /// <summary>
    /// Delivers game events in batches. The simulation publishes during a step; the step loop calls
    /// Flush once at the end, so a listener never sees a half-updated world, and an event published
    /// by a listener while it is handling one waits for the next batch. Delivery order is the order
    /// of publication, then the order of subscription: the same inputs always give the same calls
    /// (no threads, nothing that depends on dictionary order).
    /// </summary>
    public sealed class EventBus : IEventPublisher, IEventStream
    {
        // Lookup only: it is never enumerated, so its order cannot leak into delivery.
        private readonly Dictionary<Type, EventChannel> _channelsByType = new Dictionary<Type, EventChannel>();
        private readonly List<EventChannel> _channels = new List<EventChannel>();
        private readonly List<EventChannel> _publishOrder = new List<EventChannel>();
        private readonly List<Exception> _failures = new List<Exception>();
        private bool _isFlushing;

        public long CurrentStep { get; private set; }

        /// <summary>Events published and not yet delivered.</summary>
        public int PendingCount => _publishOrder.Count;

        public void Publish<T>(in T gameEvent) where T : struct, IGameEvent
        {
            EventChannel<T> channel = ChannelOf<T>();
            channel.Enqueue(gameEvent);
            _publishOrder.Add(channel);
        }

        public IDisposable Subscribe<T>(Action<T> handler) where T : struct, IGameEvent
        {
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            return ChannelOf<T>().Subscribe(handler);
        }

        /// <summary>
        /// Delivers every event published so far, then stops: events published by the handlers wait
        /// for the next call. Every handler runs even if another one fails; the failures are then
        /// thrown together, and the bus is left clean.
        /// </summary>
        /// <param name="step">The simulation step that ends, exposed as CurrentStep while delivering.</param>
        public void Flush(long step)
        {
            if (_isFlushing)
            {
                throw new InvalidOperationException("Flush was called while a Flush is delivering events.");
            }

            _isFlushing = true;
            CurrentStep = step;
            int batchSize = _publishOrder.Count;
            _failures.Clear();
            try
            {
                BeginChannels();
                Deliver(batchSize);
            }
            finally
            {
                _publishOrder.RemoveRange(0, batchSize);
                EndChannels();
                _isFlushing = false;
            }

            if (_failures.Count > 0)
            {
                throw new AggregateException("Event handlers failed.", _failures.ToArray());
            }
        }

        private void Deliver(int batchSize)
        {
            for (int i = 0; i < batchSize; i++)
            {
                _publishOrder[i].DispatchNext(_failures);
            }
        }

        private void BeginChannels()
        {
            for (int i = 0; i < _channels.Count; i++)
            {
                _channels[i].BeginFlush();
            }
        }

        private void EndChannels()
        {
            for (int i = 0; i < _channels.Count; i++)
            {
                _channels[i].EndFlush();
            }
        }

        private EventChannel<T> ChannelOf<T>() where T : struct, IGameEvent
        {
            if (_channelsByType.TryGetValue(typeof(T), out EventChannel existing))
            {
                return (EventChannel<T>)existing;
            }

            var created = new EventChannel<T>();
            _channelsByType.Add(typeof(T), created);
            _channels.Add(created);
            return created;
        }
    }
}
