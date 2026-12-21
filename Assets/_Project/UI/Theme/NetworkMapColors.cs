using System;
using UnityEngine;

namespace Cybertrap.UI.Theme
{
    /// <summary>Colours of the Network screen (mock-up 18). Device kinds also differ by shape, never by colour alone.</summary>
    [Serializable]
    public sealed class NetworkMapColors
    {
        [SerializeField] private Color _background;
        [SerializeField] private Color _siteFill;
        [SerializeField] private Color _siteBorder;
        [SerializeField] private Color _siteTitle;
        [SerializeField] private Color _vlanFill;
        [SerializeField] private Color _vlanBorder;
        [SerializeField] private Color _vlanTitle;
        [SerializeField] private Color _deviceFill;
        [SerializeField] private Color _deviceBorder;
        [SerializeField] private Color _deviceShape;
        [SerializeField] private Color _hostBlockFill;
        [SerializeField] private Color _hostBlockBorder;
        [SerializeField] private Color _text;
        [SerializeField] private Color _secondaryText;
        [SerializeField] private Color _lanLink;
        [SerializeField] private Color _vpnLink;
        [SerializeField] private Color _vlanAttachment;
        [SerializeField] private Color _hudBackground;

        public Color Background => _background;
        public Color SiteFill => _siteFill;
        public Color SiteBorder => _siteBorder;
        public Color SiteTitle => _siteTitle;
        public Color VlanFill => _vlanFill;
        public Color VlanBorder => _vlanBorder;
        public Color VlanTitle => _vlanTitle;
        public Color DeviceFill => _deviceFill;
        public Color DeviceBorder => _deviceBorder;
        public Color DeviceShape => _deviceShape;
        public Color HostBlockFill => _hostBlockFill;
        public Color HostBlockBorder => _hostBlockBorder;
        public Color Text => _text;
        public Color SecondaryText => _secondaryText;
        public Color LanLink => _lanLink;
        public Color VpnLink => _vpnLink;
        public Color VlanAttachment => _vlanAttachment;
        public Color HudBackground => _hudBackground;
    }
}
