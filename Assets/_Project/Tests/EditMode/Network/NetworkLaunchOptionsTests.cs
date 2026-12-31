using Cybertrap.Core.Commands;
using Cybertrap.Session.Network;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Network
{
    public sealed class NetworkLaunchOptionsTests
    {
        private static NetworkLaunchOptions Parse(out string error, params string[] arguments)
        {
            return NetworkLaunchOptions.Parse(arguments, out error);
        }

        [Test]
        public void Parse_NothingOfOurs_IsASoloGame()
        {
            NetworkLaunchOptions options = Parse(out string error, "game.exe", "-logFile", "x.log");

            Assert.That(options.Mode, Is.EqualTo(NetworkMode.Solo));
            Assert.That(error, Is.Null);
        }

        [Test]
        public void Parse_Host_PlaysTheTrainerOnTheDefaultPort()
        {
            NetworkLaunchOptions options = Parse(out _, "game.exe", "-host", "-role", "SocAnalyst", "-netlog");

            Assert.That(options.Mode, Is.EqualTo(NetworkMode.Host));
            Assert.That(options.Role, Is.EqualTo(ActorRole.Trainer));
            Assert.That(options.Port, Is.EqualTo(NetworkConstants.DefaultPort));
            Assert.That(options.LogSnapshots, Is.True);
        }

        [Test]
        public void Parse_Join_ReadsTheAddressThePortAndTheRole()
        {
            NetworkLaunchOptions options = Parse(
                out _, "-join", "192.168.1.10", "-netport", "9000", "-role", "networkadmin");

            Assert.That(options.Mode, Is.EqualTo(NetworkMode.Join));
            Assert.That(options.Address, Is.EqualTo("192.168.1.10"));
            Assert.That(options.Port, Is.EqualTo(9000));
            Assert.That(options.Role, Is.EqualTo(ActorRole.NetworkAdmin));
        }

        [TestCase("-join")]
        [TestCase("-join", "not-an-address")]
        [TestCase("-host", "-netport", "70000")]
        [TestCase("-host", "-role", "Wizard")]
        public void Parse_BadValue_IsASoloGameWithTheReason(params string[] arguments)
        {
            NetworkLaunchOptions options = Parse(out string error, arguments);

            Assert.That(options.Mode, Is.EqualTo(NetworkMode.Solo));
            Assert.That(error, Is.Not.Empty);
        }

        [Test]
        public void SaveDigest_OfTwoTexts_Differs()
        {
            Assert.That(SaveDigest.Of("a game"), Is.EqualTo(SaveDigest.Of("a game")));
            Assert.That(SaveDigest.Of("a game"), Is.Not.EqualTo(SaveDigest.Of("another game")));
        }
    }
}
