using System;

namespace Cybertrap.Session.Network
{
    /// <summary>
    /// A pipe between machines (ADR 0008): whole messages, in order, none lost. It knows nothing of the
    /// game, so the library behind it can change. On a player's machine the only peer is the host.
    /// </summary>
    public interface ITransport : IDisposable
    {
        event Action<ulong> PeerConnected;

        event Action<ulong> PeerDisconnected;

        event Action<ulong, byte[]> Received;

        /// <summary>Does nothing when there is no connection to that peer.</summary>
        void Send(ulong peer, byte[] message);

        /// <summary>Lets the pipe do its own work, such as connecting again after a loss.</summary>
        void Tick(double realSeconds);
    }
}
