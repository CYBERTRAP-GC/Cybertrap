using System;
using System.Collections.Generic;
using Cybertrap.Core.Text;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Text
{
    public sealed class TextTableTests
    {
        private static TextTable Table()
        {
            return new TextTable(new Dictionary<string, string>
            {
                ["menu.play"] = "Jouer",
                ["netmap.count"] = "{0} postes",
            });
        }

        [Test]
        public void Get_KnownKey_ReturnsTheText()
        {
            Assert.That(Table().Get("menu.play"), Is.EqualTo("Jouer"));
        }

        [Test]
        public void Get_UnknownKey_ShowsTheKeyBetweenMarkers()
        {
            Assert.That(Table().Get("menu.quit"),
                Is.EqualTo(TextConstants.MissingKeyOpen + "menu.quit" + TextConstants.MissingKeyClose));
        }

        [Test]
        public void Format_KnownKey_FillsThePlaceholders()
        {
            Assert.That(Table().Format("netmap.count", 184), Is.EqualTo("184 postes"));
        }

        [Test]
        public void Format_UnmatchedBrace_ThrowsAnErrorThatNamesTheKey()
        {
            var table = new TextTable(new Dictionary<string, string> { ["netmap.broken"] = "{0 postes" });

            var error = Assert.Throws<FormatException>(() => table.Format("netmap.broken", 3));
            Assert.That(error.Message, Does.Contain("netmap.broken"));
        }

        [Test]
        public void Format_TooFewValues_ThrowsAnErrorThatNamesTheKey()
        {
            var error = Assert.Throws<FormatException>(() => Table().Format("netmap.count"));
            Assert.That(error.Message, Does.Contain("netmap.count"));
        }

        [Test]
        public void Contains_NullKey_IsFalse()
        {
            Assert.That(Table().Contains(null), Is.False);
        }
    }
}
