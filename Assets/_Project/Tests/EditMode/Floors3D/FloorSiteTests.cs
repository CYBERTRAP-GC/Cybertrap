using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Floors3D
{
    public sealed class FloorSiteTests
    {
        [TestCase(45f, true, true, false, false)]
        [TestCase(225f, false, false, true, true)]
        public void Face_RaisesTheWallsBehindTheFloor(float yaw, bool north, bool east, bool south, bool west)
        {
            using var room = new FloorRoom();

            room.Site.Face(yaw);

            var far = new[] { north, east, south, west };
            for (var i = 0; i < far.Length; i++)
            {
                Assert.That(room.Sides[i].Walls.activeSelf, Is.EqualTo(far[i]), "wall " + i);
                Assert.That(room.Sides[i].Curbs.activeSelf, Is.EqualTo(!far[i]), "curb " + i);
            }
        }

        [TestCase(45f, true)]
        [TestCase(135f, false)]
        public void Face_RaisesACornerOnlyWhenBothItsWallsStand(float yaw, bool raised)
        {
            using var room = new FloorRoom();

            room.Site.Face(yaw);

            Assert.That(room.Corner.Wall.activeSelf, Is.EqualTo(raised));
            Assert.That(room.Corner.Curb.activeSelf, Is.EqualTo(!raised));
        }
    }
}
