using Cybertrap.Screens.Floors3D;
using NUnit.Framework;
using UnityEngine;

namespace Cybertrap.Tests.EditMode.Floors3D
{
    public sealed class DeskPickerTests
    {
        private static readonly Bounds[] Desks =
        {
            new Bounds(new Vector3(0f, 0.6f, 0f), new Vector3(2f, 1.2f, 1.7f)),
            new Bounds(new Vector3(0f, 0.6f, 3f), new Vector3(2f, 1.2f, 1.7f)),
        };

        [Test]
        public void Pick_RayDownOnADesk_ReturnsItsIndex()
        {
            var ray = new Ray(new Vector3(0f, 10f, 3f), Vector3.down);

            Assert.That(DeskPicker.Pick(ray, Desks), Is.EqualTo(1));
        }

        [Test]
        public void Pick_RayThroughTwoDesks_ReturnsTheNearest()
        {
            var ray = new Ray(new Vector3(0f, 0.6f, 10f), Vector3.back);

            Assert.That(DeskPicker.Pick(ray, Desks), Is.EqualTo(1));
        }

        [Test]
        public void Pick_RayBesideEveryDesk_ReturnsNone()
        {
            var ray = new Ray(new Vector3(5f, 10f, 0f), Vector3.down);

            Assert.That(DeskPicker.Pick(ray, Desks), Is.EqualTo(DeskPicker.None));
        }
    }
}
