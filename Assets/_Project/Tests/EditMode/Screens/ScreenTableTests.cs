using System;
using System.Linq;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Screens;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Screens
{
    public sealed class ScreenTableTests
    {
        [Test]
        public void Screens_AnyOrder_AreSortedByKey()
        {
            var table = new ScreenTable(new[] { ScreenSample.CrisisCell(), ScreenSample.Floors(), ScreenSample.Soc() });

            Assert.That(table.Screens.Select(s => s.Key), Is.EqualTo(new[] { 1, 3, 4 }));
        }

        [Test]
        public void Table_SameKeyTwice_Throws()
        {
            ScreenDefinition other = ScreenSample.Screen("other", 1, 1, ActorRole.SocAnalyst);

            Assert.Throws<ArgumentException>(() => new ScreenTable(new[] { ScreenSample.Floors(), other }));
        }

        [Test]
        public void Table_SameIdTwice_Throws()
        {
            ScreenDefinition other = ScreenSample.Screen("floors", 2, 1, ActorRole.SocAnalyst);

            Assert.Throws<ArgumentException>(() => new ScreenTable(new[] { ScreenSample.Floors(), other }));
        }

        [TestCase(0, 1)]
        [TestCase(5, 1)]
        [TestCase(1, 0)]
        [TestCase(1, 6)]
        public void Table_KeyOrActOutOfRange_Throws(int key, int unlockAct)
        {
            ScreenDefinition screen = ScreenSample.Screen("floors", key, unlockAct, ActorRole.SystemsAdmin);

            Assert.Throws<ArgumentException>(() => new ScreenTable(new[] { screen }));
        }

        [Test]
        public void Screen_WithoutRole_Throws()
        {
            Assert.Throws<ArgumentException>(() => ScreenSample.Screen("floors", 1, 1));
        }

        [Test]
        public void Screen_LockableWithoutLockedText_Throws()
        {
            Assert.Throws<ArgumentException>(() => new ScreenDefinition(
                "crisis_cell", "Screen_CrisisCell", 4, new[] { ActorRole.CrisisLead }, 3, "screen.crisis_cell", null));
        }
    }
}
