using System.Linq;
using Cybertrap.Content.Schema;
using Cybertrap.Core.Model;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Model
{
    /// <summary>The Orsea IT model file, produced by the workbook of the Cyber exchange (T033).</summary>
    public sealed class ItModelFileTests
    {
        private const int SiteCount = 4;

        /// <summary>The company has more than 3,000 hosts (architecture page).</summary>
        private const int MinHostCount = 3000;

        private static ItModel Load()
        {
            ItModelLoadResult result = ItModelLoader.Load(DataFiles.Read(DataFiles.ItModelPath));
            Assert.That(result.IsSuccess, Is.True, string.Join("; ", result.Errors));
            return result.Model;
        }

        [Test]
        public void ItModelFile_Loads()
        {
            ItModel model = Load();

            Assert.That(model.Sites, Has.Count.EqualTo(SiteCount));
            Assert.That(model.Hosts.Count, Is.GreaterThan(MinHostCount));
        }

        [Test]
        public void ItModelFile_MakesParisTheHeadquartersAndLondonTheMarketSite()
        {
            ItModel model = Load();

            Assert.That(model.HeadquartersSiteIndex, Is.EqualTo(model.SiteIds.IndexOf("paris")));
            Assert.That(
                model.Sites.Where(site => site.IsMarketCritical).Select(site => site.Id),
                Is.EqualTo(new[] { "london" }));
        }

        [Test]
        public void ItModelFile_JoinsEverySubsidiaryToParisByVpn()
        {
            ItModel model = Load();
            var vpnSites = model.Network.Links
                .Where(link => link.Kind == LinkKind.Vpn)
                .Select(link => model.Network.Devices[link.DeviceB].SiteIndex)
                .ToList();

            Assert.That(vpnSites, Is.EquivalentTo(Enumerable.Range(1, SiteCount - 1)));
        }

        [Test]
        public void ItModelFile_LetsTrafficCrossBetweenParisAndEverySubsidiaryBothWays()
        {
            ItModel model = Load();
            int paris = model.HeadquartersSiteIndex;
            var pairs = model.Network.InterSiteFlows
                .Select(flow => (model.Vlans[flow.FromVlan].SiteIndex, model.Vlans[flow.ToVlan].SiteIndex))
                .ToList();

            for (int site = 0; site < SiteCount; site++)
            {
                if (site != paris)
                {
                    Assert.That(pairs, Is.SupersetOf(new[] { (paris, site), (site, paris) }));
                }
            }
        }
    }
}
