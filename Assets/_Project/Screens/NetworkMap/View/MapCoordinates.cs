using Cybertrap.Screens.NetworkMap.Layout;
using UnityEngine;

namespace Cybertrap.Screens.NetworkMap.View
{
    /// <summary>The map space grows downwards like a page, the world grows upwards: Y is flipped, units are kept.</summary>
    internal static class MapCoordinates
    {
        public static Vector3 ToWorld(MapPoint point)
        {
            return new Vector3(point.X, -point.Y, 0f);
        }

        public static Vector3 TopLeft(MapRect rect)
        {
            return new Vector3(rect.X, -rect.Y, 0f);
        }
    }
}
