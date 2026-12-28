using System;
using System.Collections.Generic;
using Cybertrap.Session.Network;

namespace Cybertrap.Tests.EditMode.Network
{
    /// <summary>
    /// A network in memory: one host end, player ends, and messages that wait for <see cref="Deliver"/>
    /// as they would wait on a real one.
    /// </summary>
    internal sealed class Wire
    {
        public const ulong HostId = 0;

        private readonly Queue<Action> _inFlight = new Queue<Action>();
        private readonly Dictionary<ulong, End> _players = new Dictionary<ulong, End>();
        private ulong _nextId = 1;

        public Wire()
        {
            Host = new End(this, HostId);
        }

        public End Host { get; }

        public int SentByTheHost { get; private set; }

        public End NewPlayer()
        {
            var end = new End(this, _nextId++);
            _players.Add(end.Id, end);
            return end;
        }

        public void Connect(End player)
        {
            player.Open = true;
            player.RaiseConnected(HostId);
            Host.RaiseConnected(player.Id);
        }

        public void Disconnect(End player)
        {
            player.Open = false;
            player.RaiseDisconnected(HostId);
            Host.RaiseDisconnected(player.Id);
        }

        public void Deliver()
        {
            while (_inFlight.Count > 0)
            {
                _inFlight.Dequeue()();
            }
        }

        private void Carry(End from, ulong to, byte[] message)
        {
            if (from.Id == HostId)
            {
                SentByTheHost++;
                if (_players.TryGetValue(to, out End player) && player.Open)
                {
                    _inFlight.Enqueue(() => player.RaiseReceived(HostId, message));
                }
            }
            else if (from.Open)
            {
                _inFlight.Enqueue(() => Host.RaiseReceived(from.Id, message));
            }
        }

        public sealed class End : ITransport
        {
            private readonly Wire _wire;

            public End(Wire wire, ulong id)
            {
                _wire = wire;
                Id = id;
            }

            public event Action<ulong> PeerConnected;

            public event Action<ulong> PeerDisconnected;

            public event Action<ulong, byte[]> Received;

            public ulong Id { get; }

            public bool Open { get; set; }

            public void Send(ulong peer, byte[] message)
            {
                _wire.Carry(this, peer, message);
            }

            public void Tick(double realSeconds)
            {
            }

            public void Dispose()
            {
            }

            public void RaiseConnected(ulong peer)
            {
                PeerConnected?.Invoke(peer);
            }

            public void RaiseDisconnected(ulong peer)
            {
                PeerDisconnected?.Invoke(peer);
            }

            public void RaiseReceived(ulong peer, byte[] message)
            {
                Received?.Invoke(peer, message);
            }
        }
    }
}
