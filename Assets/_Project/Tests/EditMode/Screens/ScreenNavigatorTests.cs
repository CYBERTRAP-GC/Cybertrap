using System.Collections.Generic;
using System.Linq;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Screens;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Screens
{
    public sealed class ScreenNavigatorTests
    {
        private ScreenSample.Acts _acts;
        private ScreenTable _table;
        private List<string> _changes;

        [SetUp]
        public void SetUp()
        {
            _acts = new ScreenSample.Acts();
            _table = new ScreenTable(new[] { ScreenSample.Floors(), ScreenSample.Soc(), ScreenSample.CrisisCell() });
            _changes = new List<string>();
        }

        [Test]
        public void Screens_Solo_AreAllOfThem()
        {
            ScreenNavigator navigator = NewNavigator(ActorRole.SocAnalyst, teamMode: false);

            Assert.That(Ids(navigator), Is.EqualTo(new[] { "floors", "soc", "crisis_cell" }));
            Assert.That(navigator.AllowsSwitching, Is.True);
        }

        [TestCase(ActorRole.SocAnalyst, "soc")]
        [TestCase(ActorRole.SystemsAdmin, "floors")]
        [TestCase(ActorRole.CrisisLead, "crisis_cell")]
        [TestCase(ActorRole.CommunicationLead, "crisis_cell")]
        public void Screens_TeamMode_IsTheScreenOfTheRole(ActorRole role, string expected)
        {
            ScreenNavigator navigator = NewNavigator(role, teamMode: true);

            Assert.That(Ids(navigator), Is.EqualTo(new[] { expected }));
            Assert.That(navigator.AllowsSwitching, Is.False);
        }

        [Test]
        public void OpenFirst_Solo_OpensTheFirstKey()
        {
            ScreenNavigator navigator = NewNavigator(ActorRole.CrisisLead, teamMode: false);

            Assert.That(navigator.OpenFirst(), Is.EqualTo(ScreenRequest.Opened));
            Assert.That(navigator.Current.Id, Is.EqualTo("floors"));
            Assert.That(_changes, Is.EqualTo(new[] { "floors" }));
        }

        [Test]
        public void Request_AnotherScreen_ChangesOnce()
        {
            ScreenNavigator navigator = NewNavigator(ActorRole.CrisisLead, teamMode: false);

            ScreenRequest first = navigator.Request(navigator.ForKey(3));
            ScreenRequest again = navigator.Request(navigator.ForKey(3));

            Assert.That(first, Is.EqualTo(ScreenRequest.Opened));
            Assert.That(again, Is.EqualTo(ScreenRequest.AlreadyShown));
            Assert.That(_changes, Is.EqualTo(new[] { "soc" }));
        }

        [Test]
        public void Request_LockedScreen_StaysOnTheCurrentOne()
        {
            ScreenNavigator navigator = NewNavigator(ActorRole.CrisisLead, teamMode: false);
            navigator.OpenFirst();

            ScreenRequest result = navigator.Request(navigator.ForKey(4));

            Assert.That(result, Is.EqualTo(ScreenRequest.Locked));
            Assert.That(navigator.Current.Id, Is.EqualTo("floors"));
        }

        [Test]
        public void Request_UnlockActReached_Opens()
        {
            ScreenNavigator navigator = NewNavigator(ActorRole.CrisisLead, teamMode: false);
            _acts.CurrentAct = 3;

            Assert.That(navigator.Request(navigator.ForKey(4)), Is.EqualTo(ScreenRequest.Opened));
        }

        [Test]
        public void Request_TeamMode_IsRefused()
        {
            ScreenNavigator navigator = NewNavigator(ActorRole.SocAnalyst, teamMode: true);
            navigator.OpenFirst();

            Assert.That(navigator.Request(navigator.ForKey(3)), Is.EqualTo(ScreenRequest.NotAvailable));
            Assert.That(navigator.ForKey(1), Is.Null);
        }

        [Test]
        public void OpenFirst_TeamModeRoleScreenLocked_OpensItOnceTheActComes()
        {
            ScreenNavigator navigator = NewNavigator(ActorRole.CrisisLead, teamMode: true);

            Assert.That(navigator.OpenFirst(), Is.EqualTo(ScreenRequest.Locked));
            Assert.That(navigator.Current, Is.Null);

            _acts.CurrentAct = 3;
            Assert.That(navigator.OpenFirst(), Is.EqualTo(ScreenRequest.Opened));
        }

        [Test]
        public void OpenFirst_TeamModeRoleWithoutScreen_IsNotAvailable()
        {
            ScreenNavigator navigator = NewNavigator(ActorRole.Trainer, teamMode: true);

            Assert.That(navigator.OpenFirst(), Is.EqualTo(ScreenRequest.NotAvailable));
        }

        private ScreenNavigator NewNavigator(ActorRole role, bool teamMode)
        {
            var navigator = new ScreenNavigator(_table, _acts, role, teamMode);
            navigator.Changed += screen => _changes.Add(screen.Id);
            return navigator;
        }

        private static string[] Ids(ScreenNavigator navigator)
        {
            return navigator.Screens.Select(screen => screen.Id).ToArray();
        }
    }
}
