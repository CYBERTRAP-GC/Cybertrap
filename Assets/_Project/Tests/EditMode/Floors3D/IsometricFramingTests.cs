using Cybertrap.Screens.Floors3D;
using NUnit.Framework;
using UnityEngine;

namespace Cybertrap.Tests.EditMode.Floors3D
{
    public sealed class IsometricFramingTests
    {
        private const float Pitch = 30f;
        private const float Aspect = 16f / 9f;
        private const float Tolerance = 1e-4f;
        private static readonly Vector3 Room = new Vector3(24f, 3f, 18f);

        [TestCase(45f, true, true, false, false)]
        [TestCase(135f, false, true, true, false)]
        [TestCase(225f, false, false, true, true)]
        [TestCase(315f, true, false, false, true)]
        [TestCase(-315f, true, true, false, false)]
        public void IsFarSide_EachQuarterTurn_KeepsTwoWalls(float yaw, bool north, bool east, bool south, bool west)
        {
            Assert.That(IsometricFraming.IsFarSide(Vector3.forward, yaw), Is.EqualTo(north), "north");
            Assert.That(IsometricFraming.IsFarSide(Vector3.right, yaw), Is.EqualTo(east), "east");
            Assert.That(IsometricFraming.IsFarSide(Vector3.back, yaw), Is.EqualTo(south), "south");
            Assert.That(IsometricFraming.IsFarSide(Vector3.left, yaw), Is.EqualTo(west), "west");
        }

        [TestCase(45f, Aspect)]
        [TestCase(135f, Aspect)]
        [TestCase(225f, 1f)]
        public void FitHalfHeight_WithoutMargin_HoldsEveryCornerAndTouchesTheEdge(float yaw, float aspect)
        {
            var size = IsometricFraming.FitHalfHeight(Room, Pitch, yaw, aspect, 0f);

            var inverse = Quaternion.Inverse(Quaternion.Euler(Pitch, yaw, 0f));
            var widest = 0f;
            for (var corner = 0; corner < 8; corner++)
            {
                var sign = new Vector3((corner & 1) * 2 - 1, (corner >> 1 & 1) * 2 - 1, (corner >> 2 & 1) * 2 - 1);
                var seen = inverse * Vector3.Scale(Room * 0.5f, sign);
                widest = Mathf.Max(widest, Mathf.Abs(seen.y) / size, Mathf.Abs(seen.x) / (size * aspect));
            }

            Assert.That(widest, Is.EqualTo(1f).Within(Tolerance));
        }

        [Test]
        public void Zoomed_PastTheEnds_Stops()
        {
            Assert.That(IsometricFraming.Zoomed(10f, 1f, 2f, 2f, 12f), Is.EqualTo(5f));
            Assert.That(IsometricFraming.Zoomed(10f, -1f, 2f, 2f, 12f), Is.EqualTo(12f));
            Assert.That(IsometricFraming.Zoomed(3f, 2f, 2f, 2f, 12f), Is.EqualTo(2f));
        }

        [Test]
        public void ZoomAbout_KeepsThePivotAtTheSamePlaceOnScreen()
        {
            var focus = new Vector3(2f, 1f, -3f);
            var pivot = new Vector3(8f, 1f, 4f);

            var moved = IsometricFraming.ZoomAbout(focus, pivot, 10f, 5f);

            // Twice closer: the pivot is half as far from the focus.
            Assert.That((pivot - moved).magnitude, Is.EqualTo((pivot - focus).magnitude / 2f).Within(Tolerance));
        }

        [TestCase(45f)]
        [TestCase(135f)]
        [TestCase(315f)]
        public void Panned_FloorFollowsThePointer(float yaw)
        {
            const float unitsPerPixel = 0.02f;
            var pixels = new Vector2(120f, -80f);

            var focus = IsometricFraming.Panned(Vector3.zero, pixels, unitsPerPixel, Pitch, yaw);

            // The point that was at the center is now seen where the pointer dragged it.
            var seen = Quaternion.Inverse(Quaternion.Euler(Pitch, yaw, 0f)) * -focus;
            Assert.That(seen.x / unitsPerPixel, Is.EqualTo(pixels.x).Within(Tolerance * 100f));
            Assert.That(seen.y / unitsPerPixel, Is.EqualTo(pixels.y).Within(Tolerance * 100f));
            Assert.That(focus.y, Is.Zero);
        }

        [Test]
        public void Inside_FocusOutOfTheRoom_StaysAtItsEdge()
        {
            var focus = IsometricFraming.Inside(new Vector3(40f, 1.5f, -40f), Vector3.zero, Room);

            Assert.That(focus, Is.EqualTo(new Vector3(12f, 1.5f, -9f)));
        }
    }
}
