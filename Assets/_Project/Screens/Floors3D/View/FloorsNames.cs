using Cybertrap.Core.Text;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>Player names of the desks and racks, from the language tables.</summary>
    public static class FloorsNames
    {
        /// <summary>Gives every desk and rack of a site its name: its zone and its number in the zone.</summary>
        public static void Name(FloorSite site, TextTable texts)
        {
            foreach (var zone in site.Zones)
            {
                var zoneName = texts.Get(FloorsConstants.ZoneKeyPrefix + zone.DeskId);
                for (var i = 0; i < zone.StationCount; i++)
                {
                    var station = site.View.Desk(zone.FirstStation + i);
                    var key = station.HasTile ? FloorsConstants.StationNameKey : FloorsConstants.RackNameKey;
                    station.SetName(texts.Format(key, zoneName, i + 1));
                }
            }
        }
    }
}
