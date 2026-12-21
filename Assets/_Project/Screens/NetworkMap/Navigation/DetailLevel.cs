namespace Cybertrap.Screens.NetworkMap.Navigation
{
    /// <summary>
    /// How much the map shows, from the whole group down to the inside of a VLAN (GDD, part 5).
    /// The values go from the least to the most detail, and code compares them (level &gt;= Equipment
    /// means "Equipment or closer"): keep this order when adding a level.
    /// <c>DetailLevelSelectorTests.DetailLevel_Values_GoFromLeastToMostDetail</c> checks it.
    /// </summary>
    public enum DetailLevel
    {
        /// <summary>Sites and the VPN links between them.</summary>
        Group = 0,

        /// <summary>Plus the routers, firewalls, VPN gateways, VLANs and host blocks of each site.</summary>
        Equipment = 1,

        /// <summary>Plus the subnets, the server roles and the VLAN boxes of branch sites.</summary>
        Vlan = 2,
    }
}
