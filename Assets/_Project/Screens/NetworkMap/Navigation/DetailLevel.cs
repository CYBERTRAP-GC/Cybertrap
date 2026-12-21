namespace Cybertrap.Screens.NetworkMap.Navigation
{
    /// <summary>How much the map shows, from the whole group down to the inside of a VLAN (GDD, part 5).</summary>
    public enum DetailLevel
    {
        /// <summary>Sites and the VPN links between them.</summary>
        Group,

        /// <summary>Plus the routers, firewalls, VPN gateways and VLANs of each site.</summary>
        Equipment,

        /// <summary>Plus the hosts of each VLAN, by desk.</summary>
        Vlan,
    }
}
