using System;
using System.Collections.Generic;
using Cybertrap.Core.Model;

namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>
    /// Builds the whole map from the IT model: every site is laid out on its own, then the head office
    /// (the site with the most VPN links) goes in the centre, the first half of the other sites in a
    /// column on its left and the rest in a column on its right, in model order. Plain C# with no
    /// randomness: the same model and settings always give the same map.
    /// </summary>
    public static class NetworkMapLayoutBuilder
    {
        public static NetworkMapLayout Build(ItModel model, NetworkMapLayoutSettings settings)
        {
            int hub = HubSite(model);
            var layouter = new SiteLayouter(model, settings, HostBlockCollector.CollectByVlan(model));
            var sites = new List<SiteLayout>(model.Sites.Count);
            for (int i = 0; i < model.Sites.Count; i++)
            {
                sites.Add(layouter.Layout(i, i == hub));
            }

            return Assemble(model, sites, hub, settings.SiteGap);
        }

        /// <summary>The site with the most VPN links; the first one in model order on a tie.</summary>
        private static int HubSite(ItModel model)
        {
            var vpnLinks = new int[model.Sites.Count];
            foreach (NetworkLink link in model.Network.Links)
            {
                if (link.Kind == LinkKind.Vpn)
                {
                    vpnLinks[model.Network.Devices[link.DeviceA].SiteIndex]++;
                    vpnLinks[model.Network.Devices[link.DeviceB].SiteIndex]++;
                }
            }

            int hub = 0;
            for (int i = 1; i < vpnLinks.Length; i++)
            {
                hub = vpnLinks[i] > vpnLinks[hub] ? i : hub;
            }

            return hub;
        }

        private static NetworkMapLayout Assemble(ItModel model, List<SiteLayout> sites, int hub, float siteGap)
        {
            var others = new List<int>();
            for (int i = 0; i < sites.Count; i++)
            {
                if (i != hub)
                {
                    others.Add(i);
                }
            }

            List<int> left = others.GetRange(0, others.Count / 2);
            List<int> right = others.GetRange(left.Count, others.Count - left.Count);
            float leftWidth = ColumnWidth(sites, left);
            float hubLeft = left.Count > 0 ? leftWidth + siteGap : 0f;
            float hubRight = sites.Count > 0 ? hubLeft + sites[hub].Width : 0f;

            var origins = new MapPoint[sites.Count];
            if (sites.Count > 0)
            {
                origins[hub] = new MapPoint(hubLeft, 0f);
            }

            float leftHeight = PlaceColumn(sites, left, siteGap, origins, i => leftWidth - sites[i].Width);
            float rightHeight = PlaceColumn(sites, right, siteGap, origins, _ => hubRight + siteGap);
            float width = right.Count > 0 ? hubRight + siteGap + ColumnWidth(sites, right) : hubRight;
            float height = Math.Max(sites.Count > 0 ? sites[hub].Height : 0f, Math.Max(leftHeight, rightHeight));

            var siteNodes = new List<SiteNode>(sites.Count);
            var vlans = new VlanNode[model.Vlans.Count];
            var devices = new DeviceNode[model.Network.Devices.Count];
            var blocks = new List<HostBlock>();
            for (int i = 0; i < sites.Count; i++)
            {
                MapPoint origin = origins[i];
                siteNodes.Add(new SiteNode(
                    i, sites[i].IsHub, new MapRect(origin.X, origin.Y, sites[i].Width, sites[i].Height)));
                Move(sites[i], origin.X, origin.Y, vlans, devices, blocks);
            }

            List<MapEdge> edges = MapEdgeBuilder.Build(model, vlans, devices);
            return new NetworkMapLayout(siteNodes, vlans, devices, blocks, edges, new MapRect(0f, 0f, width, height));
        }

        private static float ColumnWidth(List<SiteLayout> sites, List<int> column)
        {
            float width = 0f;
            foreach (int site in column)
            {
                width = Math.Max(width, sites[site].Width);
            }

            return width;
        }

        /// <summary>Stacks the sites of a column from the top and gives the height it takes.</summary>
        private static float PlaceColumn(
            List<SiteLayout> sites, List<int> column, float siteGap, MapPoint[] origins, Func<int, float> x)
        {
            float y = 0f;
            foreach (int site in column)
            {
                origins[site] = new MapPoint(x(site), y);
                y += sites[site].Height + siteGap;
            }

            return column.Count > 0 ? y - siteGap : 0f;
        }

        private static void Move(
            SiteLayout site, float dx, float dy, VlanNode[] vlans, DeviceNode[] devices, List<HostBlock> blocks)
        {
            foreach (VlanNode vlan in site.Vlans)
            {
                vlans[vlan.VlanIndex] = new VlanNode(vlan.VlanIndex, vlan.Bounds.Offset(dx, dy));
            }

            foreach (DeviceNode device in site.Devices)
            {
                devices[device.DeviceIndex] = new DeviceNode(device.DeviceIndex, device.Bounds.Offset(dx, dy));
            }

            foreach (HostBlock block in site.HostBlocks)
            {
                blocks.Add(block.WithBounds(block.Bounds.Offset(dx, dy)));
            }
        }
    }
}
