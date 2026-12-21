using System;
using System.Collections.Generic;
using Cybertrap.Core.Model;

namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>
    /// Lays out one site, Packet Tracer style: a title band, a band of network devices under it, then
    /// the VLANs of the site in a grid. The VLAN boxes of a site share one size, so they line up.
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

        public SiteLayout Layout(int siteIndex)
        {
            List<int> vlans = VlansOf(siteIndex);
            List<int> devices = DevicesOf(siteIndex);
            GridMetrics vlanGrid = VlanGrid(vlans);
            float deviceRowWidth = DeviceRowWidth(devices.Count);
            float contentWidth = Math.Max(deviceRowWidth, vlanGrid.Width);
            float deviceTop = _settings.HeaderHeight + _settings.Padding;
            float vlanTop = devices.Count > 0 ? deviceTop + _settings.DeviceHeight + _settings.DeviceBandGap : deviceTop;

            var site = new SiteLayout(
                siteIndex, contentWidth + 2 * _settings.Padding, vlanTop + vlanGrid.Height + _settings.Padding);
            PlaceDevices(site, devices, _settings.Padding + (contentWidth - deviceRowWidth) / 2f, deviceTop);
            PlaceVlans(site, vlans, vlanGrid, _settings.Padding + (contentWidth - vlanGrid.Width) / 2f, vlanTop);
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

        private float DeviceRowWidth(int count)
        {
            return count == 0 ? 0f : count * _settings.DeviceWidth + (count - 1) * _settings.Gap;
        }

        private GridMetrics BlockGrid(int blockCount)
        {
            return GridMetrics.For(
                blockCount, _settings.HostBlockColumns, _settings.HostBlockWidth, _settings.HostBlockHeight,
                _settings.Gap);
        }

        private GridMetrics VlanGrid(List<int> vlans)
        {
            float cellWidth = 0f;
            float cellHeight = 0f;
            foreach (int vlan in vlans)
            {
                GridMetrics blocks = BlockGrid(_blocksByVlan[vlan].Count);
                cellWidth = Math.Max(cellWidth, blocks.Width + 2 * _settings.Padding);
                cellHeight = Math.Max(cellHeight, _settings.HeaderHeight + blocks.Height + 2 * _settings.Padding);
            }

            return GridMetrics.For(vlans.Count, _settings.VlanColumns, cellWidth, cellHeight, _settings.Gap);
        }

        private void PlaceDevices(SiteLayout site, List<int> devices, float left, float top)
        {
            for (int i = 0; i < devices.Count; i++)
            {
                float x = left + i * (_settings.DeviceWidth + _settings.Gap);
                site.Devices.Add(new DeviceNode(
                    devices[i], new MapRect(x, top, _settings.DeviceWidth, _settings.DeviceHeight)));
            }
        }

        private void PlaceVlans(SiteLayout site, List<int> vlans, GridMetrics grid, float left, float top)
        {
            for (int i = 0; i < vlans.Count; i++)
            {
                MapRect bounds = grid.Cell(i).Offset(left, top);
                site.Vlans.Add(new VlanNode(vlans[i], bounds));
                PlaceBlocks(site, _blocksByVlan[vlans[i]], bounds);
            }
        }

        private void PlaceBlocks(SiteLayout site, List<HostBlock> blocks, MapRect vlan)
        {
            GridMetrics grid = BlockGrid(blocks.Count);
            float left = vlan.X + _settings.Padding;
            float top = vlan.Y + _settings.HeaderHeight + _settings.Padding;
            for (int i = 0; i < blocks.Count; i++)
            {
                site.HostBlocks.Add(blocks[i].WithBounds(grid.Cell(i).Offset(left, top)));
            }
        }
    }
}
