using Cybertrap.Content.Schema;
using Cybertrap.Content.Text;
using Cybertrap.Core.Model;
using Cybertrap.Core.Text;
using Cybertrap.Screens.NetworkMap.Labels;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Text
{
    /// <summary>Checks the real text file, so a missing or broken text fails here and not in a playtest.</summary>
    public sealed class TextFileTests
    {
        private static TextTable LoadTable()
        {
            TextTableLoadResult result = TextTableCsvReader.Read(
                DataFiles.Read(DataFiles.TextTablePath), TextFileConstants.DefaultLanguage);
            Assert.That(result.IsSuccess, Is.True, string.Join("; ", result.Errors));
            return result.Table;
        }

        [Test]
        public void TextFile_InDefaultLanguage_Loads()
        {
            Assert.That(LoadTable().Count, Is.GreaterThan(0));
        }

        [Test]
        public void TextFile_HasEveryNetworkScreenKey()
        {
            TextTable table = LoadTable();

            foreach (string key in NetworkMapTextKeys.All())
            {
                Assert.That(table.Contains(key), Is.True, $"'{key}' is missing from {DataFiles.TextTablePath}.");
            }
        }

        [Test]
        public void TextFile_HasTheNameOfEveryPrototypeSite()
        {
            TextTable table = LoadTable();
            ItModel model = ItModelLoader.Load(DataFiles.Read(DataFiles.PrototypeItModelPath)).Model;

            foreach (Site site in model.Sites)
            {
                Assert.That(table.Contains(site.NameKey), Is.True, $"'{site.NameKey}' is missing.");
            }
        }
    }
}
