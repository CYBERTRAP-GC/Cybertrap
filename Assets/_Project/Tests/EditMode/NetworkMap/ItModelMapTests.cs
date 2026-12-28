using System.Linq;
using Cybertrap.Content.Schema;
using Cybertrap.Core.Model;
using Cybertrap.Screens.NetworkMap.Layout;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.NetworkMap
{
    /// <summary>The IT model file must lay out cleanly on the Network screen.</summary>
    public sealed class ItModelMapTests
    {
        private static ItModel Load()
        {
            ItModelLoadResult result = ItModelLoader.Load(DataFiles.Read(DataFiles.ItModelPath));
            Assert.That(result.IsSuccess, Is.True, string.Join("; ", result.Errors));
            return result.Model;
        }

        private static NetworkMapLayout Build(ItModel model)
        {
            var settings = new NetworkMapLayoutSettings(4f, 3f, 6f, 2f, 2.5f, 2f, 1f, 0.5f, 0.25f, 2f, 1.5f, 5f, 2, 2, 3);
            return NetworkMapLayoutBuilder.Build(model, settings);
        }

        [Test]
        public void ItModelFile_LaysOutWithoutOverlap()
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
        public void ItModelFile_PutsLondonLeftAndTheOtherSubsidiariesRightOfParis()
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
        public void ItModelFile_PutsTheStockholmServersBesideItsRouter()
        {
            ItModel model = Load();
            NetworkMapLayout layout = Build(model);
            MapRect router = layout.Devices[model.Network.Devices.Single(d => d.Id == "RT-STO").Index].Bounds;
            MapRect servers = layout.Vlans[model.VlanIds.IndexOf("sto-v20")].Bounds;
            MapRect users = layout.Vlans[model.VlanIds.IndexOf("sto-v10")].Bounds;

            Assert.That(servers.X, Is.GreaterThan(router.Right));
            Assert.That(servers.Y, Is.LessThan(router.Bottom));
            Assert.That(users.Y, Is.GreaterThan(router.Bottom));
        }
    }
}
