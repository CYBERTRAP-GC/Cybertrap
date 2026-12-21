using System;
using UnityEngine;

namespace Cybertrap.UI.Theme
{
    /// <summary>Sizes of the Network screen, in world units (the map is drawn one map unit to one world unit).</summary>
    [Serializable]
    public sealed class NetworkMapSizes
    {
        [Header("Boxes")]
        [SerializeField] private float _deviceWidth;
        [SerializeField] private float _deviceHeight;
        [SerializeField] private float _deviceShapeSize;
        [SerializeField] private float _hostBlockWidth;
        [SerializeField] private float _hostBlockHeight;
        [SerializeField] private float _serverTileWidth;
        [SerializeField] private float _serverTileHeight;
        [SerializeField] private float _headerHeight;
        [SerializeField] private float _padding;
        [SerializeField] private float _gap;
        [SerializeField] private float _deviceBandGap;
        [Tooltip("Width of the corridor between the VLAN columns of the head office, where the trunk line runs.")]
        [SerializeField] private float _corridorWidth;
        [SerializeField] private float _siteGap;
        [SerializeField] private int _vlanColumns;
        [SerializeField] private int _hostBlockColumns;
        [SerializeField] private int _serverTileColumns;

        [Header("Lines")]
        [SerializeField] private float _borderWidth;
        [SerializeField] private float _linkWidth;
        [SerializeField] private float _attachmentWidth;
        [SerializeField] private float _vpnDashLength;
        [SerializeField] private float _vpnDashGap;

        [Header("Text")]
        [Tooltip("Size the font is rasterised at. Higher is sharper when zoomed in.")]
        [SerializeField] private int _fontRasterSize;
        [SerializeField] private float _siteTitleSize;
        [SerializeField] private float _titleSize;
        [SerializeField] private float _labelSize;
        [SerializeField] private float _textInset;
        [SerializeField] private int _hudFontSize;
        [SerializeField] private float _hudPadding;
        [Tooltip("Screen size the HUD sizes are given for. The HUD scales with the real screen.")]
        [SerializeField] private Vector2 _hudReferenceResolution;
        [Tooltip("0 follows the screen width, 1 its height.")]
        [Range(0f, 1f)]
        [SerializeField] private float _hudMatchWidthOrHeight;

        public float DeviceWidth => _deviceWidth;
        public float DeviceHeight => _deviceHeight;
        public float DeviceShapeSize => _deviceShapeSize;
        public float HostBlockWidth => _hostBlockWidth;
        public float HostBlockHeight => _hostBlockHeight;
        public float ServerTileWidth => _serverTileWidth;
        public float ServerTileHeight => _serverTileHeight;
        public float HeaderHeight => _headerHeight;
        public float Padding => _padding;
        public float Gap => _gap;
        public float DeviceBandGap => _deviceBandGap;
        public float CorridorWidth => _corridorWidth;
        public float SiteGap => _siteGap;
        public int VlanColumns => _vlanColumns;
        public int HostBlockColumns => _hostBlockColumns;
        public int ServerTileColumns => _serverTileColumns;
        public float BorderWidth => _borderWidth;
        public float LinkWidth => _linkWidth;
        public float AttachmentWidth => _attachmentWidth;
        public float VpnDashLength => _vpnDashLength;
        public float VpnDashGap => _vpnDashGap;
        public int FontRasterSize => _fontRasterSize;
        public float SiteTitleSize => _siteTitleSize;
        public float TitleSize => _titleSize;
        public float LabelSize => _labelSize;
        public float TextInset => _textInset;
        public int HudFontSize => _hudFontSize;
        public float HudPadding => _hudPadding;
        public Vector2 HudReferenceResolution => _hudReferenceResolution;
        public float HudMatchWidthOrHeight => _hudMatchWidthOrHeight;
    }
}
