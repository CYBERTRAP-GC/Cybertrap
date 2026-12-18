using Cybertrap.Content.Schema;
using Cybertrap.Core.Model;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Model
{
    public sealed class ItModelJsonReaderTests
    {
        [Test]
        public void TryRead_SampleFile_ReadsEverySection()
        {
            bool read = ItModelJsonReader.TryRead(ItModelSample.Json(), out ItModelJson model, out string error);

            Assert.That(read, Is.True, error);
            Assert.That(model.Sites, Has.Count.EqualTo(2));
            Assert.That(model.Vlans, Has.Count.EqualTo(3));
            Assert.That(model.HostGroups, Has.Count.EqualTo(2));
            Assert.That(model.Hosts, Has.Count.EqualTo(2));
            Assert.That(model.Hosts[0].Role, Is.EqualTo(HostRole.DomainController));
        }

        [Test]
        public void TryRead_UnknownField_Fails()
        {
            string json = ItModelSample.Json().Replace("\"nameKey\"", "\"nameKye\"");

            bool read = ItModelJsonReader.TryRead(json, out _, out string error);

            Assert.That(read, Is.False);
            Assert.That(error, Does.Contain("nameKye"));
        }

        [Test]
        public void TryRead_UnknownEnumValue_Fails()
        {
            string json = ItModelSample.Json().Replace("\"firewall\"", "\"toaster\"");

            Assert.That(ItModelJsonReader.TryRead(json, out _, out _), Is.False);
        }

        [Test]
        public void TryRead_NumberForEnum_Fails()
        {
            string json = ItModelSample.Json().Replace("\"users\"", "0");

            Assert.That(ItModelJsonReader.TryRead(json, out _, out _), Is.False);
        }

        [Test]
        public void TryRead_BrokenJson_Fails()
        {
            Assert.That(ItModelJsonReader.TryRead("{ \"sites\": [", out _, out string error), Is.False);
            Assert.That(error, Does.StartWith("invalid JSON"));
        }

        [Test]
        public void TryRead_EmptyText_Fails()
        {
            Assert.That(ItModelJsonReader.TryRead("  ", out _, out string error), Is.False);
            Assert.That(error, Does.Contain("empty"));
        }

        [Test]
        public void TryRead_MissingEnumField_LeavesItNull()
        {
            string json = ItModelSample.Json().Replace(", \"kind\": \"users\"", string.Empty);

            ItModelJsonReader.TryRead(json, out ItModelJson model, out _);

            Assert.That(model.Vlans[0].Kind, Is.Null);
        }
    }
}
