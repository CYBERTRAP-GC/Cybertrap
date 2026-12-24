using Cybertrap.Content.Schema;
using Cybertrap.Core.Model;
using Cybertrap.Core.Text;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Text
{
    /// <summary>Checks the real text file, so a missing or broken text fails here and not in a playtest.</summary>
    public sealed class TextFileTests
    {
        [Test]
        public void TextFile_InDefaultLanguage_Loads()
        {
            Assert.That(DataFiles.LoadTextTable().Count, Is.GreaterThan(0));
        }

        [Test]
        public void TextFile_HasTheNameOfEveryPrototypeSite()
        {
            TextTable table = DataFiles.LoadTextTable();
            ItModel model = ItModelLoader.Load(DataFiles.Read(DataFiles.PrototypeItModelPath)).Model;

            foreach (Site site in model.Sites)
            {
                Assert.That(table.Contains(site.NameKey), Is.True, $"'{site.NameKey}' is missing.");
            }
        }
    }
}
