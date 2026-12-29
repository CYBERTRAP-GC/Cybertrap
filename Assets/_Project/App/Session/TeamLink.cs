using System;
using Cybertrap.Core.Commands;
using Cybertrap.Multiplayer;
using Cybertrap.Session;
using Cybertrap.Session.Network;
using Cybertrap.UI.Shell;
using UnityEngine;

namespace Cybertrap.App.Session
{
    /// <summary>
    /// What ties the game of this machine to the others: nothing when playing alone, the host side or a
    /// player's side of a team game otherwise.
    /// </summary>
    internal sealed class TeamLink : IDisposable
    {
        private readonly GameSession _game;
        private readonly ITransport _transport;
        private readonly HostSession _host;
        private readonly ClientSession _client;
        private readonly bool _logSnapshots;
        private string _notice;

        private TeamLink(GameSession game, NetworkLaunchOptions options)
        {
            _game = game;
            _logSnapshots = options.LogSnapshots;

            // The others wait for this machine: a team game goes on when its window loses the focus.
            if (options.Mode != NetworkMode.Solo)
            {
                Application.runInBackground = true;
            }

            if (options.Mode == NetworkMode.Host)
            {
                _transport = NgoTransport.Listen(options.Port);
                _host = new HostSession(game, _transport);
                Follow(_host);
                Debug.Log($"Hosting a team game on port {options.Port}");
            }
            else if (options.Mode == NetworkMode.Join)
            {
                _transport = NgoTransport.Connect(options.Address, options.Port);
                _client = new ClientSession(game, _transport, options.Role);
                Follow(_client);
                Debug.Log($"Joining {options.Address}:{options.Port} as {options.Role}");
            }
        }

        /// <summary>False on a player's machine: the host runs the simulation.</summary>
        public bool RunsTheGame => _client == null;

        public ICommandChannel Commands => _client != null ? _client : (ICommandChannel)_game.Commands;

        public static TeamLink Open(GameSession game, NetworkLaunchOptions options)
        {
            return new TeamLink(game, options);
        }

        /// <returns>The key of a message to show, or null.</returns>
        public string Tick(double realSeconds)
        {
            _transport?.Tick(realSeconds);
            _host?.Tick(realSeconds);
            string notice = _notice;
            _notice = null;
            return notice;
        }

        public void Dispose()
        {
            _host?.Dispose();
            _client?.Dispose();
            _transport?.Dispose();
        }

        private void Follow(HostSession host)
        {
            host.PlayerJoined += role => Tell(ShellTextKeys.PlayerJoined, $"A player joined as {role}");
            host.PlayerLeft += role => Tell(ShellTextKeys.PlayerLeft, $"The {role} player left");
            host.SnapshotSent += (save, bytes) => Trace("sent", save, bytes);
        }

        private void Follow(ClientSession client)
        {
            client.Joined += () => Tell(ShellTextKeys.TeamJoined, "Synchronised with the host");
            client.Lost += () => Tell(ShellTextKeys.TeamLost, "Lost the host, trying again");
            client.Failed += reason => Tell(ShellTextKeys.TeamFailed, "Could not join: " + reason);
            client.SnapshotApplied += (save, bytes) => Trace("applied", _logSnapshots ? _game.Save() : save, bytes);
        }

        private void Tell(string textKey, string log)
        {
            _notice = textKey;
            Debug.Log("Team: " + log);
        }

        // On a player, the digest is taken from its own copy written again: equal lines mean equal games.
        private void Trace(string action, string save, int bytes)
        {
            if (_logSnapshots)
            {
                Debug.Log($"net {action} step={_game.Clock.StepCount} digest={SaveDigest.Of(save)} bytes={bytes} save={save.Length}");
            }
        }
    }
}
