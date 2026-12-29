using System.Collections.Generic;
using UnityEngine;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>Where a label can hang under one of several points without covering anything else.</summary>
    public static class LabelPlacement
    {
        /// <summary>The area of a label of this size, centred under its anchor.</summary>
        public static Rect Under(Vector2 anchor, Vector2 size) =>
            new Rect(anchor.x - size.x / 2f, anchor.y, size.x, size.y);

        /// <returns>The first anchor where the label covers no obstacle, else the first one.</returns>
        public static Vector2 Choose(IReadOnlyList<Vector2> anchors, Vector2 size, IReadOnlyList<Rect> obstacles)
        {
            // By index: this runs at each frame, and foreach over an interface allocates.
            for (var i = 0; i < anchors.Count; i++)
            {
                if (IsFree(Under(anchors[i], size), obstacles))
                {
                    return anchors[i];
                }
            }

            return anchors[0];
        }

        private static bool IsFree(Rect area, IReadOnlyList<Rect> obstacles)
        {
            for (var i = 0; i < obstacles.Count; i++)
            {
                if (area.Overlaps(obstacles[i]))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
