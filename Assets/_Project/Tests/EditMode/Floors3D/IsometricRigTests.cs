using Cybertrap.UI.Theme;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Cybertrap.Tests.EditMode.Floors3D
{
    public sealed class IsometricRigTests
    {
        private const float Tolerance = 1e-3f;
        private const float LongEnough = 60f;

        private static FloorCameraStyle Style =>
            AssetDatabase.LoadAssetAtPath<UITheme>(DataFiles.ThemeAssetPath).Floors.Camera;

        [Test]
        public void Show_FramesTheWholeFloorOnItsCenter()
        {
            using var room = new FloorRoom();

            room.Rig.Show(room.Site);

            Assert.That(room.Rig.IsWholeFloor, Is.True);
            Vector3 center = room.Camera.WorldToViewportPoint(room.Site.Center);
            Assert.That(center.x, Is.EqualTo(0.5f).Within(Tolerance));
            Assert.That(center.y, Is.EqualTo(0.5f).Within(Tolerance));
        }

        [Test]
        public void Turn_ComesToTheNextQuarter()
        {
            using var room = new FloorRoom();
            room.Rig.Show(room.Site);

            room.Rig.Turn(1);
            room.Rig.Advance(LongEnough);

            Assert.That(room.Camera.transform.eulerAngles.y, Is.EqualTo(Style.BaseYaw + 90f).Within(Tolerance));
        }

        [Test]
        public void FocusOn_ComesDownToOneDesk()
        {
            using var room = new FloorRoom();
            room.Rig.Show(room.Site);

            room.Rig.FocusOn(new Vector3(5f, 0f, -4f));
            room.Rig.Advance(LongEnough);

            Assert.That(room.Camera.orthographicSize, Is.EqualTo(Style.DeskHalfHeight).Within(Tolerance));
            Assert.That(room.Rig.IsWholeFloor, Is.False);
        }

        [Test]
        public void Scroll_FarOutAgain_GoesBackToTheWholeFloor()
        {
            using var room = new FloorRoom();
            room.Rig.Show(room.Site);
            var whole = room.Camera.orthographicSize;
            var pointer = new Vector2(room.Camera.pixelWidth * 0.75f, room.Camera.pixelHeight * 0.5f);

            room.Rig.Scroll(1f, pointer);
            room.Rig.Advance(LongEnough);
            Assert.That(room.Camera.orthographicSize, Is.EqualTo(whole / Style.ZoomStep).Within(Tolerance));

            room.Rig.Scroll(-10f, pointer);
            room.Rig.Advance(LongEnough);
            Assert.That(room.Camera.orthographicSize, Is.EqualTo(whole).Within(Tolerance));
            Assert.That(room.Rig.IsWholeFloor, Is.True);
        }

        [Test]
        public void Pan_WholeFloorShown_DoesNothing()
        {
            using var room = new FloorRoom();
            room.Rig.Show(room.Site);
            var before = room.Camera.transform.position;

            room.Rig.Pan(new Vector2(200f, 100f));

            Assert.That(room.Camera.transform.position, Is.EqualTo(before));
        }

        [Test]
        public void Pan_ZoomedIn_MovesTheViewAtOnce()
        {
            using var room = new FloorRoom();
            room.Rig.Show(room.Site);
            room.Rig.FocusOn(Vector3.zero);
            room.Rig.Advance(LongEnough);
            var before = room.Camera.transform.position;

            room.Rig.Pan(new Vector2(200f, 0f));

            Assert.That(room.Camera.transform.position, Is.Not.EqualTo(before));
        }
    }
}
