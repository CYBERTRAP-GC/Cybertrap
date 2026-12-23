using Cybertrap.Content.Alerts;
using Cybertrap.Content.Schema;
using Cybertrap.Content.Text;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Model;
using Cybertrap.Screens.Soc.Labels;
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

        [Test]
        public void TextFile_HasEverySocScreenKey()
        {
            TextTableLoadResult texts = TextTableCsvReader.Read(
                DataFiles.Read(DataFiles.TextTablePath), TextFileConstants.DefaultLanguage);
            Assert.That(texts.IsSuccess, Is.True, string.Join("; ", texts.Errors));

            foreach (string key in SocTextKeys.All())
            {
                Assert.That(texts.Table.Contains(key), Is.True, $"'{key}' is missing from {DataFiles.TextTablePath}.");
            }
        }
    }
}
