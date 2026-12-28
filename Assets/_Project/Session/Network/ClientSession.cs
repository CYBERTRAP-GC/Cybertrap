using System;
using Cybertrap.Core.Commands;

namespace Cybertrap.Session.Network
{
    /// <summary>
    /// A player's side of a team game. The game it holds is a copy: it never runs a frame, it is replaced
    /// by each snapshot of the host. Screens read it as they read a local game, and their commands go to the host.
    /// </summary>
    public sealed class ClientSession : ICommandChannel, IDisposable
    {
        private readonly GameSession _copy;
        private readonly ITransport _transport;
        private readonly ActorRole _role;
        private ulong? _host;

        public ClientSession(GameSession copy, ITransport transport, ActorRole role)
        {
            _copy = copy ?? throw new ArgumentNullException(nameof(copy));
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
            _role = role;
            _transport.PeerConnected += OnConnected;
            _transport.PeerDisconnected += OnDisconnected;
            _transport.Received += OnReceived;
        }

        /// <summary>The first game of the host has arrived, again after a loss.</summary>
        public event Action Joined;

        public event Action Lost;

        /// <summary>Why the host turned us away, or why its game cannot be loaded here.</summary>
        public event Action<string> Failed;

        /// <summary>The save just loaded and the size of its message.</summary>
        public event Action<string, int> SnapshotApplied;

        public bool IsSynchronised { get; private set; }

        public CommandRejection Check(Actor actor, ICommand command)
        {
            return _copy.Commands.Check(actor, command);
        }

        /// <summary>Accepted means sent: the host checks it again, and its next game shows what it did.</summary>
        public SubmitResult Submit(Actor actor, ICommand command)
        {
            CommandRejection rejection = Check(actor, command);
            if (rejection != CommandRejection.None)
            {
                return SubmitResult.Rejected(rejection);
            }

            if (_host == null)
            {
                return SubmitResult.Rejected(CommandRejection.NotAllowed);
            }

            _transport.Send(_host.Value, NetworkMessages.Command(actor, command));
            return SubmitResult.Accepted(0);
        }

        public void Dispose()
        {
            _transport.PeerConnected -= OnConnected;
            _transport.PeerDisconnected -= OnDisconnected;
            _transport.Received -= OnReceived;
        }

        private void OnConnected(ulong host)
        {
            _host = host;
            _transport.Send(host, NetworkMessages.Join(NetworkConstants.ProtocolVersion, _role));
        }

        private void OnDisconnected(ulong host)
        {
            bool wasSynchronised = IsSynchronised;
            _host = null;
            IsSynchronised = false;
            if (wasSynchronised)
            {
                Lost?.Invoke();
            }
        }

        private void OnReceived(ulong peer, byte[] message)
        {
            if (!NetworkMessages.TryReadKind(message, out MessageKind kind))
            {
                return;
            }

            if (kind == MessageKind.Snapshot)
            {
                Apply(message);
            }
            else if (kind == MessageKind.Refused)
            {
                Failed?.Invoke(NetworkMessages.ReadText(message));
            }
        }

        private void Apply(byte[] message)
        {
            string error = "unreadable snapshot";
            if (!NetworkMessages.TryReadSnapshot(message, out string save) || !_copy.TryLoad(save, out error))
            {
                Failed?.Invoke(error);
                return;
            }

            SnapshotApplied?.Invoke(save, message.Length);
            if (!IsSynchronised)
            {
                IsSynchronised = true;
                Joined?.Invoke();
            }
        }
    }
}
