using System;
using System.Collections.Generic;
using Cybertrap.Core.Model;

namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>
    /// Builds the whole map from the IT model: every site is laid out on its own, then the sites are
    /// placed on a grid in model order and the links are drawn between the nodes. Plain C# with no
    /// randomness: the same model and settings always give the same map.
    /// </summary>
    public static class NetworkMapLayoutBuilder
    {
        public static NetworkMapLayout Build(ItModel model, NetworkMapLayoutSettings settings)
        {
            var layouter = new SiteLayouter(model, settings, HostBlockCollector.CollectByVlan(model));
            var sites = new List<SiteLayout>(model.Sites.Count);
            for (int i = 0; i < model.Sites.Count; i++)
            {
                sites.Add(layouter.Layout(i));
            }

            return Assemble(model, sites, settings.SiteGap);
        }

        private static NetworkMapLayout Assemble(ItModel model, List<SiteLayout> sites, float siteGap)
        {
            int columns = Math.Max(1, (int)Math.Ceiling(Math.Sqrt(sites.Count)));
            float[] columnLefts = Starts(ColumnWidths(sites, columns), siteGap, out float width);
            float[] rowTops = Starts(RowHeights(sites, columns), siteGap, out float height);

            var siteNodes = new List<SiteNode>(sites.Count);
            var vlans = new VlanNode[model.Vlans.Count];
            var devices = new DeviceNode[model.Network.Devices.Count];
            var blocks = new List<HostBlock>();
            for (int i = 0; i < sites.Count; i++)
            {
                float dx = columnLefts[i % columns];
                float dy = rowTops[i / columns];
                siteNodes.Add(new SiteNode(i, new MapRect(dx, dy, sites[i].Width, sites[i].Height)));
                Move(sites[i], dx, dy, vlans, devices, blocks);
            }

            List<MapEdge> edges = MapEdgeBuilder.Build(model, vlans, devices);
            return new NetworkMapLayout(siteNodes, vlans, devices, blocks, edges, new MapRect(0f, 0f, width, height));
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

        private static float[] ColumnWidths(List<SiteLayout> sites, int columns)
        {
            var widths = new float[Math.Min(columns, sites.Count)];
            for (int i = 0; i < sites.Count; i++)
            {
                widths[i % columns] = Math.Max(widths[i % columns], sites[i].Width);
            }

            return widths;
        }

        private static float[] RowHeights(List<SiteLayout> sites, int columns)
        {
            var heights = new float[(sites.Count + columns - 1) / columns];
            for (int i = 0; i < sites.Count; i++)
            {
                heights[i / columns] = Math.Max(heights[i / columns], sites[i].Height);
            }

            return heights;
        }

        /// <summary>Where each column (or row) starts, and the total span.</summary>
        private static float[] Starts(float[] sizes, float gap, out float span)
        {
            var starts = new float[sizes.Length];
            float position = 0f;
            for (int i = 0; i < sizes.Length; i++)
            {
                starts[i] = position;
                position += sizes[i] + gap;
            }

            span = sizes.Length == 0 ? 0f : position - gap;
            return starts;
        }
    }
}
