using System;

namespace Cybertrap.Screens.NetworkMap.Layout
{
    /// <summary>
    /// Sizes and spacing used to lay out the map, in map units. They are visual values: the screen
    /// reads them from the theme, never from constants of its own.
    /// </summary>
    public sealed class NetworkMapLayoutSettings
    {
        public NetworkMapLayoutSettings(
            float deviceWidth, float deviceHeight, float hostBlockWidth, float hostBlockHeight,
            float serverTileWidth, float serverTileHeight, float headerHeight, float padding, float gap,
            float deviceBandGap, float corridorWidth, float siteGap, int vlanColumns, int hostBlockColumns,
            int serverTileColumns)
        {
            DeviceWidth = Positive(deviceWidth, nameof(deviceWidth));
            DeviceHeight = Positive(deviceHeight, nameof(deviceHeight));
            HostBlockWidth = Positive(hostBlockWidth, nameof(hostBlockWidth));
            HostBlockHeight = Positive(hostBlockHeight, nameof(hostBlockHeight));
            ServerTileWidth = Positive(serverTileWidth, nameof(serverTileWidth));
            ServerTileHeight = Positive(serverTileHeight, nameof(serverTileHeight));
            HeaderHeight = NotNegative(headerHeight, nameof(headerHeight));
            Padding = NotNegative(padding, nameof(padding));
            Gap = NotNegative(gap, nameof(gap));
            DeviceBandGap = NotNegative(deviceBandGap, nameof(deviceBandGap));
            CorridorWidth = NotNegative(corridorWidth, nameof(corridorWidth));
            SiteGap = NotNegative(siteGap, nameof(siteGap));
            VlanColumns = AtLeastOne(vlanColumns, nameof(vlanColumns));
            HostBlockColumns = AtLeastOne(hostBlockColumns, nameof(hostBlockColumns));
            ServerTileColumns = AtLeastOne(serverTileColumns, nameof(serverTileColumns));
        }

        public float DeviceWidth { get; }
        public float DeviceHeight { get; }
        public float HostBlockWidth { get; }
        public float HostBlockHeight { get; }

        /// <summary>Size of the tile of a single host (a server), smaller than a workstation group card.</summary>
        public float ServerTileWidth { get; }

        public float ServerTileHeight { get; }

        /// <summary>Height of the title band at the top of a site or a VLAN box.</summary>
        public float HeaderHeight { get; }

        /// <summary>Space between the border of a box and its content.</summary>
        public float Padding { get; }

        /// <summary>Space between two items inside a box.</summary>
        public float Gap { get; }

        /// <summary>Space between stacked devices, and between the devices of a site and its VLANs.</summary>
        public float DeviceBandGap { get; }

        /// <summary>Width of the corridor between the VLAN columns of the head office, where the trunk line runs.</summary>
        public float CorridorWidth { get; }

        /// <summary>Space between two sites.</summary>
        public float SiteGap { get; }

        /// <summary>Most VLAN boxes on one row of a site.</summary>
        public int VlanColumns { get; }

        /// <summary>Most workstation group cards on one row of a VLAN.</summary>
        public int HostBlockColumns { get; }

        /// <summary>Most server tiles on one row of a VLAN.</summary>
        public int ServerTileColumns { get; }

        private static float Positive(float value, string name)
        {
            if (!(value > 0f))
            {
                throw new ArgumentOutOfRangeException(name, value, "Must be greater than zero.");
            }

            return value;
        }

        private static float NotNegative(float value, string name)
        {
            if (!(value >= 0f))
            {
                throw new ArgumentOutOfRangeException(name, value, "Must be zero or more.");
            }

            return value;
        }

        private static int AtLeastOne(int value, string name)
        {
            if (value < 1)
            {
                throw new ArgumentOutOfRangeException(name, value, "Must be one or more.");
            }

            return value;
        }
    }
}
