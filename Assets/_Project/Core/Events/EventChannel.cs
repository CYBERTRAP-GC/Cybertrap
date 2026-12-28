using System;
using System.Collections.Generic;

namespace Cybertrap.Core.Events
{
    /// <summary>What the bus needs from the queue of one event type, without knowing the type.</summary>
    internal abstract class EventChannel
    {
        /// <summary>Freezes the listeners of this batch: one that subscribes later waits for the next batch.</summary>
        public abstract void BeginFlush();

        /// <summary>Delivers the oldest undelivered event of this type. A failing handler is recorded, not thrown.</summary>
        public abstract void DispatchNext(List<Exception> failures);

        /// <summary>Forgets what was delivered and drops listeners that unsubscribed during the flush.</summary>
        public abstract void EndFlush();

        /// <summary>Drops the events not delivered. Not during a flush.</summary>
        public abstract void Clear();
    }

    /// <summary>The queue and the listeners of one event type. Arrays and index loops only, so delivery allocates nothing.</summary>
    internal sealed class EventChannel<T> : EventChannel where T : struct, IGameEvent
    {
        private readonly List<T> _events = new List<T>();
        private readonly List<Subscription> _subscriptions = new List<Subscription>();
        private int _delivered;
        private int _listenersInBatch;
        private bool _isFlushing;

        public void Enqueue(in T gameEvent)
        {
            _events.Add(gameEvent);
        }

        public IDisposable Subscribe(Action<T> handler)
        {
            var subscription = new Subscription(this, handler);
            _subscriptions.Add(subscription);
            return subscription;
        }

        public override void BeginFlush()
        {
            _isFlushing = true;
            _listenersInBatch = _subscriptions.Count;
        }

        public override void DispatchNext(List<Exception> failures)
        {
            T gameEvent = _events[_delivered++];
            for (int i = 0; i < _listenersInBatch; i++)
            {
                Action<T> handler = _subscriptions[i].Handler;
                if (handler == null)
                {
                    continue;
                }

                try
                {
                    handler(gameEvent);
                }
                catch (Exception exception)
                {
                    failures.Add(exception);
                }
            }
        }

        public override void EndFlush()
        {
            _events.RemoveRange(0, _delivered);
            _delivered = 0;
            _isFlushing = false;
            RemoveCancelled();
        }

        public override void Clear()
        {
            _events.Clear();
        }

        private void Unsubscribe(Subscription subscription)
        {
            subscription.Handler = null;
            // Mid-flush the list is being walked by index: leave the slot, EndFlush cleans up.
            if (!_isFlushing)
            {
                RemoveCancelled();
            }
        }

        private void RemoveCancelled()
        {
            int kept = 0;
            for (int i = 0; i < _subscriptions.Count; i++)
            {
                if (_subscriptions[i].Handler != null)
                {
                    _subscriptions[kept++] = _subscriptions[i];
                }
            }

            _subscriptions.RemoveRange(kept, _subscriptions.Count - kept);
        }

        private sealed class Subscription : IDisposable
        {
            private readonly EventChannel<T> _owner;

            public Subscription(EventChannel<T> owner, Action<T> handler)
            {
                _owner = owner;
                Handler = handler;
            }

            /// <summary>Null once unsubscribed.</summary>
            public Action<T> Handler { get; set; }

            public void Dispose()
            {
                if (Handler != null)
                {
                    _owner.Unsubscribe(this);
                }
            }
        }
    }
}
