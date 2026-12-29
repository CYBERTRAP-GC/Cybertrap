using System.Collections.Generic;
using System.Linq;
using Cybertrap.Content.Schema;
using Cybertrap.Core.Model;
using Cybertrap.Core.Text;
using Cybertrap.Screens.Floors3D;
using Cybertrap.Screens.Floors3D.Editor;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Cybertrap.Tests.EditMode.Floors3D
{
    /// <summary>The desks of the generated Paris floor against host states (US17).</summary>
    public sealed class SiteStatesTests
    {
        private const float MinShare = 0.06f;

        private ItModel _model;
        private TextTable _texts;
        private Scene _scene;
        private FloorSite _paris;
        private TestHostStates _hosts;
        private SiteStates _states;

        [SetUp]
        public void OpenParis()
        {
            _model = ItModelLoader.Load(DataFiles.Read(DataFiles.ItModelPath)).Model;
            _texts = DataFiles.LoadTextTable();
            _scene = EditorSceneManager.OpenScene(FloorsSceneBuilder.ScenePath, OpenSceneMode.Additive);
            _paris = _scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<FloorSite>(true))
                .Single(site => site.SiteId == "paris");
            _hosts = new TestHostStates(_model.Hosts.Count);
            _states = new SiteStates(_paris, _model, _texts, MinShare);
            _states.Refresh(_hosts);
        }

        [TearDown]
        public void CloseScene() => EditorSceneManager.CloseScene(_scene, true);

        [Test]
        public void Stations_ShareEveryHostOfTheSiteOnce_Evenly()
        {
            var site = _model.Sites.Single(candidate => candidate.Id == "paris").Index;
            var expected = _model.Hosts.Where(host => host.SiteIndex == site).Select(host => host.Index);

            var shown = new List<int>();
            foreach (var zone in _paris.Zones)
            {
                var sizes = Enumerable.Range(zone.FirstStation, zone.StationCount)
                    .Select(station => _states.HostsOf(station).Count)
                    .ToArray();
                Assert.That(sizes.Max() - sizes.Min(), Is.LessThanOrEqualTo(1), zone.DeskId);
                shown.AddRange(Enumerable.Range(zone.FirstStation, zone.StationCount).SelectMany(_states.HostsOf));
            }

            Assert.That(shown, Is.EquivalentTo(expected));
        }

        [Test]
        public void Refresh_OneHostInfected_MarksTheSiteAndShowsTheShareOnItsDeskOnly()
        {
            _hosts.Set(_states.HostsOf(0)[0], HostState.Infected);

            var changed = _states.Refresh(_hosts);

            Assert.That(changed, Is.True);
            Assert.That(_states.Worst, Is.EqualTo(HostState.Infected));
            Assert.That(_paris.View.Desk(0).State, Is.EqualTo(HostState.Healthy), "most of its hosts are healthy");
            Assert.That(_paris.View.Desk(0).BarShown, Is.True);
            Assert.That(_paris.View.Desk(1).BarShown, Is.False);
            var expected = _texts.Format(FloorsConstants.StateCountKey, _texts.Get("host.state.infected"), 1);
            Assert.That(_paris.View.Desk(0).HostName, Does.EndWith(expected));
        }

        [Test]
        public void Refresh_EveryHostOfADeskEncrypted_ShowsTheStateWithoutABar()
        {
            foreach (var host in _states.HostsOf(2))
            {
                _hosts.Set(host, HostState.Encrypted);
            }

            _states.Refresh(_hosts);

            Assert.That(_paris.View.Desk(2).State, Is.EqualTo(HostState.Encrypted));
            Assert.That(_paris.View.Desk(2).BadgeShown, Is.True);
            Assert.That(_paris.View.Desk(2).BarShown, Is.False);
        }

        [Test]
        public void Refresh_NothingChanged_SaysSo()
        {
            Assert.That(_states.Refresh(_hosts), Is.False);
            Assert.That(_states.Worst, Is.EqualTo(HostState.Healthy));
        }

        [Test]
        public void Rack_IsNamedAfterItsServerAndWritesItsState()
        {
            var zone = _paris.Zones.Single(candidate => candidate.DeskId == "paris-serveurs");
            var host = _states.HostsOf(zone.FirstStation)[0];
            _hosts.Set(host, HostState.Isolated);

            _states.Refresh(_hosts);

            var rack = _paris.View.Desk(zone.FirstStation);
            Assert.That(rack.State, Is.EqualTo(HostState.Isolated));
            Assert.That(rack.HostName, Does.Contain(_model.Hosts[host].Id));
            Assert.That(rack.HostName, Does.EndWith(_texts.Get("host.state.isolated")));
        }

        [Test]
        public void Zone_IsLabelledWithItsNumberOfHosts()
        {
            var label = FloorsNames.Zone(_texts, "paris-finance", 500, false);

            Assert.That(label, Is.EqualTo(_texts.Format(FloorsConstants.ZoneWorkstationsKey,
                _texts.Get("zone.paris-finance"), 500)));
        }
    }
}
