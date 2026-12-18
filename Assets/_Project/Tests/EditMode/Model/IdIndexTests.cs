using System;
using System.Collections.Generic;
using Cybertrap.Core.Model;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Model
{
    public sealed class IdIndexTests
    {
        [Test]
        public void Add_NewIds_GivesIndexesInDeclarationOrder()
        {
            var index = new IdIndex();

            int first = index.Add("paris");
            int second = index.Add("london");

            Assert.That(new[] { first, second }, Is.EqualTo(new[] { 0, 1 }));
            Assert.That(index.Count, Is.EqualTo(2));
        }

        [Test]
        public void TryAdd_DuplicateId_ReturnsFalseAndTheExistingIndex()
        {
            var index = new IdIndex();
            index.Add("paris");
            index.Add("london");

            bool added = index.TryAdd("paris", out int existing);

            Assert.That(added, Is.False);
            Assert.That(existing, Is.EqualTo(0));
            Assert.That(index.Count, Is.EqualTo(2));
        }

        [Test]
        public void Add_DuplicateId_Throws()
        {
            var index = new IdIndex();
            index.Add("paris");

            Assert.Throws<ArgumentException>(() => index.Add("paris"));
        }

        [Test]
        public void TryGetIndex_UnknownId_ReturnsFalse()
        {
            var index = new IdIndex();

            Assert.That(index.TryGetIndex("paris", out _), Is.False);
        }

        [Test]
        public void IndexOf_UnknownId_Throws()
        {
            var index = new IdIndex();

            Assert.Throws<KeyNotFoundException>(() => index.IndexOf("paris"));
        }

        [Test]
        public void IdAt_KnownIndex_ReturnsTheId()
        {
            var index = new IdIndex();
            index.Add("paris");
            index.Add("london");

            Assert.That(index.IdAt(1), Is.EqualTo("london"));
        }
    }
}
