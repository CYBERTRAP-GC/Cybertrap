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
                DrawVlan(vlan);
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
                _sizes.SiteTitleSize, _colors.SecondaryText, TextAnchor.MiddleCenter);
        }

        private void DrawVlan(VlanNode vlan)
        {
            _painter.Box(_layers.Equipment, vlan.Bounds, _colors.VlanFill, _colors.VlanBorder, NetworkMapConstants.VlanOrder);
            Vector3 title = Inset(vlan.Bounds);
            _painter.Text(_layers.Equipment, _labels.VlanTitle(vlan.VlanIndex), title, _sizes.TitleSize,
                _colors.VlanTitle, TextAnchor.UpperLeft);
            Vector3 subnet = new Vector3(vlan.Bounds.Right - _sizes.TextInset, title.y, 0f);
            _painter.Text(_layers.VlanDetail, _labels.VlanSubnet(vlan.VlanIndex), subnet, _sizes.LabelSize,
                _colors.SecondaryText, TextAnchor.UpperRight);
        }

        private void DrawEdge(MapEdge edge)
        {
            Vector3 from = MapCoordinates.ToWorld(edge.From);
            Vector3 to = MapCoordinates.ToWorld(edge.To);
            switch (edge.Kind)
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
            _painter.Box(_layers.VlanDetail, block.Bounds, _colors.HostBlockFill, _colors.HostBlockBorder,
                NetworkMapConstants.NodeOrder);
            Vector3 title = Inset(block.Bounds);
            _painter.Text(_layers.VlanDetail, _labels.HostBlockTitle(block), title, _sizes.TitleSize, _colors.Text,
                TextAnchor.UpperLeft);
            Vector3 detail = title + new Vector3(0f, -_sizes.TitleSize - _sizes.TextInset, 0f);
            _painter.Text(_layers.VlanDetail, _labels.HostBlockDetail(block), detail, _sizes.LabelSize,
                _colors.SecondaryText, TextAnchor.UpperLeft);
        }
    }
}
