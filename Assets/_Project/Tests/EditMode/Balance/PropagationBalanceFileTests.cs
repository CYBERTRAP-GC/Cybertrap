using System.IO;
using Cybertrap.Content.Balance;
using Cybertrap.Core.Propagation;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Balance
{
    /// <summary>Loads the real propagation files: a typo or an out-of-range value fails here, not in game.</summary>
    public sealed class PropagationBalanceFileTests
    {
        private const string BalanceFolder = "_Project/Data/Balance";
        private const string BaseFile = "propagation.json";
        private const string DiscoveryFile = "propagation.discovery.json";
        private const string ExpertFile = "propagation.expert.json";

        private static BalanceSource Source(string name)
        {
            return new BalanceSource(name, DataFiles.Read(Path.Combine(BalanceFolder, name)));
        }

        private static PropagationSettings Load(params string[] overlays)
        {
            var sources = new BalanceSource[overlays.Length];
            for (int i = 0; i < overlays.Length; i++)
            {
                sources[i] = Source(overlays[i]);
            }

            BalanceLoadResult<PropagationSettings> result = PropagationBalanceLoader.Load(Source(BaseFile), sources);
            Assert.That(result.IsSuccess, Is.True, string.Join(" | ", result.Errors));
            return result.Settings;
        }

        [Test]
        public void PropagationFiles_Shipped_GoFromSlowerToFasterWithTheDifficulty()
        {
            PropagationSettings standard = Load();
            PropagationSettings discovery = Load(DiscoveryFile);
            PropagationSettings expert = Load(ExpertFile);

            Assert.That(discovery.Rates.SameVlan, Is.LessThan(standard.Rates.SameVlan));
            Assert.That(expert.Rates.SameVlan, Is.GreaterThan(standard.Rates.SameVlan));
            Assert.That(discovery.DomainDeploymentDelayGameSeconds,
                Is.GreaterThan(expert.DomainDeploymentDelayGameSeconds));
        }
    }
}
