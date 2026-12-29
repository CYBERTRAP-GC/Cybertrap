namespace Cybertrap.Screens.Floors3D
{
    /// <summary>Technical values and text keys of the floors screen.</summary>
    public static class FloorsConstants
    {
        /// <summary>A press that moves less than this, in pixels, is a click and not a drag.</summary>
        public const float ClickSlopPixels = 6f;

        /// <summary>The name of a zone is this prefix followed by the desk id of the IT model.</summary>
        public const string ZoneKeyPrefix = "zone.";

        public const string StationNameKey = "floors.station";
        public const string RackNameKey = "floors.rack";
        public const string TurnLeftKey = "floors.turn_left";
        public const string TurnRightKey = "floors.turn_right";
        public const string WholeFloorKey = "floors.whole_floor";
        public const string HelpKey = "floors.help";
    }
}
