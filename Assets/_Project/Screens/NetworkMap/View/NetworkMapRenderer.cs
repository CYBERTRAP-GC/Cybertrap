using Cybertrap.Core.Model;
using Cybertrap.Screens.NetworkMap.Layout;
using Cybertrap.Screens.NetworkMap.Labels;
using Cybertrap.UI.Theme;
using UnityEngine;

namespace Cybertrap.Screens.NetworkMap.View
{
    /// <summary>Turns a computed layout into drawn objects, in the layers of <see cref="DetailLayers"/>.</summary>
    internal sealed class NetworkMapRenderer
    {
        private readonly ItModel _model;
        private readonly NetworkMapLabels _labels;
        private readonly NetworkMapColors _colors;
        private readonly NetworkMapSizes _sizes;
        private readonly MapPainter _painter;
        private readonly DetailLayers _layers;

        public NetworkMapRenderer(
            ItModel model, NetworkMapLabels labels, NetworkMapTheme theme, MapPainter painter, DetailLayers layers)
        {
            _model = model;
            _labels = labels;
            _colors = theme.NetworkMapColors;
            _sizes = theme.NetworkMapSizes;
            _painter = painter;
            _layers = layers;
        }

        public void Draw(NetworkMapLayout layout)
        {
            foreach (SiteNode site in layout.Sites)
            {
                DrawSite(site);
            }

            foreach (VlanNode vlan in layout.Vlans)
            {
                DrawVlan(vlan, layout.Sites[_model.Vlans[vlan.VlanIndex].SiteIndex].IsHub);
            }

            foreach (MapEdge edge in layout.Edges)
            {
                DrawEdge(edge);
            }

            foreach (DeviceNode device in layout.Devices)
            {
                DrawDevice(device);
            }

            foreach (HostBlock block in layout.HostBlocks)
            {
                DrawHostBlock(block);
            }
        }

        private Vector3 Inset(MapRect rect)
        {
            return MapCoordinates.TopLeft(rect) + new Vector3(_sizes.TextInset, -_sizes.TextInset, 0f);
        }

        private void DrawSite(SiteNode site)
        {
            _painter.Box(_layers.Always, site.Bounds, _colors.SiteFill, _colors.SiteBorder, NetworkMapConstants.SiteOrder);
            _painter.Text(_layers.Always, _labels.SiteTitle(site.SiteIndex), Inset(site.Bounds), _sizes.SiteTitleSize,
                _colors.SiteTitle, TextAnchor.UpperLeft);
            _painter.Text(_layers.GroupOnly, _labels.SiteSummary(site.SiteIndex), MapCoordinates.ToWorld(site.Bounds.Center),
                _sizes.TitleSize, _colors.SecondaryText, TextAnchor.MiddleCenter);
        }

        // The head office shows its VLAN boxes from the equipment level; a branch site only at the VLAN level.
        private void DrawVlan(VlanNode vlan, bool isHub)
        {
            Transform layer = isHub ? _layers.Equipment : _layers.VlanDetail;
            _painter.Box(layer, vlan.Bounds, _colors.VlanFill, _colors.VlanBorder, NetworkMapConstants.VlanOrder);
            Vector3 title = Inset(vlan.Bounds);
            _painter.Text(layer, _labels.VlanTitle(vlan.VlanIndex), title, _sizes.TitleSize,
                _colors.VlanTitle, TextAnchor.UpperLeft);
            Vector3 subnet = new Vector3(vlan.Bounds.Right - _sizes.TextInset, title.y, 0f);
            _painter.Text(_layers.VlanDetail, _labels.VlanSubnet(vlan.VlanIndex), subnet, _sizes.LabelSize,
                _colors.SecondaryText, TextAnchor.UpperRight);
        }

        private void DrawEdge(MapEdge edge)
        {
            for (int i = 1; i < edge.Points.Count; i++)
            {
                DrawSegment(edge.Kind, MapCoordinates.ToWorld(edge.Points[i - 1]), MapCoordinates.ToWorld(edge.Points[i]));
            }
        }

        private void DrawSegment(MapEdgeKind kind, Vector3 from, Vector3 to)
        {
            switch (kind)
            {
                case MapEdgeKind.Vpn:
                    _painter.DashedLine(_layers.Always, from, to, _sizes.LinkWidth, _colors.VpnLink, NetworkMapConstants.LinkOrder);
                    break;
                case MapEdgeKind.Lan:
                    _painter.Line(_layers.Equipment, from, to, _sizes.LinkWidth, _colors.LanLink, NetworkMapConstants.LinkOrder);
                    break;
                default:
                    _painter.Line(_layers.Equipment, from, to, _sizes.AttachmentWidth, _colors.VlanAttachment,
                        NetworkMapConstants.AttachmentOrder);
                    break;
            }
        }

        // Kind is told by shape and by its written name: circle router, square firewall, diamond gateway.
        private void DrawDevice(DeviceNode device)
        {
            _painter.Box(_layers.Equipment, device.Bounds, _colors.DeviceFill, _colors.DeviceBorder, NetworkMapConstants.NodeOrder);
            DeviceKind kind = _model.Network.Devices[device.DeviceIndex].Kind;
            Vector3 center = MapCoordinates.ToWorld(device.Bounds.Center);
            float angle = kind == DeviceKind.VpnGateway ? NetworkMapConstants.DiamondAngleDegrees : 0f;
            _painter.Shape(_layers.Equipment, kind == DeviceKind.Router, center, _sizes.DeviceShapeSize, angle,
                _colors.DeviceShape, NetworkMapConstants.NodeOrder + 1);

            Vector3 below = MapCoordinates.ToWorld(device.Bounds.BottomCenter);
            _painter.Text(_layers.Equipment, _labels.DeviceName(device.DeviceIndex), Inset(device.Bounds),
                _sizes.LabelSize, _colors.Text, TextAnchor.UpperLeft);
            _painter.Text(_layers.Equipment, _labels.DeviceKind(device.DeviceIndex), below, _sizes.LabelSize,
                _colors.SecondaryText, TextAnchor.UpperCenter);
        }

        private void DrawHostBlock(HostBlock block)
        {
            _painter.Box(_layers.Equipment, block.Bounds, _colors.HostBlockFill, _colors.HostBlockBorder,
                NetworkMapConstants.NodeOrder);
            if (block.Kind == HostBlockKind.WorkstationGroup)
            {
                DrawCardText(block);
            }
            else
            {
                DrawTileText(block);
            }
        }

        // A workstation group card: the desk and its number of workstations, inside the card.
        private void DrawCardText(HostBlock block)
        {
            Vector3 title = Inset(block.Bounds);
            _painter.Text(_layers.Equipment, _labels.HostBlockTitle(block), title, _sizes.TitleSize, _colors.Text,
                TextAnchor.UpperLeft);
            Vector3 detail = title + new Vector3(0f, -_sizes.TitleSize - _sizes.TextInset, 0f);
            _painter.Text(_layers.Equipment, _labels.HostBlockDetail(block), detail, _sizes.LabelSize,
                _colors.SecondaryText, TextAnchor.UpperLeft);
        }

        // A server tile: its name under the tile, like a device, and its role inside at the VLAN level.
        private void DrawTileText(HostBlock block)
        {
            _painter.Text(_layers.Equipment, _labels.HostBlockTitle(block),
                MapCoordinates.ToWorld(block.Bounds.BottomCenter), _sizes.LabelSize, _colors.Text, TextAnchor.UpperCenter);
            _painter.Text(_layers.VlanDetail, _labels.HostBlockDetail(block),
                MapCoordinates.ToWorld(block.Bounds.Center), _sizes.LabelSize, _colors.SecondaryText,
                TextAnchor.MiddleCenter);
        }
    }
}
