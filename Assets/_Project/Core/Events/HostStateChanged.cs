using Cybertrap.Core.Model;

namespace Cybertrap.Core.Events
{
    /// <summary>A host went from one state to another. Floors 3D recolours it, the Network screen dims its links, the economy reacts.</summary>
    public readonly struct HostStateChanged : IGameEvent
    {
        public HostStateChanged(int hostIndex, HostState previous, HostState current)
        {
            HostIndex = hostIndex;
            Previous = previous;
            Current = current;
        }

        /// <summary>Index of the host in the IT model.</summary>
        public int HostIndex { get; }

        public HostState Previous { get; }

        public HostState Current { get; }
    }
}
