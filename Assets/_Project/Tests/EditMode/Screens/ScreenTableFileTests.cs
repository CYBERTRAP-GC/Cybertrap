using System.Linq;
using Cybertrap.Content.Screens;
using Cybertrap.Content.Text;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Screens;
using Cybertrap.Core.Text;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Screens
{
    /// <summary>Loads the real screens.json, and checks the loader refuses a broken one.</summary>
    public sealed class ScreenTableFileTests
    {
        private const string ScreenTablePath = "_Project/Data/Screens/screens.json";

        private const string Valid =
            "{\"schemaVersion\":1,\"screens\":[{\"id\":\"soc\",\"scene\":\"Screen_Soc\",\"key\":3," +
            "\"roles\":[\"SocAnalyst\"],\"unlockAct\":1,\"textKey\":\"screen.soc\"}]}";

        private static ScreenTable LoadRealFile()
        {
            ScreenTableLoadResult result = ScreenTableLoader.Load(DataFiles.Read(ScreenTablePath));
            Assert.That(result.IsSuccess, Is.True, string.Join(" | ", result.Errors));
            return result.Table;
        }

        [Test]
        public void ScreenFile_Shipped_HasTheFourScreensOfTheGdd()
        {
            ScreenTable table = LoadRealFile();

            Assert.That(table.Screens.Select(s => s.Id), Is.EqualTo(new[] { "floors", "network", "soc", "crisis_cell" }));
            Assert.That(table.Screens.Select(s => s.Key), Is.EqualTo(new[] { 1, 2, 3, 4 }));
            Assert.That(table.Screens.Select(s => s.UnlockAct), Is.EqualTo(new[] { 1, 1, 1, 3 }));
        }

        [TestCase(ActorRole.CrisisLead)]
        [TestCase(ActorRole.CommunicationLead)]
        [TestCase(ActorRole.SystemsAdmin)]
        [TestCase(ActorRole.NetworkAdmin)]
        [TestCase(ActorRole.SocAnalyst)]
        public void ScreenFile_Shipped_GivesEveryPlayerRoleOneScreen(ActorRole role)
        {
            Assert.That(LoadRealFile().Screens.Count(screen => screen.IsFor(role)), Is.EqualTo(1));
        }

        [Test]
        public void ScreenFile_Shipped_NamesOnlyKnownTexts()
        {
            TextTableLoadResult texts = TextTableCsvReader.Read(
                DataFiles.Read(DataFiles.TextTablePath), TextFileConstants.DefaultLanguage);
            TextTable table = texts.Table;

            foreach (ScreenDefinition screen in LoadRealFile().Screens)
            {
                Assert.That(table.Contains(screen.TextKey), Is.True, $"'{screen.TextKey}' is missing.");
                if (screen.LockedTextKey != null)
                {
                    Assert.That(table.Contains(screen.LockedTextKey), Is.True, $"'{screen.LockedTextKey}' is missing.");
                }
            }
        }

        [Test]
        public void Load_ValidText_Succeeds()
        {
            Assert.That(ScreenTableLoader.Load(Valid).IsSuccess, Is.True);
        }

        [TestCase("")]
        [TestCase("{")]
        [TestCase("{\"schemaVersion\":2,\"screens\":[]}")]
        [TestCase("{\"schemaVersion\":1,\"screens\":[]}")]
        public void Load_BrokenFile_Fails(string json)
        {
            ScreenTableLoadResult result = ScreenTableLoader.Load(json);

            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Errors, Is.Not.Empty);
        }

        [TestCase("\"SocAnalyst\"", "\"Analyst\"")]
        [TestCase("\"key\":3", "\"keys\":3")]
        [TestCase("\"key\":3", "\"key\":9")]
        [TestCase("\"scene\":\"Screen_Soc\",", "")]
        public void Load_BrokenScreen_Fails(string part, string replacement)
        {
            Assert.That(ScreenTableLoader.Load(Valid.Replace(part, replacement)).IsSuccess, Is.False);
        }
    }
}
