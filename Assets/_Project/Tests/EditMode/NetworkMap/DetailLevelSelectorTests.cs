using System;
using Cybertrap.Screens.NetworkMap.Navigation;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.NetworkMap
{
    public sealed class DetailLevelSelectorTests
    {
        private const float EquipmentRatio = 0.6f;
        private const float VlanRatio = 0.25f;

        private static readonly DetailLevelSelector Selector = new DetailLevelSelector(EquipmentRatio, VlanRatio);

        [TestCase(1f, DetailLevel.Group)]
        [TestCase(EquipmentRatio, DetailLevel.Group)]
        [TestCase(0.5f, DetailLevel.Equipment)]
        [TestCase(VlanRatio, DetailLevel.Equipment)]
        [TestCase(0.1f, DetailLevel.Vlan)]
        public void Select_ZoomRatio_GivesTheLevel(float zoomRatio, DetailLevel expected)
        {
            Assert.That(Selector.Select(zoomRatio), Is.EqualTo(expected));
        }

        // The view compares levels (level >= Equipment), so their order is part of the contract.
        [Test]
        public void DetailLevel_Values_GoFromLeastToMostDetail()
        {
            Assert.That(Enum.GetValues(typeof(DetailLevel)),
                Is.EqualTo(new[] { DetailLevel.Group, DetailLevel.Equipment, DetailLevel.Vlan }));
            Assert.That(DetailLevel.Group, Is.LessThan(DetailLevel.Equipment));
            Assert.That(DetailLevel.Equipment, Is.LessThan(DetailLevel.Vlan));
        }

        [Test]
        public void Constructor_VlanRatioAboveEquipmentRatio_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new DetailLevelSelector(VlanRatio, EquipmentRatio));
        }
    }
}
