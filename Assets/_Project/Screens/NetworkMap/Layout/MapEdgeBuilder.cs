using System.Collections.Generic;
using Cybertrap.Core.Model;

namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>
    /// The lines of the map: the network links of the model (LAN and VPN), from device centre to
    /// device centre, and one line from each device down to each VLAN attached to it.
    /// </summary>
    internal static class MapEdgeBuilder
    {
        public static List<MapEdge> Build(ItModel model, IReadOnlyList<VlanNode> vlans, IReadOnlyList<DeviceNode> devices)
        {
            var edges = new List<MapEdge>();
            AddLinks(model.Network.Links, devices, edges);
            AddAttachments(model.Network.Devices, vlans, devices, edges);
            return edges;
        }

        private static void AddLinks(IReadOnlyList<NetworkLink> links, IReadOnlyList<DeviceNode> devices, List<MapEdge> edges)
        {
            foreach (NetworkLink link in links)
            {
                MapEdgeKind kind = link.Kind == LinkKind.Vpn ? MapEdgeKind.Vpn : MapEdgeKind.Lan;
                edges.Add(new MapEdge(
                    kind, link.Index, link.DeviceA, link.DeviceB,
                    devices[link.DeviceA].Bounds.Center, devices[link.DeviceB].Bounds.Center));
            }
        }

        private static void AddAttachments(
            IReadOnlyList<Device> modelDevices, IReadOnlyList<VlanNode> vlans, IReadOnlyList<DeviceNode> devices,
            List<MapEdge> edges)
        {
            foreach (Device device in modelDevices)
            {
                foreach (int vlan in device.VlanIndexes)
                {
                    edges.Add(new MapEdge(
                        MapEdgeKind.VlanAttachment, NetworkMapLayout.None, device.Index, vlan,
                        devices[device.Index].Bounds.BottomCenter, vlans[vlan].Bounds.TopCenter));
                }
            }
        }
    }
}
