namespace Cybertrap.Content.Schema
{
    public static class ItModelConstants
    {
        /// <summary>The oldest version of the IT model file this code reads.</summary>
        public const int FirstSchemaVersion = 1;

        /// <summary>The current version of the file format (record 0007).</summary>
        public const int LatestSchemaVersion = 2;

        /// <summary>Range of an 802.1Q VLAN tag.</summary>
        public const int MinVlanTag = 1;

        public const int MaxVlanTag = 4094;

        /// <summary>An IPv4 address is four dot-separated numbers, a CIDR prefix is at most 32 bits.</summary>
        public const int Ipv4PartCount = 4;

        public const int MaxIpv4PrefixLength = 32;

        /// <summary>Range of the offsets from UTC in use in the world.</summary>
        public const int MinUtcOffsetHours = -12;

        public const int MaxUtcOffsetHours = 14;

        public const int MinActivityWeight = 1;

        /// <summary>A version 1 file has no weight: every site counts the same.</summary>
        public const int DefaultActivityWeight = 1;

        /// <summary>Starts the ids of the accounts made from the host groups. A file may not use it.</summary>
        public const string GeneratedAccountIdPrefix = "usr-";
    }
}
