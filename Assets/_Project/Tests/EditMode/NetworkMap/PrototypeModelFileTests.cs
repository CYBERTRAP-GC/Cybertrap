using System.Linq;
using Cybertrap.Content.Schema;
using Cybertrap.Core.Model;
using Cybertrap.Screens.NetworkMap.Layout;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.NetworkMap
{
    /// <summary>The IT model file the Network screen prototype opens must load and lay out cleanly.</summary>
    public sealed class PrototypeModelFileTests
    {
        private const int SiteCount = 4;

        private static ItModel Load()
        {
            ItModelLoadResult result = ItModelLoader.Load(DataFiles.Read(DataFiles.PrototypeItModelPath));
            Assert.That(result.IsSuccess, Is.True, string.Join("; ", result.Errors));
            return result.Model;
        }

        [Test]
        public void PrototypeFile_Loads()
        {
            Assert.That(Load().Sites, Has.Count.EqualTo(SiteCount));
        }

        [Test]
        public void PrototypeFile_JoinsEverySubsidiaryToParisByVpn()
        {
            ItModel model = Load();
            var vpnSites = model.Network.Links
                .Where(link => link.Kind == LinkKind.Vpn)
                .Select(link => model.Network.Devices[link.DeviceB].SiteIndex)
                .ToList();

            Assert.That(vpnSites, Is.EquivalentTo(Enumerable.Range(1, SiteCount - 1)));
        }

        private static NetworkMapLayout Build(ItModel model)
        {
            var settings = new NetworkMapLayoutSettings(4f, 3f, 6f, 2f, 2.5f, 2f, 1f, 0.5f, 0.25f, 2f, 1.5f, 5f, 2, 2, 3);
            return NetworkMapLayoutBuilder.Build(model, settings);
        }

        [Test]
        public void PrototypeFile_LaysOutWithoutOverlap()
        {
            ItModel model = Load();
            NetworkMapLayout layout = Build(model);
            var boxes = layout.Sites.Select(s => s.Bounds).ToList();

            for (int i = 0; i < boxes.Count; i++)
            {
                for (int j = i + 1; j < boxes.Count; j++)
                {
                    Assert.That(boxes[i].Overlaps(boxes[j]), Is.False);
                }
            }

            Assert.That(layout.HostBlocks.Sum(block => block.HostCount), Is.EqualTo(model.Hosts.Count));
        }

        [Test]
        public void PrototypeFile_PutsLondonLeftAndTheOtherSubsidiariesRightOfParis()
        {
            ItModel model = Load();
            NetworkMapLayout layout = Build(model);
            MapRect paris = layout.Sites[model.SiteIds.IndexOf("paris")].Bounds;

            Assert.That(layout.Sites[model.SiteIds.IndexOf("paris")].IsHub, Is.True);
            Assert.That(layout.Sites[model.SiteIds.IndexOf("london")].Bounds.Right, Is.LessThan(paris.X));
            Assert.That(layout.Sites[model.SiteIds.IndexOf("stockholm")].Bounds.X, Is.GreaterThan(paris.Right));
            Assert.That(layout.Sites[model.SiteIds.IndexOf("istanbul")].Bounds.X, Is.GreaterThan(paris.Right));
        }

        [Test]
        public void PrototypeFile_PutsTheStockholmServersBesideItsRouter()
        {
            ItModel model = Load();
            NetworkMapLayout layout = Build(model);
            MapRect router = layout.Devices[model.Network.Devices.Single(d => d.Id == "RT-STO").Index].Bounds;
            MapRect servers = layout.Vlans[model.VlanIds.IndexOf("sto-servers")].Bounds;
            MapRect users = layout.Vlans[model.VlanIds.IndexOf("sto-users")].Bounds;

            Assert.That(servers.X, Is.GreaterThan(router.Right));
            Assert.That(servers.Y, Is.LessThan(router.Bottom));
            Assert.That(users.Y, Is.GreaterThan(router.Bottom));
        }
    }
}
