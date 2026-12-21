namespace Cybertrap.Screens.NetworkMap.Layout
{
    public enum MapEdgeKind
    {
        /// <summary>A LAN link between two devices of one site.</summary>
        Lan,

        /// <summary>A VPN link between the gateways of two sites.</summary>
        Vpn,

        /// <summary>A device attached to a VLAN.</summary>
        VlanAttachment,
    }
}
