using System.Collections.Generic;
using System.Linq;
using Cybertrap.Core.Alerts;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Commands;
using Cybertrap.Session;
using Cybertrap.Session.Network;
using Cybertrap.Tests.EditMode.State;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Network
{
    /// <summary>A host and a player on the real data files, over a network in memory.</summary>
    public sealed class TeamSessionTests
    {
        private const ulong Seed = 20270118;
        private const double FrameSeconds = 0.5;

        // One frame is five game seconds: the script has raised alerts after these.
        private const int SomeFrames = 20;

        private static readonly Actor Analyst = new Actor(ActorRole.SocAnalyst, "me");

        private Wire _wire;
        private GameSession _hostGame;
        private GameSession _copy;
        private HostSession _host;
        private ClientSession _client;
        private Wire.End _player;
        private List<string> _failures;

        [SetUp]
        public void SetUp()
        {
            _wire = new Wire();
            _hostGame = RealGame.NewSession(Seed, true);
            _copy = RealGame.NewSession(1, true);
            _host = new HostSession(_hostGame, _wire.Host);
            _player = _wire.NewPlayer();
            _client = new ClientSession(_copy, _player, ActorRole.SocAnalyst);
            _failures = new List<string>();
            _client.Failed += _failures.Add;
        }

        [TearDown]
        public void TearDown()
        {
            _client.Dispose();
            _host.Dispose();
        }

        private void Join()
        {
            _wire.Connect(_player);
            _wire.Deliver();
        }

        private void Play(int frames)
        {
            for (int i = 0; i < frames; i++)
            {
                _hostGame.RunFrame(FrameSeconds);
                _host.Tick(FrameSeconds);
                _wire.Deliver();
            }
        }

        private void AssertSameGame()
        {
            Assert.That(_copy.Save(), Is.EqualTo(_hostGame.Save()));
        }

        [Test]
        public void Join_InTheMiddleOfAGame_GetsTheGameOfTheHost()
        {
            Play(SomeFrames);

            Join();

            Assert.That(_client.IsSynchronised, Is.True, string.Join(" | ", _failures));
            Assert.That(_host.PlayerCount, Is.EqualTo(1));
            AssertSameGame();
        }

        [Test]
        public void Tick_WhileTheHostPlays_KeepsThePlayerInStep()
        {
            Join();

            Play(SomeFrames);

            Assert.That(_copy.Alerts.Count, Is.GreaterThan(0));
            AssertSameGame();
        }

        [Test]
        public void Tick_WhenNothingChanged_SendsNothing()
        {
            Join();
            _hostGame.Commands.Submit(new Actor(ActorRole.Trainer, null), new PauseClockCommand());
            Play(1);
            int sent = _wire.SentByTheHost;

            Play(SomeFrames);

            Assert.That(_wire.SentByTheHost, Is.EqualTo(sent));
        }

        [Test]
        public void Join_OfASecondPlayer_DoesNotLeaveTheFirstBehind()
        {
            Join();
            for (int i = 0; i < SomeFrames; i++)
            {
                _hostGame.RunFrame(FrameSeconds);
            }

            _hostGame.Commands.Submit(new Actor(ActorRole.Trainer, null), new PauseClockCommand());
            Wire.End second = _wire.NewPlayer();
            using var other = new ClientSession(RealGame.NewSession(2, true), second, ActorRole.NetworkAdmin);
            _wire.Connect(second);
            _wire.Deliver();

            _host.Tick(FrameSeconds);
            _wire.Deliver();

            Assert.That(_host.PlayerCount, Is.EqualTo(2));
            AssertSameGame();
        }

        [Test]
        public void Submit_FromAPlayer_IsRunByTheHostUnderItsRole()
        {
            Join();
            Play(SomeFrames);

            SubmitResult result = _client.Submit(Analyst, new QualifyAlertCommand(1, AlertVerdict.TruePositive));
            _wire.Deliver();
            Play(1);

            Assert.That(result.IsAccepted, Is.True);
            CommandRecord record = _hostGame.Commands.Journal.Last();
            Assert.That(record.Actor.Role, Is.EqualTo(ActorRole.SocAnalyst));
            Assert.That(_copy.Alerts.VerdictOf(1), Is.EqualTo(AlertVerdict.TruePositive));
            AssertSameGame();
        }

        [Test]
        public void Submit_BeforeTheHostAnswers_IsRejected()
        {
            SubmitResult result = _client.Submit(Analyst, new QualifyAlertCommand(1, AlertVerdict.TruePositive));

            Assert.That(result.IsAccepted, Is.False);
        }

        [Test]
        public void Command_ClaimingToBeTheTrainer_IsCheckedUnderTheJoinedRole()
        {
            Join();

            _player.Send(Wire.HostId, NetworkMessages.Command(
                new Actor(ActorRole.Trainer, "me"), new PauseClockCommand()));
            _wire.Deliver();
            Play(1);

            Assert.That(_hostGame.Clock.IsPaused, Is.False);
        }

        [Test]
        public void Join_AnotherProtocolVersion_IsRefused()
        {
            _player.Open = true;

            _player.Send(Wire.HostId, NetworkMessages.Join(NetworkConstants.ProtocolVersion + 1, ActorRole.SocAnalyst));
            _wire.Deliver();

            Assert.That(_host.PlayerCount, Is.Zero);
            Assert.That(_failures.Single(), Does.Contain("version"));
        }

        [TestCase(ActorRole.Trainer)]
        [TestCase(ActorRole.System)]
        public void Join_AsSomeoneThePlayersCannotBe_IsRefused(ActorRole role)
        {
            _player.Open = true;

            _player.Send(Wire.HostId, NetworkMessages.Join(NetworkConstants.ProtocolVersion, role));
            _wire.Deliver();

            Assert.That(_host.PlayerCount, Is.Zero);
            Assert.That(_failures.Count, Is.EqualTo(1));
        }

        [Test]
        public void Disconnect_ThenJoinAgain_TheGameWentOnAndThePlayerCatchesUp()
        {
            Join();
            Play(SomeFrames);
            _wire.Disconnect(_player);
            Assert.That(_client.IsSynchronised, Is.False);
            Assert.That(_host.PlayerCount, Is.Zero);
            Play(SomeFrames);

            Join();

            Assert.That(_client.IsSynchronised, Is.True);
            AssertSameGame();
        }

        [Test]
        public void Received_Garbage_IsIgnored()
        {
            Join();
            byte[][] garbage = { new byte[0], new byte[] { 99 }, new byte[] { (byte)MessageKind.Command, 1, 2 } };

            foreach (byte[] message in garbage)
            {
                _player.Send(Wire.HostId, message);
            }

            _wire.Deliver();
            Play(1);

            Assert.That(_host.PlayerCount, Is.EqualTo(1));
            AssertSameGame();
        }

        [Test]
        public void Snapshot_ThatDoesNotRead_IsReportedAndChangesNothing()
        {
            Join();
            string before = _copy.Save();

            _wire.Host.Send(_player.Id, new byte[] { (byte)MessageKind.Snapshot, 1, 2, 3 });
            _wire.Deliver();

            Assert.That(_failures.Count, Is.EqualTo(1));
            Assert.That(_copy.Save(), Is.EqualTo(before));
        }
    }
}
