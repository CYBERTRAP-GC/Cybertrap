using Cybertrap.Content.Schema;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Model
{
    public sealed class Ipv4CidrTests
    {
        [TestCase("10.1.10.0/24")]
        [TestCase("0.0.0.0/0")]
        [TestCase("192.168.1.128/25")]
        public void IsValid_Network_ReturnsTrue(string text)
        {
            Assert.That(Ipv4Cidr.IsValid(text), Is.True);
        }

        [TestCase("")]
        [TestCase(null)]
        [TestCase("10.1.10.0")]
        [TestCase("10.1.10.0/33")]
        [TestCase("10.1.10.0/-1")]
        [TestCase("10.1.10/24")]
        [TestCase("10.1.10.256/24")]
        [TestCase("a.b.c.d/24")]
        [TestCase("10.1.10.0/24/1")]
        public void IsValid_NotANetwork_ReturnsFalse(string text)
        {
            Assert.That(Ipv4Cidr.IsValid(text), Is.False);
        }
    }
}
