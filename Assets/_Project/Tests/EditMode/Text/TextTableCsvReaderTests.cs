using Cybertrap.Content.Text;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Text
{
    public sealed class TextTableCsvReaderTests
    {
        private const string Language = "fr";

        private static TextTableLoadResult Read(string csv)
        {
            return TextTableCsvReader.Read(csv, Language);
        }

        private static void AssertError(string csv, string expected)
        {
            TextTableLoadResult result = Read(csv);
            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Errors, Has.Some.Contains(expected));
        }

        [Test]
        public void Read_SimpleFile_GivesEveryText()
        {
            TextTableLoadResult result = Read("key,fr\nmenu.play,Jouer\nmenu.quit,Quitter\n");

            Assert.That(result.IsSuccess, Is.True, string.Join("; ", result.Errors));
            Assert.That(result.Table.Count, Is.EqualTo(2));
            Assert.That(result.Table.Get("menu.quit"), Is.EqualTo("Quitter"));
        }

        [Test]
        public void Read_SpacesInTheHeader_StillFindsTheColumns()
        {
            TextTableLoadResult result = Read(" key , fr \nmenu.play,Jouer\n");

            Assert.That(result.IsSuccess, Is.True, string.Join("; ", result.Errors));
            Assert.That(result.Table.Get("menu.play"), Is.EqualTo("Jouer"));
        }

        [Test]
        public void Read_SecondLanguageColumn_ReadsTheAskedOne()
        {
            TextTableLoadResult result = TextTableCsvReader.Read("key,en,fr\nmenu.play,Play,Jouer\n", Language);

            Assert.That(result.Table.Get("menu.play"), Is.EqualTo("Jouer"));
        }

        [Test]
        public void Read_QuotedField_KeepsCommasQuotesAndLineBreaks()
        {
            TextTableLoadResult result = Read("key,fr\r\nmsg,\"Bonjour, \"\"équipe\"\"\r\nsuite\"\r\n");

            Assert.That(result.IsSuccess, Is.True, string.Join("; ", result.Errors));
            Assert.That(result.Table.Get("msg"), Is.EqualTo("Bonjour, \"équipe\"\r\nsuite"));
        }

        [Test]
        public void Read_EmptyLines_AreSkipped()
        {
            TextTableLoadResult result = Read("key,fr\n\nmenu.play,Jouer\n\n");

            Assert.That(result.IsSuccess, Is.True, string.Join("; ", result.Errors));
            Assert.That(result.Table.Count, Is.EqualTo(1));
        }

        [Test]
        public void Read_HeaderWithoutKey_IsRefused()
        {
            AssertError("id,fr\nmenu.play,Jouer\n", "line 1: the header must start with 'key'");
        }

        [Test]
        public void Read_EmptyFile_IsRefused()
        {
            AssertError(string.Empty, "line 1");
        }

        [Test]
        public void Read_MissingLanguage_IsRefused()
        {
            AssertError("key,en\nmenu.play,Play\n", "no column for the language 'fr'");
        }

        [Test]
        public void Read_DuplicateKey_IsRefusedWithItsLine()
        {
            AssertError("key,fr\nmenu.play,Jouer\nmenu.play,Lancer\n", "line 3: 'menu.play' is already defined");
        }

        [Test]
        public void Read_EmptyText_IsRefused()
        {
            AssertError("key,fr\nmenu.play,\n", "line 2: 'menu.play' has no text");
        }

        [Test]
        public void Read_EmptyKey_IsRefused()
        {
            AssertError("key,fr\n,Jouer\n", "line 2: the key is empty");
        }

        [Test]
        public void Read_WrongColumnCount_IsRefused()
        {
            AssertError("key,fr\nmenu.play,Jouer,extra\n", "line 2: 3 columns instead of 2");
        }

        [Test]
        public void Read_UnclosedQuote_IsRefused()
        {
            AssertError("key,fr\nmenu.play,\"Jouer\n", "line 2: a quoted field is never closed");
        }

        [Test]
        public void Read_TextAfterClosingQuote_IsRefused()
        {
            AssertError("key,fr\nmenu.play,\"Jou\"er\n", "line 2: text after the closing quote");
        }

        [Test]
        public void Read_SeveralProblems_ReportsThemAll()
        {
            TextTableLoadResult result = Read("key,fr\n,Jouer\nmenu.quit,\n");

            Assert.That(result.Errors, Has.Count.EqualTo(2));
        }
    }
}
