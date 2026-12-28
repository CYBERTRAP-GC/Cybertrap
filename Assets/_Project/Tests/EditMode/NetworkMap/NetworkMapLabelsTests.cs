using System.Collections.Generic;
using System.Linq;
using Cybertrap.Content.Schema;
using Cybertrap.Core.Model;
using Cybertrap.Core.Text;
using Cybertrap.Screens.NetworkMap.Labels;
using Cybertrap.Screens.NetworkMap.Layout;
using Cybertrap.Tests.EditMode.Model;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.NetworkMap
{
    public sealed class NetworkMapLabelsTests
    {
        private static ItModel Model()
        {
            return ItModelLoader.Load(ItModelSample.Json()).Model;
        }

        private static NetworkMapLabels Labels(ItModel model)
        {
            var texts = new TextTable(new Dictionary<string, string>
            {
                ["site.paris"] = "Paris",
                [NetworkMapTextKeys.SiteSummary] = "{0} VLAN · {1} · {2}",
                [NetworkMapTextKeys.VlanTitle] = "VLAN {0} · {1}",
                [NetworkMapTextKeys.ForVlanKind(VlanKind.Users)] = "Postes",
                [NetworkMapTextKeys.ForDeviceKind(DeviceKind.Firewall)] = "Pare-feu",
                [NetworkMapTextKeys.ForHostRole(HostRole.DomainController)] = "Contrôleur de domaine",
                [NetworkMapTextKeys.HostCountOne] = "{0} poste",
                [NetworkMapTextKeys.HostCountMany] = "{0} postes",
                [NetworkMapTextKeys.ServerCountOne] = "{0} serveur",
                [NetworkMapTextKeys.ServerCountMany] = "{0} serveurs",
            });
            return new NetworkMapLabels(model, texts);
        }

        [Test]
        public void TextFile_HasEveryNetworkScreenKey()
        {
            TextTable table = DataFiles.LoadTextTable();

            foreach (string key in NetworkMapTextKeys.All())
            {
                Assert.That(table.Contains(key), Is.True, $"'{key}' is missing from {DataFiles.TextTablePath}.");
            }
        }

        [Test]
        public void SiteTitle_UsesTheNameKeyOfTheSite()
        {
            ItModel model = Model();

            Assert.That(Labels(model).SiteTitle(model.SiteIds.IndexOf("paris")), Is.EqualTo("Paris"));
        }

        [Test]
        public void SiteSummary_CountsTheVlansWorkstationsAndServersOfTheSite()
        {
            ItModel model = Model();

            Assert.That(Labels(model).SiteSummary(model.SiteIds.IndexOf("paris")), Is.EqualTo("2 VLAN · 12 postes · 2 serveurs"));
        }

        [Test]
        public void VlanTitle_GivesTheTagAndTheKind()
        {
            ItModel model = Model();

            Assert.That(Labels(model).VlanTitle(model.VlanIds.IndexOf("par-users")), Is.EqualTo("VLAN 10 · Postes"));
        }

        [Test]
        public void Device_GivesItsIdAndItsKind()
        {
            ItModel model = Model();
            int firewall = model.Network.Devices.Single(device => device.Id == "par-fw").Index;

            Assert.That(Labels(model).DeviceName(firewall), Is.EqualTo("par-fw"));
            Assert.That(Labels(model).DeviceKind(firewall), Is.EqualTo("Pare-feu"));
        }

        [Test]
        public void HostBlock_Group_GivesTheDeskAndTheCount()
        {
            ItModel model = Model();
            var block = new HostBlock(HostBlockKind.WorkstationGroup, 0, model.Desks[0].Index, 2, 12, default);

            Assert.That(Labels(model).HostBlockTitle(block), Is.EqualTo("par-open-1"));
            Assert.That(Labels(model).HostBlockDetail(block), Is.EqualTo("12 postes"));
        }

        [Test]
        public void HostBlock_GroupOfOne_UsesTheSingular()
        {
            ItModel model = Model();
            var block = new HostBlock(HostBlockKind.WorkstationGroup, 0, 0, 2, 1, default);

            Assert.That(Labels(model).HostBlockDetail(block), Is.EqualTo("1 poste"));
        }

        [Test]
        public void HostBlock_SingleHost_GivesTheHostNameAndItsRole()
        {
            ItModel model = Model();
            int controller = model.HostIds.IndexOf("PAR-DC-01");
            var block = new HostBlock(HostBlockKind.SingleHost, 0, 0, controller, 1, default);

            Assert.That(Labels(model).HostBlockTitle(block), Is.EqualTo("PAR-DC-01"));
            Assert.That(Labels(model).HostBlockDetail(block), Is.EqualTo("Contrôleur de domaine"));
        }

        [TestCase(0, NetworkMapTextKeys.ServerCountOne)]
        [TestCase(1, NetworkMapTextKeys.ServerCountOne)]
        [TestCase(2, NetworkMapTextKeys.ServerCountMany)]
        public void ForServerCount_ZeroAndOne_AreSingular(int count, string expected)
        {
            Assert.That(NetworkMapTextKeys.ForServerCount(count), Is.EqualTo(expected));
        }

        [TestCase(0, NetworkMapTextKeys.HostCountOne)]
        [TestCase(1, NetworkMapTextKeys.HostCountOne)]
        [TestCase(2, NetworkMapTextKeys.HostCountMany)]
        public void ForHostCount_ZeroAndOne_AreSingular(int count, string expected)
        {
            Assert.That(NetworkMapTextKeys.ForHostCount(count), Is.EqualTo(expected));
        }
    }
}
