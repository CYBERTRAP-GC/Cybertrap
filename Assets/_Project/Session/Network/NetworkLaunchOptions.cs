using System;
using System.Collections.Generic;
using System.Net;
using Cybertrap.Core.Commands;

namespace Cybertrap.Session.Network
{
    /// <summary>
    /// What the command line asks for, until the lobby asks the players (T118):
    /// <c>-host</c>, or <c>-join 192.168.1.10 -role SocAnalyst</c>, with <c>-netport</c> and <c>-netlog</c>.
    /// </summary>
    public sealed class NetworkLaunchOptions
    {
        private const string HostArgument = "-host";
        private const string JoinArgument = "-join";
        private const string PortArgument = "-netport";
        private const string RoleArgument = "-role";
        private const string LogArgument = "-netlog";

        public NetworkMode Mode { get; private set; }

        /// <summary>The address of the host to join.</summary>
        public string Address { get; private set; }

        public ushort Port { get; private set; } = NetworkConstants.DefaultPort;

        /// <summary>The trainer for the host, the role asked for by a player.</summary>
        public ActorRole Role { get; private set; } = ActorRole.SocAnalyst;

        /// <summary>Write one line per snapshot, to compare the machines.</summary>
        public bool LogSnapshots { get; private set; }

        /// <summary>Other arguments are left to the engine. A bad value of ours gives a solo game and the reason.</summary>
        public static NetworkLaunchOptions Parse(IReadOnlyList<string> arguments, out string error)
        {
            var options = new NetworkLaunchOptions();
            error = null;
            for (int i = 0; i < arguments.Count && error == null; i++)
            {
                string value = i + 1 < arguments.Count ? arguments[i + 1] : null;
                switch (arguments[i])
                {
                    case HostArgument:
                        options.Mode = NetworkMode.Host;
                        break;
                    case JoinArgument:
                        options.Mode = NetworkMode.Join;
                        options.Address = value;
                        error = IPAddress.TryParse(value ?? string.Empty, out _) ? null : JoinArgument + " needs an IP address";
                        break;
                    case PortArgument:
                        error = ushort.TryParse(value, out ushort port) ? null : PortArgument + " needs a port number";
                        options.Port = port;
                        break;
                    case RoleArgument:
                        error = Enum.TryParse(value, true, out ActorRole role) ? null : "unknown role " + value;
                        options.Role = role;
                        break;
                    case LogArgument:
                        options.LogSnapshots = true;
                        break;
                }
            }

            if (error != null)
            {
                return new NetworkLaunchOptions();
            }

            if (options.Mode == NetworkMode.Host)
            {
                options.Role = ActorRole.Trainer;
            }

            return options;
        }
    }
}
