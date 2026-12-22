using Cybertrap.UI.Theme;
using UnityEngine;

namespace Cybertrap.Screens.NetworkMap.View
{
    /// <summary>
    /// What each part of the Network screen is painted with, read from one state of the common palette
    /// (day or crisis). The screen holds no colour of its own (CONVENTIONS section 5), and the crisis
    /// shift is the palette that changes, not this mapping. The palette has a single text slot, so the
    /// secondary labels use it too; they differ from the main ones by size and position.
    /// </summary>
    public sealed class MapColors
    {
        public MapColors(PaletteSet palette)
        {
            Background = palette.Night;
            SiteFill = palette.Slate;
            SiteBorder = palette.Rule;
            SiteTitle = palette.AccentText;
            VlanFill = palette.Night;
            VlanBorder = palette.Rule;
            VlanTitle = palette.AccentText;
            DeviceFill = palette.Surface;
            DeviceBorder = palette.AccentText;
            DeviceShape = palette.Text;
            HostBlockFill = palette.Surface;
            HostBlockBorder = palette.Rule;
            Text = palette.Text;
            SecondaryText = palette.Text;
            LanLink = palette.Text;
            VpnLink = palette.AccentText;
            VlanAttachment = palette.Rule;
            HudBackground = palette.Slate;
        }

        public Color Background { get; }
        public Color SiteFill { get; }
        public Color SiteBorder { get; }
        public Color SiteTitle { get; }
        public Color VlanFill { get; }
        public Color VlanBorder { get; }
        public Color VlanTitle { get; }
        public Color DeviceFill { get; }
        public Color DeviceBorder { get; }
        public Color DeviceShape { get; }
        public Color HostBlockFill { get; }
        public Color HostBlockBorder { get; }
        public Color Text { get; }
        public Color SecondaryText { get; }
        public Color LanLink { get; }
        public Color VpnLink { get; }
        public Color VlanAttachment { get; }
        public Color HudBackground { get; }
    }
}
