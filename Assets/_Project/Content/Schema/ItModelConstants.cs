namespace Cybertrap.Content.Schema
{
    public static class ItModelConstants
    {
        /// <summary>The version of the IT model file format this code reads.</summary>
        public const int SupportedSchemaVersion = 1;

        /// <summary>Range of an 802.1Q VLAN tag.</summary>
        public const int MinVlanTag = 1;

        public const int MaxVlanTag = 4094;

        /// <summary>An IPv4 address is four dot-separated numbers, a CIDR prefix is at most 32 bits.</summary>
        public const int Ipv4PartCount = 4;

        public const int MaxIpv4PrefixLength = 32;
    }
}
