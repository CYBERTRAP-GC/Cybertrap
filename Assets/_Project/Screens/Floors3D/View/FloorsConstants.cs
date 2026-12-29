namespace Cybertrap.Screens.Floors3D
{
    /// <summary>Technical values and text keys of the floors screen.</summary>
    public static class FloorsConstants
    {
        /// <summary>A press that moves less than this, in pixels, is a click and not a drag.</summary>
        public const float ClickSlopPixels = 6f;

        /// <summary>Between the parts of the line that describes the selected desk.</summary>
        public const string NameSeparator = " · ";

        /// <summary>The name of a zone is this prefix followed by the desk id of the IT model.</summary>
        public const string ZoneKeyPrefix = "zone.";

        public const string StateKeyPrefix = "host.state.";
        public const string StationNameKey = "floors.station";
        public const string StationHostsKey = "floors.station_hosts";
        public const string RackNameKey = "floors.rack";
        public const string StateCountKey = "floors.state_count";
        public const string ZoneWorkstationKey = "floors.zone_workstations_one";
        public const string ZoneWorkstationsKey = "floors.zone_workstations_many";
        public const string ZoneServerKey = "floors.zone_servers_one";
        public const string ZoneServersKey = "floors.zone_servers_many";
        public const string TurnLeftKey = "floors.turn_left";
        public const string TurnRightKey = "floors.turn_right";
        public const string WholeFloorKey = "floors.whole_floor";
        public const string HelpKey = "floors.help";
    }
}
