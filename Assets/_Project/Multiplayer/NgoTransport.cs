using System;
using Cybertrap.Session.Network;
using Unity.Collections;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Cybertrap.Multiplayer
{
    /// <summary>
    /// The pipe over Netcode for GameObjects, on a local network (ADR 0008): only its custom messages
    /// are used. No replicated object, no scene management, no approval: the session does its own join.
    /// </summary>
    public sealed class NgoTransport : ITransport
    {
        private const string MessageName = "cybertrap";
        private const string ListenOnEveryInterface = "0.0.0.0";
        private const double ReconnectDelaySeconds = 2;

        private readonly GameObject _root;
        private readonly NetworkManager _manager;
        private readonly bool _isHost;
        private double _sinceLost;
        private bool _isLost;

        private NgoTransport(bool isHost, string address, ushort port)
        {
            _isHost = isHost;
            _root = new GameObject("Network");
            Object.DontDestroyOnLoad(_root);
            var transport = _root.AddComponent<UnityTransport>();
            _manager = _root.AddComponent<NetworkManager>();
            _manager.NetworkConfig = new NetworkConfig
            {
                NetworkTransport = transport,
                EnableSceneManagement = false,
                ConnectionApproval = false,
            };

            // true: the engine does not override these with its own command line arguments.
            transport.SetConnectionData(true, address, port, ListenOnEveryInterface);
            _manager.OnClientConnectedCallback += OnConnected;
            _manager.OnClientDisconnectCallback += OnDisconnected;
            Start();
        }

        public event Action<ulong> PeerConnected;

        public event Action<ulong> PeerDisconnected;

        public event Action<ulong, byte[]> Received;

        /// <summary>The trainer's side: waits for players on every network interface.</summary>
        public static NgoTransport Listen(ushort port)
        {
            return new NgoTransport(true, ListenOnEveryInterface, port);
        }

        /// <summary>A player's side. It keeps trying until the host answers, and again after a loss.</summary>
        public static NgoTransport Connect(string address, ushort port)
        {
            return new NgoTransport(false, address, port);
        }

        public void Send(ulong peer, byte[] message)
        {
            if (!_manager.IsListening)
            {
                return;
            }

            using var writer = new FastBufferWriter(message.Length + sizeof(int), Allocator.Temp);
            writer.WriteValueSafe(message.Length);
            writer.WriteBytesSafe(message);
            _manager.CustomMessagingManager.SendNamedMessage(
                MessageName, peer, writer, NetworkDelivery.ReliableFragmentedSequenced);
        }

        public void Tick(double realSeconds)
        {
            if (!_isLost)
            {
                return;
            }

            _sinceLost += realSeconds;
            if (_sinceLost < ReconnectDelaySeconds || _manager.ShutdownInProgress)
            {
                return;
            }

            if (_manager.IsListening)
            {
                _manager.Shutdown();
                return;
            }

            _isLost = false;
            Start();
        }

        public void Dispose()
        {
            // The game may be closing: the manager can be gone before we are.
            if (_manager == null)
            {
                return;
            }

            _manager.OnClientConnectedCallback -= OnConnected;
            _manager.OnClientDisconnectCallback -= OnDisconnected;
            _manager.Shutdown();
            Object.Destroy(_root);
        }

        private void Start()
        {
            bool started = _isHost ? _manager.StartServer() : _manager.StartClient();
            if (started)
            {
                _manager.CustomMessagingManager.RegisterNamedMessageHandler(MessageName, OnMessage);
            }
            else
            {
                Debug.LogError("Could not start the network: is the port already taken?");
                Lose();
            }
        }

        private void Lose()
        {
            _isLost = !_isHost;
            _sinceLost = 0;
        }

        // A player is told its own id here, and only ever talks to the host.
        private void OnConnected(ulong clientId)
        {
            PeerConnected?.Invoke(_isHost ? clientId : NetworkManager.ServerClientId);
        }

        private void OnDisconnected(ulong clientId)
        {
            PeerDisconnected?.Invoke(_isHost ? clientId : NetworkManager.ServerClientId);
            Lose();
        }

        private void OnMessage(ulong sender, FastBufferReader reader)
        {
            reader.ReadValueSafe(out int length);
            if (length <= 0 || length > reader.Length - reader.Position)
            {
                return;
            }

            var message = new byte[length];
            reader.ReadBytesSafe(ref message, length);
            Received?.Invoke(sender, message);
        }
    }
}
