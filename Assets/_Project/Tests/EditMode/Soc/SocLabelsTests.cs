using Cybertrap.Content.Text;
using Cybertrap.Screens.Soc.Labels;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Soc
{
    public sealed class SocLabelsTests
    {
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
