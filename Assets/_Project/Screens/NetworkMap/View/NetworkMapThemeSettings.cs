using Cybertrap.Screens.NetworkMap.Layout;
using Cybertrap.Screens.NetworkMap.Navigation;
using Cybertrap.UI.Theme;

namespace Cybertrap.Screens.NetworkMap.View
{
    /// <summary>Turns the Network screen section of the theme into the settings of the plain C# parts.</summary>
    public static class NetworkMapThemeSettings
    {
        public static NetworkMapLayoutSettings Layout(NetworkMapSizes sizes)
        {
            return new NetworkMapLayoutSettings(
                sizes.DeviceWidth, sizes.DeviceHeight, sizes.HostBlockWidth, sizes.HostBlockHeight, sizes.HeaderHeight,
                sizes.Padding, sizes.Gap, sizes.DeviceBandGap, sizes.SiteGap, sizes.VlanColumns, sizes.HostBlockColumns);
        }

        public static DetailLevelSelector DetailLevels(NetworkMapCameraStyle camera)
        {
            return new DetailLevelSelector(camera.EquipmentLevelZoomRatio, camera.VlanLevelZoomRatio);
        }
    }
}
