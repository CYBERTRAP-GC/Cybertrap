using System;
using System.Collections.Generic;
using System.Linq;
using Cybertrap.Content.Schema;
using Cybertrap.Core.Model;
using Cybertrap.Screens.NetworkMap.Layout;
using Cybertrap.Tests.EditMode.Model;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.NetworkMap
{
    public sealed class NetworkMapLayoutBuilderTests
    {
        private const float DeviceWidth = 4f;
        private const float DeviceHeight = 3f;
        private const float BlockWidth = 6f;
        private const float BlockHeight = 2f;
        private const float TileWidth = 2.5f;
        private const float TileHeight = 2f;
        private const float Header = 1f;
        private const float Padding = 0.5f;
        private const float Gap = 0.25f;
        private const float DeviceBandGap = 2f;
        private const float Corridor = 1.5f;
        private const float SiteGap = 5f;
        private const int VlanColumns = 2;
        private const int BlockColumns = 2;
        private const int TileColumns = 3;

        private static NetworkMapLayoutSettings Settings(int tileColumns = TileColumns)
        {
            return new NetworkMapLayoutSettings(
                DeviceWidth, DeviceHeight, BlockWidth, BlockHeight, TileWidth, TileHeight, Header, Padding, Gap,
                DeviceBandGap, Corridor, SiteGap, VlanColumns, BlockColumns, tileColumns);
        }

        private static ItModel LoadSample()
        {
            ItModelLoadResult result = ItModelLoader.Load(ItModelSample.Json());
            Assert.That(result.IsSuccess, Is.True, string.Join("; ", result.Errors));
            return result.Model;
        }

        private static NetworkMapLayout BuildSample(out ItModel model, int tileColumns = TileColumns)
        {
            model = LoadSample();
            return NetworkMapLayoutBuilder.Build(model, Settings(tileColumns));
        }

        private static IEnumerable<(T A, T B)> Pairs<T>(IReadOnlyList<T> items)
        {
            for (int i = 0; i < items.Count; i++)
            {
                for (int j = i + 1; j < items.Count; j++)
                {
                    yield return (items[i], items[j]);
                }
            }
        }

        [Test]
        public void Build_SampleModel_GivesOneNodePerSiteVlanAndDeviceInModelOrder()
        {
            NetworkMapLayout layout = BuildSample(out ItModel model);

            Assert.That(layout.Sites.Select(site => site.SiteIndex), Is.EqualTo(Enumerable.Range(0, model.Sites.Count)));
            Assert.That(layout.Vlans.Select(vlan => vlan.VlanIndex), Is.EqualTo(Enumerable.Range(0, model.Vlans.Count)));
            Assert.That(layout.Devices.Select(device => device.DeviceIndex),
                Is.EqualTo(Enumerable.Range(0, model.Network.Devices.Count)));
        }

        [Test]
        public void Build_SampleModel_SitesDoNotOverlap()
        {
            NetworkMapLayout layout = BuildSample(out _);

            foreach ((SiteNode a, SiteNode b) in Pairs(layout.Sites))
            {
                Assert.That(a.Bounds.Overlaps(b.Bounds), Is.False, $"Sites {a.SiteIndex} and {b.SiteIndex} overlap.");
            }
        }

        [Test]
        public void Build_SampleModel_VlansAndDevicesDoNotOverlap()
        {
            NetworkMapLayout layout = BuildSample(out _);
            var boxes = layout.Vlans.Select(vlan => vlan.Bounds).Concat(layout.Devices.Select(d => d.Bounds)).ToList();

            foreach ((MapRect a, MapRect b) in Pairs(boxes))
            {
                Assert.That(a.Overlaps(b), Is.False, $"{a} and {b} overlap.");
            }
        }

        [Test]
        public void Build_SampleModel_PutsVlansAndDevicesInsideTheirSite()
        {
            NetworkMapLayout layout = BuildSample(out ItModel model);

            foreach (VlanNode vlan in layout.Vlans)
            {
                MapRect site = layout.Sites[model.Vlans[vlan.VlanIndex].SiteIndex].Bounds;
                Assert.That(site.Contains(vlan.Bounds), Is.True, $"VLAN {vlan.VlanIndex} is outside its site.");
            }

            foreach (DeviceNode device in layout.Devices)
            {
                MapRect site = layout.Sites[model.Network.Devices[device.DeviceIndex].SiteIndex].Bounds;
                Assert.That(site.Contains(device.Bounds), Is.True, $"Device {device.DeviceIndex} is outside its site.");
            }
        }

        [Test]
        public void Build_SampleModel_PutsHostBlocksInsideTheirVlanWithoutOverlap()
        {
            NetworkMapLayout layout = BuildSample(out _);

            foreach (HostBlock block in layout.HostBlocks)
            {
                Assert.That(layout.Vlans[block.VlanIndex].Bounds.Contains(block.Bounds), Is.True,
                    $"Block of host {block.FirstHostIndex} is outside its VLAN.");
            }

            foreach ((HostBlock a, HostBlock b) in Pairs(layout.HostBlocks))
            {
                Assert.That(a.Bounds.Overlaps(b.Bounds), Is.False);
            }
        }

        [Test]
        public void Build_SampleModel_GroupsWorkstationsByVlanAndDesk()
        {
            NetworkMapLayout layout = BuildSample(out ItModel model);
            HostBlock paris = layout.HostBlocks.Single(block =>
                block.Kind == HostBlockKind.WorkstationGroup && block.VlanIndex == model.VlanIds.IndexOf("par-users"));

            Assert.That(paris.HostCount, Is.EqualTo(12));
            Assert.That(model.Hosts[paris.FirstHostIndex].Id, Is.EqualTo("PAR-WS-001"));
        }

        [Test]
        public void Build_SampleModel_DrawsSpecialHostsAlone()
        {
            NetworkMapLayout layout = BuildSample(out ItModel model);
            List<string> singles = layout.HostBlocks
                .Where(block => block.Kind == HostBlockKind.SingleHost)
                .Select(block => model.Hosts[block.FirstHostIndex].Id)
                .ToList();

            Assert.That(singles, Is.EqualTo(new[] { "PAR-DC-01", "PAR-ARIA-01" }));
            Assert.That(layout.HostBlocks.Where(b => b.Kind == HostBlockKind.SingleHost).Select(b => b.HostCount),
                Has.All.EqualTo(1));
        }

        [Test]
        public void Build_SampleModel_HostBlocksCountEveryHostOnce()
        {
            NetworkMapLayout layout = BuildSample(out ItModel model);

            Assert.That(layout.HostBlocks.Sum(block => block.HostCount), Is.EqualTo(model.Hosts.Count));
            Assert.That(layout.HostBlocks, Has.Count.EqualTo(4));
        }

        [Test]
        public void Build_SampleModel_DrawsTheVpnLinkBetweenGatewaysOfTwoSites()
        {
            NetworkMapLayout layout = BuildSample(out ItModel model);
            MapEdge vpn = layout.Edges.Single(edge => edge.Kind == MapEdgeKind.Vpn);
            Device from = model.Network.Devices[vpn.DeviceIndex];
            Device to = model.Network.Devices[vpn.OtherIndex];

            Assert.That(from.Kind, Is.EqualTo(DeviceKind.VpnGateway));
            Assert.That(to.Kind, Is.EqualTo(DeviceKind.VpnGateway));
            Assert.That(from.SiteIndex, Is.Not.EqualTo(to.SiteIndex));
            Assert.That(vpn.From, Is.EqualTo(layout.Devices[from.Index].Bounds.Center));
            Assert.That(vpn.To, Is.EqualTo(layout.Devices[to.Index].Bounds.Center));
        }

        [Test]
        public void Build_SampleModel_DrawsEveryLinkAndOneAttachmentPerDeviceVlan()
        {
            NetworkMapLayout layout = BuildSample(out ItModel model);
            int attachments = model.Network.Devices.Sum(device => device.VlanIndexes.Count);

            Assert.That(layout.Edges.Count(edge => edge.Kind == MapEdgeKind.Lan), Is.EqualTo(1));
            Assert.That(layout.Edges.Count(edge => edge.Kind == MapEdgeKind.Vpn), Is.EqualTo(1));
            Assert.That(layout.Edges.Count(edge => edge.Kind == MapEdgeKind.VlanAttachment), Is.EqualTo(attachments));
        }

        [Test]
        public void Build_SampleModel_RunsAttachmentsAtRightAnglesFromTheDeviceToTheVlanBorder()
        {
            NetworkMapLayout layout = BuildSample(out _);

            foreach (MapEdge edge in layout.Edges.Where(e => e.Kind == MapEdgeKind.VlanAttachment))
            {
                MapRect vlan = layout.Vlans[edge.OtherIndex].Bounds;
                Assert.That(edge.LinkIndex, Is.EqualTo(NetworkMapLayout.None));
                Assert.That(edge.From, Is.EqualTo(layout.Devices[edge.DeviceIndex].Bounds.BottomCenter));
                Assert.That(edge.To.Y == vlan.Y || edge.To.X == vlan.X || edge.To.X == vlan.Right, Is.True,
                    $"Attachment to VLAN {edge.OtherIndex} does not end on its border.");
                for (int i = 1; i < edge.Points.Count; i++)
                {
                    MapPoint a = edge.Points[i - 1];
                    MapPoint b = edge.Points[i];
                    Assert.That(a.X == b.X || a.Y == b.Y, Is.True, $"Segment {a} to {b} is not straight.");
                }
            }
        }

        [Test]
        public void Build_SampleModel_AttachmentsDoNotCrossOtherVlans()
        {
            NetworkMapLayout layout = BuildSample(out _);

            foreach (MapEdge edge in layout.Edges.Where(e => e.Kind == MapEdgeKind.VlanAttachment))
            {
                foreach (VlanNode vlan in layout.Vlans.Where(v => v.VlanIndex != edge.OtherIndex))
                {
                    for (int i = 1; i < edge.Points.Count; i++)
                    {
                        Assert.That(Crosses(edge.Points[i - 1], edge.Points[i], vlan.Bounds), Is.False,
                            $"Attachment to VLAN {edge.OtherIndex} crosses VLAN {vlan.VlanIndex}.");
                    }
                }
            }
        }

        private static bool Crosses(MapPoint a, MapPoint b, MapRect box)
        {
            float left = Math.Min(a.X, b.X);
            float right = Math.Max(a.X, b.X);
            float top = Math.Min(a.Y, b.Y);
            float bottom = Math.Max(a.Y, b.Y);
            return left < box.Right && right > box.X && top < box.Bottom && bottom > box.Y;
        }

        [Test]
        public void Build_SampleModel_PutsTheSiteWithTheMostVpnLinksInTheMiddle()
        {
            NetworkMapLayout layout = BuildSample(out ItModel model);
            SiteNode paris = layout.Sites[model.SiteIds.IndexOf("paris")];
            SiteNode london = layout.Sites[model.SiteIds.IndexOf("london")];

            Assert.That(paris.IsHub, Is.True);
            Assert.That(london.IsHub, Is.False);
            Assert.That(london.Bounds.X, Is.EqualTo(paris.Bounds.Right + SiteGap));
        }

        [Test]
        public void Build_SampleModel_StacksTheHeadOfficeDevicesGatewayFirst()
        {
            NetworkMapLayout layout = BuildSample(out ItModel model);
            MapRect gateway = layout.Devices[model.Network.Devices.Single(d => d.Id == "par-vpn").Index].Bounds;
            MapRect firewall = layout.Devices[model.Network.Devices.Single(d => d.Id == "par-fw").Index].Bounds;

            Assert.That(firewall.X, Is.EqualTo(gateway.X));
            Assert.That(firewall.Y, Is.EqualTo(gateway.Bottom + DeviceBandGap));
        }

        [Test]
        public void Build_SampleModel_PlacesTheHeadOfficeDevicesAboveItsVlans()
        {
            NetworkMapLayout layout = BuildSample(out ItModel model);
            int paris = layout.Sites.Single(site => site.IsHub).SiteIndex;
            float vlansTop = layout.Vlans.Where(v => model.Vlans[v.VlanIndex].SiteIndex == paris).Min(v => v.Bounds.Y);

            foreach (DeviceNode device in layout.Devices.Where(d => model.Network.Devices[d.DeviceIndex].SiteIndex == paris))
            {
                Assert.That(device.Bounds.Bottom + DeviceBandGap, Is.LessThanOrEqualTo(vlansTop));
            }
        }

        [Test]
        public void Build_SampleModel_LeavesACorridorBetweenTheHeadOfficeVlanColumns()
        {
            NetworkMapLayout layout = BuildSample(out ItModel model);
            MapRect users = layout.Vlans[model.VlanIds.IndexOf("par-users")].Bounds;
            MapRect servers = layout.Vlans[model.VlanIds.IndexOf("par-servers")].Bounds;

            Assert.That(servers.X, Is.EqualTo(users.Right + Corridor));
        }

        [Test]
        public void Build_SampleModel_DrawsServersAsTilesUnderTheWorkstationCards()
        {
            NetworkMapLayout layout = BuildSample(out _);

            foreach (HostBlock block in layout.HostBlocks)
            {
                bool card = block.Kind == HostBlockKind.WorkstationGroup;
                Assert.That(block.Bounds.Width, Is.EqualTo(card ? BlockWidth : TileWidth));
                Assert.That(block.Bounds.Height, Is.EqualTo(card ? BlockHeight : TileHeight));
            }
        }

        [Test]
        public void Build_OneTilePerRow_StacksTheServersOfAVlan()
        {
            NetworkMapLayout layout = BuildSample(out ItModel model, tileColumns: 1);
            int servers = model.VlanIds.IndexOf("par-servers");
            List<MapRect> tiles = layout.HostBlocks.Where(b => b.VlanIndex == servers).Select(b => b.Bounds).ToList();

            Assert.That(tiles, Has.Count.EqualTo(2));
            Assert.That(tiles[1].X, Is.EqualTo(tiles[0].X));
            Assert.That(tiles[1].Y, Is.EqualTo(tiles[0].Bottom + Gap));
        }

        [Test]
        public void Build_TwoTilesPerRow_LinesTheServersUp()
        {
            NetworkMapLayout layout = BuildSample(out ItModel model);
            int servers = model.VlanIds.IndexOf("par-servers");
            List<MapRect> tiles = layout.HostBlocks.Where(b => b.VlanIndex == servers).Select(b => b.Bounds).ToList();

            Assert.That(tiles[1].Y, Is.EqualTo(tiles[0].Y));
            Assert.That(tiles[1].X, Is.EqualTo(tiles[0].Right + Gap));
        }
        [Test]
        public void Build_SampleModel_BoundsHoldEverySite()
        {
            NetworkMapLayout layout = BuildSample(out _);

            Assert.That(layout.Sites.Select(site => site.Bounds), Has.All.Matches<MapRect>(layout.Bounds.Contains));
        }

        [Test]
        public void Build_SameModelTwice_GivesTheSameLayout()
        {
            NetworkMapLayout first = BuildSample(out _);
            NetworkMapLayout second = BuildSample(out _);

            Assert.That(second.Bounds, Is.EqualTo(first.Bounds));
            Assert.That(second.HostBlocks.Select(b => b.Bounds), Is.EqualTo(first.HostBlocks.Select(b => b.Bounds)));
            Assert.That(second.Edges.Select(e => (e.From, e.To)), Is.EqualTo(first.Edges.Select(e => (e.From, e.To))));
        }

        [Test]
        public void Settings_ZeroDeviceWidth_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new NetworkMapLayoutSettings(
                0f, DeviceHeight, BlockWidth, BlockHeight, TileWidth, TileHeight, Header, Padding, Gap, DeviceBandGap,
                Corridor, SiteGap, VlanColumns, BlockColumns, TileColumns));
        }

        [Test]
        public void Settings_NoColumn_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Settings(tileColumns: 0));
        }
    }
}
