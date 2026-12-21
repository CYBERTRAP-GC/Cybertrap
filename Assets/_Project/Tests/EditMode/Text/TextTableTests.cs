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
        public void Contains_NullKey_IsFalse()
        {
            Assert.That(Table().Contains(null), Is.False);
        }
    }
}
