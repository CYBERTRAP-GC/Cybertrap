using System.Collections.Generic;
using UnityEngine;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>Picks a desk without colliders on the models (ASSET_PIPELINE).</summary>
    public static class DeskPicker
    {
        public const int None = -1;

        /// <summary>Index of the nearest footprint crossed by the ray, or None.</summary>
        public static int Pick(Ray ray, IReadOnlyList<Bounds> footprints)
        {
            var picked = None;
            var nearest = float.PositiveInfinity;
            for (var i = 0; i < footprints.Count; i++)
            {
                if (footprints[i].IntersectRay(ray, out var distance) && distance < nearest)
                {
                    picked = i;
                    nearest = distance;
                }
            }

            return picked;
        }
    }
}
