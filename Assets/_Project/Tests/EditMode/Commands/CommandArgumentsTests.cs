using System;
using System.Linq;
using Cybertrap.Core.Commands;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Commands
{
    public sealed class CommandArgumentsTests
    {
        [Test]
        public void Add_ThenGet_ReturnsTheValues()
        {
            var arguments = new CommandArguments().Add("level", 3).Add("target", "PAR-WS-001");

            Assert.That(arguments.GetInt("level"), Is.EqualTo(3));
            Assert.That(arguments.GetString("target"), Is.EqualTo("PAR-WS-001"));
        }

        [Test]
        public void Entries_KeepTheOrderOfWriting()
        {
            var arguments = new CommandArguments().Add("b", 1).Add("a", 2).Add("c", 3);

            Assert.That(arguments.Entries.Select(entry => entry.Key), Is.EqualTo(new[] { "b", "a", "c" }));
        }

        [Test]
        public void Add_Integer_IsWrittenWithTheInvariantCulture()
        {
            var arguments = new CommandArguments().Add("value", -1234567);

            Assert.That(arguments.GetString("value"), Is.EqualTo("-1234567"));
        }

        [Test]
        public void Add_SameKeyTwice_Throws()
        {
            var arguments = new CommandArguments().Add("key", 1);

            Assert.Throws<ArgumentException>(() => arguments.Add("key", 2));
        }

        [Test]
        public void Add_EmptyKeyOrNullValue_Throws()
        {
            var arguments = new CommandArguments();

            Assert.Throws<ArgumentException>(() => arguments.Add(string.Empty, 1));
            Assert.Throws<ArgumentNullException>(() => arguments.Add("key", (string)null));
        }

        [Test]
        public void Get_MissingKey_ThrowsNamingTheKey()
        {
            var exception = Assert.Throws<ArgumentException>(() => new CommandArguments().GetString("level"));

            Assert.That(exception.Message, Does.Contain("level"));
        }

        [TestCase("abc")]
        [TestCase("1.5")]
        [TestCase("")]
        [TestCase("99999999999")]
        public void GetInt_NotAnInteger_Throws(string text)
        {
            var arguments = new CommandArguments().Add("level", text);

            Assert.Throws<ArgumentException>(() => arguments.GetInt("level"));
        }

        [Test]
        public void Constructor_FromEntries_RebuildsTheSameArguments()
        {
            var original = new CommandArguments().Add("a", 1).Add("b", "x");

            var copy = new CommandArguments(original.Entries);

            Assert.That(copy.GetInt("a"), Is.EqualTo(1));
            Assert.That(copy.GetString("b"), Is.EqualTo("x"));
        }
    }
}
