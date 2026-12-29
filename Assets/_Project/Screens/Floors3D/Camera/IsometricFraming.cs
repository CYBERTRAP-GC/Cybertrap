using UnityEngine;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>The math of the orthographic isometric camera, apart from any scene.</summary>
    public static class IsometricFraming
    {
        public const float QuarterTurn = 90f;

        /// <summary>
        /// A wall whose outward normal points away from the camera stands behind the floor and is drawn
        /// full height; the others would hide the desks and become curbs.
        /// </summary>
        public static bool IsFarSide(Vector3 outward, float yawDegrees)
        {
            var yaw = yawDegrees * Mathf.Deg2Rad;
            return outward.x * Mathf.Sin(yaw) + outward.z * Mathf.Cos(yaw) > 0f;
        }

        /// <summary>Orthographic size that shows a whole box centered on the focus, with a margin around.</summary>
        public static float FitHalfHeight(Vector3 boxSize, float pitchDegrees, float yawDegrees, float aspect,
            float margin)
        {
            var rotation = Quaternion.Euler(pitchDegrees, yawDegrees, 0f);
            var half = boxSize * 0.5f;
            var width = Extent(rotation * Vector3.right, half);
            var height = Extent(rotation * Vector3.up, half);
            return Mathf.Max(height, width / aspect) * (1f + margin);
        }

        /// <summary>Each notch forward divides the size by the step.</summary>
        public static float Zoomed(float size, float notches, float step, float min, float max) =>
            Mathf.Clamp(size * Mathf.Pow(step, -notches), min, max);

        /// <summary>New focus that keeps the pivot (the point under the cursor) where it is on screen.</summary>
        public static Vector3 ZoomAbout(Vector3 focus, Vector3 pivot, float oldSize, float newSize) =>
            pivot + (focus - pivot) * (newSize / oldSize);

        /// <summary>
        /// Focus after the view was dragged: the floor follows the pointer. Going up the screen covers more
        /// floor than going across, by the slant of the camera.
        /// </summary>
        public static Vector3 Panned(Vector3 focus, Vector2 pixels, float unitsPerPixel, float pitchDegrees,
            float yawDegrees)
        {
            var turn = Quaternion.Euler(0f, yawDegrees, 0f);
            var across = turn * Vector3.right * (pixels.x * unitsPerPixel);
            var away = turn * Vector3.forward * (pixels.y * unitsPerPixel / Mathf.Sin(pitchDegrees * Mathf.Deg2Rad));
            return focus - across - away;
        }

        /// <summary>Keeps the focus over the floor, so that the view never leaves it.</summary>
        public static Vector3 Inside(Vector3 focus, Vector3 center, Vector3 size) => new Vector3(
            Mathf.Clamp(focus.x, center.x - size.x / 2f, center.x + size.x / 2f),
            focus.y,
            Mathf.Clamp(focus.z, center.z - size.z / 2f, center.z + size.z / 2f));

        private static float Extent(Vector3 axis, Vector3 half) =>
            Mathf.Abs(axis.x) * half.x + Mathf.Abs(axis.y) * half.y + Mathf.Abs(axis.z) * half.z;
    }
}
