using System;

namespace Cybertrap.Core.Events
{
    /// <summary>The read side of the bus, for screens and every other listener (what a session exposes).</summary>
    public interface IEventStream
    {
        /// <summary>
        /// The simulation step of the batch being delivered. Only meaningful inside a handler:
        /// it is how a listener learns when an event happened.
        /// </summary>
        long CurrentStep { get; }

        /// <summary>
        /// Calls <paramref name="handler"/> for every event of type T from the next batch on.
        /// Dispose the result to stop listening. Handlers of a type run in subscription order.
        /// </summary>
        IDisposable Subscribe<T>(Action<T> handler) where T : struct, IGameEvent;
    }
}
