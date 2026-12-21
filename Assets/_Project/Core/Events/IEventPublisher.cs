namespace Cybertrap.Core.Events
{
    /// <summary>The write side of the bus, for the simulation.</summary>
    public interface IEventPublisher
    {
        /// <summary>Queues an event. It reaches listeners at the next Flush, not now.</summary>
        void Publish<T>(in T gameEvent) where T : struct, IGameEvent;
    }
}
