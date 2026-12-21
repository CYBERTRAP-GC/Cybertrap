using System;
using System.Collections.Generic;
using Cybertrap.Core.Model;

namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>
    /// Lays out one site, Packet Tracer style. The head office stacks its devices in a column, then
    /// shows its VLANs in two columns on each side of a corridor, where the trunk line runs down. A
    /// branch site is compact: its devices and its server-only VLANs on one row, its workstation
    /// VLANs stacked under them.
    /// </summary>
    internal sealed class SiteLayouter
    {
        private readonly ItModel _model;
        private readonly NetworkMapLayoutSettings _settings;
        private readonly List<HostBlock>[] _blocksByVlan;

        public SiteLayouter(ItModel model, NetworkMapLayoutSettings settings, List<HostBlock>[] blocksByVlan)
        {
            _model = model;
            _settings = settings;
            _blocksByVlan = blocksByVlan;
        }

        public SiteLayout Layout(int siteIndex, bool isHub)
        {
            return isHub ? LayoutHub(siteIndex) : LayoutBranch(siteIndex);
        }

        private SiteLayout LayoutHub(int siteIndex)
        {
            List<int> vlans = VlansOf(siteIndex);
            List<int> devices = DevicesOf(siteIndex);
            GridMetrics vlanGrid = HubVlanGrid(vlans);
            float columnHeight = Span(devices.Count, _settings.DeviceHeight, _settings.DeviceBandGap);
            float contentWidth = Math.Max(devices.Count > 0 ? _settings.DeviceWidth : 0f, vlanGrid.Width);
            float top = _settings.HeaderHeight + _settings.Padding;
            float vlanTop = devices.Count > 0 ? top + columnHeight + _settings.DeviceBandGap : top;

            var site = new SiteLayout(
                siteIndex, true, contentWidth + 2 * _settings.Padding, vlanTop + vlanGrid.Height + _settings.Padding);
            float deviceLeft = _settings.Padding + (contentWidth - _settings.DeviceWidth) / 2f;
            for (int i = 0; i < devices.Count; i++)
            {
                float y = top + i * (_settings.DeviceHeight + _settings.DeviceBandGap);
                AddDevice(site, devices[i], deviceLeft, y);
            }

            float vlanLeft = _settings.Padding + (contentWidth - vlanGrid.Width) / 2f;
            for (int i = 0; i < vlans.Count; i++)
            {
                AddVlan(site, vlans[i], vlanGrid.Cell(i).Offset(vlanLeft, vlanTop));
            }

            return site;
        }

        private SiteLayout LayoutBranch(int siteIndex)
        {
            List<int> devices = DevicesOf(siteIndex);
            var rowVlans = new List<int>();
            var stackedVlans = new List<int>();
            foreach (int vlan in VlansOf(siteIndex))
            {
                (HasOnlyServers(vlan) ? rowVlans : stackedVlans).Add(vlan);
            }

            float top = _settings.HeaderHeight + _settings.Padding;
            float rowWidth = 0f;
            float rowHeight = devices.Count > 0 ? _settings.DeviceHeight : 0f;
            var rowCells = new List<MapRect>();
            for (int i = 0; i < devices.Count; i++)
            {
                rowWidth += (i > 0 ? _settings.Gap : 0f) + _settings.DeviceWidth;
            }

            foreach (int vlan in rowVlans)
            {
                MapRect cell = VlanCell(vlan);
                float x = rowWidth + (rowWidth > 0f ? _settings.Gap : 0f);
                rowCells.Add(new MapRect(x, 0f, cell.Width, cell.Height));
                rowWidth = x + cell.Width;
                rowHeight = Math.Max(rowHeight, cell.Height);
            }

            float stackTop = top + (rowHeight > 0f ? rowHeight + _settings.Gap : 0f);
            float stackWidth = 0f;
            float stackHeight = 0f;
            var stackCells = new List<MapRect>();
            foreach (int vlan in stackedVlans)
            {
                MapRect cell = VlanCell(vlan);
                float y = stackHeight + (stackCells.Count > 0 ? _settings.Gap : 0f);
                stackCells.Add(new MapRect(0f, y, cell.Width, cell.Height));
                stackHeight = y + cell.Height;
                stackWidth = Math.Max(stackWidth, cell.Width);
            }

            float bottom = stackCells.Count > 0 ? stackTop + stackHeight : top + rowHeight;
            var site = new SiteLayout(
                siteIndex, false, Math.Max(rowWidth, stackWidth) + 2 * _settings.Padding, bottom + _settings.Padding);
            for (int i = 0; i < devices.Count; i++)
            {
                float x = _settings.Padding + i * (_settings.DeviceWidth + _settings.Gap);
                AddDevice(site, devices[i], x, top + (rowHeight - _settings.DeviceHeight) / 2f);
            }

            for (int i = 0; i < rowVlans.Count; i++)
            {
                AddVlan(site, rowVlans[i], rowCells[i].Offset(_settings.Padding, top));
            }

            for (int i = 0; i < stackedVlans.Count; i++)
            {
                AddVlan(site, stackedVlans[i], stackCells[i].Offset(_settings.Padding, stackTop));
            }

            return site;
        }

        private List<int> VlansOf(int siteIndex)
        {
            var vlans = new List<int>();
            for (int i = 0; i < _model.Vlans.Count; i++)
            {
                if (_model.Vlans[i].SiteIndex == siteIndex)
                {
                    vlans.Add(i);
                }
            }

            return vlans;
        }

        // Gateways first, then firewalls, then routers: the way out of the site reads from the top.
        private List<int> DevicesOf(int siteIndex)
        {
            IReadOnlyList<Device> all = _model.Network.Devices;
            var devices = new List<int>();
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i].SiteIndex == siteIndex)
                {
                    devices.Add(i);
                }
            }

            devices.Sort((a, b) => CompareDevices(all[a], all[b]));
            return devices;
        }

        private static int CompareDevices(Device a, Device b)
        {
            int byKind = KindRank(a.Kind).CompareTo(KindRank(b.Kind));
            return byKind != 0 ? byKind : a.Index.CompareTo(b.Index);
        }

        private static int KindRank(DeviceKind kind)
        {
            switch (kind)
            {
                case DeviceKind.VpnGateway: return 0;
                case DeviceKind.Firewall: return 1;
                default: return 2;
            }
        }

        private bool HasOnlyServers(int vlan)
        {
            List<HostBlock> blocks = _blocksByVlan[vlan];
            return blocks.Count > 0 && blocks.TrueForAll(block => block.Kind == HostBlockKind.SingleHost);
        }

        /// <summary>The size of a VLAN box: its title band, then its blocks inside the padding.</summary>
        private MapRect VlanCell(int vlan)
        {
            var blocks = new BlockArrangement(_blocksByVlan[vlan], _settings);
            return new MapRect(
                0f, 0f, blocks.Width + 2 * _settings.Padding, _settings.HeaderHeight + blocks.Height + 2 * _settings.Padding);
        }

        // The VLAN boxes of the head office share one size, so they line up on both sides of the corridor.
        private GridMetrics HubVlanGrid(List<int> vlans)
        {
            float cellWidth = 0f;
            float cellHeight = 0f;
            foreach (int vlan in vlans)
            {
                MapRect cell = VlanCell(vlan);
                cellWidth = Math.Max(cellWidth, cell.Width);
                cellHeight = Math.Max(cellHeight, cell.Height);
            }

            return GridMetrics.For(
                vlans.Count, _settings.VlanColumns, cellWidth, cellHeight, _settings.CorridorWidth, _settings.Gap);
        }

        private void AddDevice(SiteLayout site, int device, float x, float y)
        {
            site.Devices.Add(new DeviceNode(device, new MapRect(x, y, _settings.DeviceWidth, _settings.DeviceHeight)));
        }

        private void AddVlan(SiteLayout site, int vlan, MapRect bounds)
        {
            site.Vlans.Add(new VlanNode(vlan, bounds));
            var blocks = new BlockArrangement(_blocksByVlan[vlan], _settings);
            float left = bounds.X + _settings.Padding;
            float top = bounds.Y + _settings.HeaderHeight + _settings.Padding;
            site.HostBlocks.AddRange(blocks.Place(left, top));
        }

        private static float Span(int count, float size, float gap)
        {
            return count == 0 ? 0f : count * size + (count - 1) * gap;
        }
    }
}
