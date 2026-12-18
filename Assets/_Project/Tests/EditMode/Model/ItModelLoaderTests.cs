using System.Linq;
using Cybertrap.Content.Schema;
using Cybertrap.Core.Model;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Model
{
    public sealed class ItModelLoaderTests
    {
        private static ItModel LoadSample()
        {
            ItModelLoadResult result = ItModelLoader.Load(ItModelSample.Json());
            Assert.That(result.IsSuccess, Is.True, string.Join("; ", result.Errors));
            return result.Model;
        }

        [Test]
        public void Load_SampleFile_BuildsEverySection()
        {
            ItModel model = LoadSample();

            Assert.That(model.Sites, Has.Count.EqualTo(2));
            Assert.That(model.Desks, Has.Count.EqualTo(3));
            Assert.That(model.Vlans, Has.Count.EqualTo(3));
            Assert.That(model.Network.Devices, Has.Count.EqualTo(3));
            Assert.That(model.Network.Links, Has.Count.EqualTo(2));
            Assert.That(model.Network.Routes, Has.Count.EqualTo(1));
            Assert.That(model.Accounts, Has.Count.EqualTo(1));
        }

        [Test]
        public void Load_SampleFile_ExpandsGroupsAfterTheExplicitHosts()
        {
            ItModel model = LoadSample();

            Assert.That(model.Hosts, Has.Count.EqualTo(19));
            Assert.That(model.Hosts[0].Id, Is.EqualTo("PAR-DC-01"));
            Assert.That(model.Hosts[2].Id, Is.EqualTo("PAR-WS-001"));
            Assert.That(model.Hosts[18].Id, Is.EqualTo("LON-WS-005"));
        }

        [Test]
        public void Load_SampleFile_ResolvesReferencesToIndexes()
        {
            ItModel model = LoadSample();
            Host controller = model.Hosts[model.HostIds.IndexOf("PAR-DC-01")];
            Host workstation = model.Hosts[model.HostIds.IndexOf("LON-WS-003")];

            Assert.That(controller.SiteIndex, Is.EqualTo(model.SiteIds.IndexOf("paris")));
            Assert.That(controller.VlanIndex, Is.EqualTo(model.VlanIds.IndexOf("par-servers")));
            Assert.That(controller.Role, Is.EqualTo(HostRole.DomainController));
            Assert.That(controller.ReachFromVlans, Is.EqualTo(new[] { model.VlanIds.IndexOf("par-users") }));
            Assert.That(workstation.Role, Is.EqualTo(HostRole.Workstation));
            Assert.That(workstation.SiteIndex, Is.EqualTo(model.SiteIds.IndexOf("london")));
            Assert.That(workstation.ReachFromVlans, Is.Empty);
        }

        [Test]
        public void Load_SampleFile_LinksAccountsToTheirHosts()
        {
            ItModel model = LoadSample();

            Assert.That(model.Accounts[0].HostIndexes, Is.EqualTo(new[] { model.HostIds.IndexOf("PAR-ARIA-01") }));
            Assert.That(model.Accounts[0].Privilege, Is.EqualTo(AccountPrivilege.Elevated));
        }

        [Test]
        public void Load_SameFileTwice_GivesTheSameHosts()
        {
            string first = string.Join(",", LoadSample().Hosts.Select(host => host.Id + ":" + host.VlanIndex));
            string second = string.Join(",", LoadSample().Hosts.Select(host => host.Id + ":" + host.VlanIndex));

            Assert.That(second, Is.EqualTo(first));
        }

        [Test]
        public void Load_BrokenReference_FailsWithTheValidationErrors()
        {
            string json = ItModelSample.Json().Replace("\"lon-users\", \"desk\"", "\"nowhere\", \"desk\"");

            ItModelLoadResult result = ItModelLoader.Load(json);

            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Model, Is.Null);
            Assert.That(result.Errors, Has.Some.Matches<string>(error => error.Contains("unknown VLAN 'nowhere'")));
        }

        [TestCase("")]
        [TestCase("null")]
        [TestCase("{ \"sites\": [")]
        public void Load_UnreadableText_FailsWithOneError(string json)
        {
            ItModelLoadResult result = ItModelLoader.Load(json);

            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Errors.Count, Is.EqualTo(1));
        }
    }
}
