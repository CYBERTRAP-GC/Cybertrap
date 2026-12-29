using System.Collections.Generic;
using System.Linq;
using Cybertrap.Content.Schema;
using Cybertrap.Core.Model;
using Cybertrap.Core.Text;
using Cybertrap.Screens.Floors3D;
using Cybertrap.Screens.Floors3D.Editor;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Cybertrap.Tests.EditMode.Floors3D
{
    /// <summary>The generated scene against the data: sites, desks and servers must not drift apart.</summary>
    public sealed class FloorsSceneTests
    {
        private Scene _scene;
        private FloorSite[] _sites;
        private ItModel _model;

        [OneTimeSetUp]
        public void OpenScene()
        {
            _model = ItModelLoader.Load(DataFiles.Read(DataFiles.ItModelPath)).Model;
            _scene = EditorSceneManager.OpenScene(FloorsSceneBuilder.ScenePath, OpenSceneMode.Additive);
            _sites = _scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<FloorSite>(true))
                .ToArray();
        }

        [OneTimeTearDown]
        public void CloseScene() => EditorSceneManager.CloseScene(_scene, true);

        [Test]
        public void Scene_HasOneFloorPerSiteOfTheModel()
        {
            Assert.That(_sites.Select(site => site.SiteId), Is.EquivalentTo(_model.Sites.Select(site => site.Id)));
        }

        [Test]
        public void Scene_HasOneZonePerDeskOfTheModel_OnTheRightSite()
        {
            var expected = _model.Desks.Select(desk => _model.Sites[desk.SiteIndex].Id + "/" + desk.Id);

            var actual = _sites.SelectMany(site => site.Zones.Select(zone => site.SiteId + "/" + zone.DeskId));

            Assert.That(actual, Is.EquivalentTo(expected));
        }

        [Test]
        public void Zones_CoverEveryDeskAndRackOfTheirFloor()
        {
            foreach (var site in _sites)
            {
                var covered = new List<int>();
                foreach (var zone in site.Zones)
                {
                    Assert.That(zone.StationCount, Is.GreaterThan(0), zone.DeskId);
                    covered.AddRange(Enumerable.Range(zone.FirstStation, zone.StationCount));
                }

                Assert.That(covered, Is.EqualTo(Enumerable.Range(0, site.View.Count)), site.SiteId);
            }
        }

        [Test]
        public void RackZones_HaveOneRackPerServer()
        {
            foreach (var site in _sites)
            {
                foreach (var zone in site.Zones.Where(zone => !site.View.Desk(zone.FirstStation).HasTile))
                {
                    var desk = _model.Desks.Single(candidate => candidate.Id == zone.DeskId);
                    var servers = _model.Hosts.Count(host => host.DeskIndex == desk.Index);
                    Assert.That(zone.StationCount, Is.EqualTo(servers), zone.DeskId);
                }
            }
        }

        [Test]
        public void EveryZone_HasAName()
        {
            TextTable texts = DataFiles.LoadTextTable();

            foreach (var desk in _model.Desks)
            {
                Assert.That(texts.Contains(FloorsConstants.ZoneKeyPrefix + desk.Id), Is.True, desk.Id);
            }
        }

        [Test]
        public void Names_GiveEachStationItsZoneAndNumber()
        {
            TextTable texts = DataFiles.LoadTextTable();
            var paris = _sites.Single(site => site.SiteId == "paris");

            FloorsNames.Name(paris, texts);

            var finance = paris.Zones.Single(zone => zone.DeskId == "paris-finance");
            Assert.That(paris.View.Desk(finance.FirstStation + 1).HostName,
                Is.EqualTo(texts.Format(FloorsConstants.StationNameKey, texts.Get("zone.paris-finance"), 2)));
        }

        [Test]
        public void Floors_AreRenderedWithNoMissingPiece()
        {
            var renderers = _sites.SelectMany(site => site.GetComponentsInChildren<MeshRenderer>(true)).ToArray();

            Assert.That(renderers, Is.Not.Empty);
            foreach (var renderer in renderers)
            {
                Assert.That(renderer.GetComponent<MeshFilter>().sharedMesh, Is.Not.Null, renderer.name);
                Assert.That(renderer.sharedMaterials, Has.None.Null, renderer.name);
            }
        }
    }
}
