using System;
using System.Collections.Generic;
using Cybertrap.Core.Model;

namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>
    /// The lines of the map: the network links of the model (LAN and VPN), from device centre to
    /// device centre, and one line from each device to each VLAN attached to it.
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
                var points = new[] { devices[link.DeviceA].Bounds.Center, devices[link.DeviceB].Bounds.Center };
                edges.Add(new MapEdge(kind, link.Index, link.DeviceA, link.DeviceB, points));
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
                        AttachmentPath(devices[device.Index].Bounds, vlans[vlan].Bounds)));
                }
            }
        }

        // Across when the VLAN sits beside the device, straight down when it is under it. Otherwise down
        // the trunk to the middle of the VLAN, then across to its nearer side: lines never cut through
        // another VLAN box.
        private static MapPoint[] AttachmentPath(MapRect device, MapRect vlan)
        {
            if (vlan.Y < device.Bottom && vlan.Bottom > device.Y)
            {
                float y = (Math.Max(vlan.Y, device.Y) + Math.Min(vlan.Bottom, device.Bottom)) / 2f;
                bool right = vlan.X >= device.Right;
                return new[]
                {
                    new MapPoint(right ? device.Right : device.X, y), new MapPoint(right ? vlan.X : vlan.Right, y),
                };
            }

            MapPoint start = device.BottomCenter;
            if (start.X >= vlan.X && start.X <= vlan.Right)
            {
                return new[] { start, new MapPoint(start.X, vlan.Y) };
            }

            float middle = vlan.Center.Y;
            float side = start.X < vlan.X ? vlan.X : vlan.Right;
            return new[] { start, new MapPoint(start.X, middle), new MapPoint(side, middle) };
        }
    }
}
