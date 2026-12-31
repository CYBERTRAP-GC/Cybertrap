using System;
using System.Collections.Generic;
using Cybertrap.Core.Commands;

namespace Cybertrap.Session.Network
{
    /// <summary>
    /// The host side of a team game: this machine runs the simulation, takes the commands of the players
    /// under the role they joined with, and sends them the game. A player who leaves does not stop it.
    /// </summary>
    public sealed class HostSession : IDisposable
    {
        private readonly GameSession _game;
        private readonly ITransport _transport;
        private readonly Dictionary<ulong, ActorRole> _players = new Dictionary<ulong, ActorRole>();
        private double _sinceSnapshot;
        private string _lastSent;

        public HostSession(GameSession game, ITransport transport)
        {
            _game = game ?? throw new ArgumentNullException(nameof(game));
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
            _transport.Received += OnReceived;
            _transport.PeerDisconnected += OnDisconnected;
        }

        public event Action<ActorRole> PlayerJoined;

        public event Action<ActorRole> PlayerLeft;

        /// <summary>The save just sent to the players and the size of its message.</summary>
        public event Action<string, int> SnapshotSent;

        public int PlayerCount => _players.Count;

        /// <summary>Call after each frame of the game.</summary>
        public void Tick(double realSeconds)
        {
            _sinceSnapshot += realSeconds;
            if (_players.Count == 0 || _sinceSnapshot < NetworkConstants.SnapshotIntervalSeconds)
            {
                return;
            }

            _sinceSnapshot = 0;
            string save = _game.Save();
            if (save != _lastSent)
            {
                _lastSent = save;
                Send(save, _players.Keys);
            }
        }

        public void Dispose()
        {
            _transport.Received -= OnReceived;
            _transport.PeerDisconnected -= OnDisconnected;
        }

        private void Send(string save, IEnumerable<ulong> peers)
        {
            byte[] message = NetworkMessages.Snapshot(save);
            foreach (ulong peer in peers)
            {
                _transport.Send(peer, message);
            }

            SnapshotSent?.Invoke(save, message.Length);
        }

        private void OnReceived(ulong peer, byte[] message)
        {
            if (!NetworkMessages.TryReadKind(message, out MessageKind kind))
            {
                return;
            }

            if (kind == MessageKind.Join)
            {
                Welcome(peer, message);
            }
            else if (kind == MessageKind.Command && _players.TryGetValue(peer, out ActorRole role))
            {
                Run(peer, role, message);
            }
        }

        private void Welcome(ulong peer, byte[] message)
        {
            if (!NetworkMessages.TryReadJoin(message, out int version, out ActorRole role))
            {
                _transport.Send(peer, NetworkMessages.Refused("unreadable request"));
            }
            else if (version != NetworkConstants.ProtocolVersion)
            {
                _transport.Send(peer, NetworkMessages.Refused(
                    $"the host speaks version {NetworkConstants.ProtocolVersion}, not {version}"));
            }
            else if (role == ActorRole.System || role == ActorRole.Trainer)
            {
                _transport.Send(peer, NetworkMessages.Refused($"nobody joins as {role}"));
            }
            else
            {
                _players[peer] = role;

                // For this one only: it says nothing about what the others hold.
                Send(_game.Save(), new[] { peer });
                PlayerJoined?.Invoke(role);
            }
        }

        // The role is the one of the join, whatever the message says.
        private void Run(ulong peer, ActorRole role, byte[] message)
        {
            if (NetworkMessages.TryReadCommand(message, out CommandRecord record)
                && _game.Commands.TryCreate(record, out ICommand command))
            {
                _game.Commands.Submit(new Actor(role, "peer-" + peer), command);
            }
        }

        private void OnDisconnected(ulong peer)
        {
            if (_players.TryGetValue(peer, out ActorRole role))
            {
                _players.Remove(peer);
                PlayerLeft?.Invoke(role);
            }
        }
    }
}
