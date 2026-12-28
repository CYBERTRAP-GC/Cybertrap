namespace Cybertrap.Session.Network
{
    public enum MessageKind : byte
    {
        /// <summary>Player to host: the protocol version and the role asked for.</summary>
        Join = 1,

        /// <summary>Host to player: the reason it will not have them.</summary>
        Refused = 2,

        /// <summary>Host to player: the whole game, as a compressed save.</summary>
        Snapshot = 3,

        /// <summary>Player to host: one command to run.</summary>
        Command = 4,
    }
}
