using Cybertrap.Core.Alerts;
using Cybertrap.Core.Events;
using Cybertrap.Screens.Soc.Feed;
using Cybertrap.Simulation.Alerts;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Alerts
{
    public sealed class AlertFeedViewTests
    {
        private AlertDesk _desk;
        private AlertFeedView _view;

        [SetUp]
        public void SetUp()
        {
            _desk = new AlertDesk(AlertSample.Catalog(), 4, new EventBus());
            _view = new AlertFeedView(_desk, AlertSample.Catalog());
            _desk.Raise(AlertSample.Noise, 0, 1);
            _desk.Raise(AlertSample.Attack, 1, 2);
            _desk.Raise(AlertSample.Noise, 2, 3);
        }

        [Test]
        public void Visible_AllAlerts_NewestFirst()
        {
            Assert.That(_view.Visible().ConvertAll(e => e.Number), Is.EqualTo(new[] { 3, 2, 1 }));
            Assert.That(_view.Count(AlertFilter.All), Is.EqualTo(3));
            Assert.That(_view.Count(AlertFilter.Critical), Is.EqualTo(1));
        }

        [Test]
        public void Visible_CriticalFilter_KeepsTheSelection()
        {
            _view.Select(1);
            _view.Filter = AlertFilter.Critical;

            Assert.That(_view.Visible().ConvertAll(e => e.Number), Is.EqualTo(new[] { 2 }));
            Assert.That(_view.TryGetSelected(out var selected), Is.True);
            Assert.That(selected.HostIndex, Is.EqualTo(0));
        }

        [Test]
        public void Visible_UnqualifiedFilter_DropsTheQualifiedAlerts()
        {
            _desk.Qualify(2, AlertVerdict.FalsePositive);
            _view.Filter = AlertFilter.Unqualified;

            Assert.That(_view.Visible().ConvertAll(e => e.Number), Is.EqualTo(new[] { 3, 1 }));
            Assert.That(_view.Count(AlertFilter.Unqualified), Is.EqualTo(2));
            Assert.That(_view.Count(AlertFilter.All), Is.EqualTo(3));
        }

        [TestCase(AlertFeedView.NoSelection)]
        [TestCase(4)]
        public void TryGetSelected_NothingOrUnknownNumber_IsFalse(int number)
        {
            _view.Select(number);

            Assert.That(_view.TryGetSelected(out _), Is.False);
        }

        [TestCase(0, 1, "00:00:00")]
        [TestCase(1268, 1, "00:21:08")]
        [TestCase(7322, 2, "01:01:01")]
        public void CrisisTime_Format_WritesHoursMinutesSeconds(long step, int stepsPerGameSecond, string expected)
        {
            Assert.That(CrisisTime.Format(step, stepsPerGameSecond), Is.EqualTo(expected));
        }
    }
}
