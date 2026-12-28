using Cybertrap.Content.Alerts;
using Cybertrap.Content.Schema;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Model;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Alerts
{
    /// <summary>Checks the real data files of the SOC prototype, so a broken one fails here and not in a playtest.</summary>
    public sealed class AlertFileTests
    {
        [Test]
        public void PrototypeAlertFiles_LoadAgainstThePrototypeModel()
        {
            ItModel model = ItModelLoader.Load(DataFiles.Read(DataFiles.PrototypeItModelPath)).Model;
            AlertLoadResult<AlertCatalog> catalog =
                AlertCatalogCsvReader.Read(DataFiles.Read(DataFiles.PrototypeAlertsPath));
            Assert.That(catalog.IsSuccess, Is.True, string.Join("; ", catalog.Errors));

            AlertLoadResult<AlertScript> script = AlertScriptLoader.Load(
                DataFiles.Read(DataFiles.PrototypeAlertScriptPath), catalog.Value, model);

            Assert.That(script.IsSuccess, Is.True, string.Join("; ", script.Errors));
            Assert.That(script.Value.Cues, Is.Not.Empty);
        }
    }
}
