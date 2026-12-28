namespace Cybertrap.Session.Network
{
    public static class NetworkConstants
    {
        /// <summary>Raised whenever a message changes shape: the host turns other versions away.</summary>
        public const int ProtocolVersion = 1;

        public const ushort DefaultPort = 7777;

        /// <summary>How often the host sends its game to the players, when it has changed.</summary>
        public const double SnapshotIntervalSeconds = 0.25;
    }
}
