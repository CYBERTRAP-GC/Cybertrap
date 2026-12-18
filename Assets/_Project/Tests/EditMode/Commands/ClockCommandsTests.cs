using Cybertrap.Core.Clock;
using Cybertrap.Core.Commands;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Commands
{
    public sealed class ClockCommandsTests
    {
        private static readonly Actor Solo = new Actor(ActorRole.SystemsAdmin, "p1");
        private static readonly Actor Trainer = new Actor(ActorRole.Trainer, "trainer");

        private GameClock _clock;
        private CommandBus _bus;

        private void Setup(bool teamMode)
        {
            // 2 steps per game second, base tempo 8, levels x1 x2 x4: 16 steps per real second at x1.
            _clock = new GameClock(new ClockSettings(2, 8, new[] { 1.0, 2.0, 4.0 }, 0, 40));
            _bus = new CommandBus(() => _clock.StepCount);
            ClockCommands.Register(_bus, _clock, restrictPauseToTrainer: teamMode);
        }

        [Test]
        public void Pause_SoloPlayer_PausesTheClockOnlyWhenTheBusRuns()
        {
            Setup(teamMode: false);

            SubmitResult result = _bus.Submit(Solo, new PauseClockCommand());

            Assert.That(result.IsAccepted, Is.True);
            Assert.That(_clock.IsPaused, Is.False, "nothing changes before ExecutePending");
            _bus.ExecutePending();
            Assert.That(_clock.IsPaused, Is.True);
        }

        [Test]
        public void Resume_WhileThePausedClockProducesNoStep_StillRuns()
        {
            Setup(teamMode: false);
            _bus.Submit(Solo, new PauseClockCommand());
            _bus.ExecutePending();
            Assert.That(_clock.Advance(1), Is.EqualTo(0));

            _bus.Submit(Solo, new ResumeClockCommand());
            _bus.ExecutePending();

            Assert.That(_clock.IsPaused, Is.False);
            Assert.That(_clock.Advance(1), Is.EqualTo(16));
        }

        [Test]
        public void SetSpeed_ValidLevel_ChangesTheLevel()
        {
            Setup(teamMode: false);

            _bus.Submit(Solo, new SetClockSpeedCommand(2));
            _bus.ExecutePending();

            Assert.That(_clock.SpeedLevelIndex, Is.EqualTo(2));
        }

        [TestCase(-1)]
        [TestCase(3)]
        public void SetSpeed_UnknownLevel_IsRejectedAndTheClockKeepsItsLevel(int level)
        {
            Setup(teamMode: false);

            SubmitResult result = _bus.Submit(Solo, new SetClockSpeedCommand(level));

            Assert.That(result.Rejection, Is.EqualTo(CommandRejection.InvalidArgument));
            Assert.That(_clock.SpeedLevelIndex, Is.EqualTo(0));
        }

        [TestCase(ActorRole.CrisisLead)]
        [TestCase(ActorRole.CommunicationLead)]
        [TestCase(ActorRole.SystemsAdmin)]
        [TestCase(ActorRole.NetworkAdmin)]
        [TestCase(ActorRole.SocAnalyst)]
        public void Pause_TeamModePlayerRole_IsRejected(ActorRole role)
        {
            Setup(teamMode: true);

            SubmitResult pause = _bus.Submit(new Actor(role, "p"), new PauseClockCommand());
            SubmitResult resume = _bus.Submit(new Actor(role, "p"), new ResumeClockCommand());

            Assert.That(pause.Rejection, Is.EqualTo(CommandRejection.NotAllowed));
            Assert.That(resume.Rejection, Is.EqualTo(CommandRejection.NotAllowed));
            Assert.That(_bus.PendingCount, Is.EqualTo(0));
        }

        [Test]
        public void Pause_TeamModeTrainerOrSystem_IsAllowed()
        {
            Setup(teamMode: true);

            Assert.That(_bus.Submit(Trainer, new PauseClockCommand()).IsAccepted, Is.True);
            Assert.That(_bus.Submit(Actor.System, new ResumeClockCommand()).IsAccepted, Is.True);
        }

        [Test]
        public void SetSpeed_TeamModePlayer_IsNotRestricted()
        {
            Setup(teamMode: true);

            Assert.That(_bus.Submit(Solo, new SetClockSpeedCommand(1)).IsAccepted, Is.True);
        }

        [Test]
        public void Check_TeamModePlayer_LetsAScreenGreyOutThePauseButton()
        {
            Setup(teamMode: true);

            Assert.That(_bus.Check(Solo, new PauseClockCommand()), Is.EqualTo(CommandRejection.NotAllowed));
            Assert.That(_bus.Check(Trainer, new PauseClockCommand()), Is.EqualTo(CommandRejection.None));
        }

        [Test]
        public void Journal_ClockCommands_AreDatedByTheClockAndCarryTheirActor()
        {
            Setup(teamMode: true);
            _clock.Advance(1);
            long step = _clock.StepCount;

            _bus.Submit(Trainer, new PauseClockCommand());
            _bus.Submit(Trainer, new ResumeClockCommand());
            _bus.Submit(Trainer, new SetClockSpeedCommand(1));
            _bus.ExecutePending();

            Assert.That(_bus.Journal, Has.Count.EqualTo(3));
            Assert.That(_bus.Journal[0].TypeId, Is.EqualTo(PauseClockCommand.Id));
            Assert.That(_bus.Journal[1].TypeId, Is.EqualTo(ResumeClockCommand.Id));
            Assert.That(_bus.Journal[2].TypeId, Is.EqualTo(SetClockSpeedCommand.Id));
            Assert.That(_bus.Journal[2].Arguments[0].Key, Is.EqualTo(SetClockSpeedCommand.SpeedLevelIndexKey));
            Assert.That(_bus.Journal[2].Arguments[0].Value, Is.EqualTo("1"));
            Assert.That(_bus.Journal[0].Step, Is.EqualTo(step));
            Assert.That(_bus.Journal[0].Actor.Role, Is.EqualTo(ActorRole.Trainer));
        }

        [Test]
        public void ClockCommands_HaveNoDuration()
        {
            Assert.That(new PauseClockCommand().DurationGameSeconds, Is.EqualTo(0));
            Assert.That(new ResumeClockCommand().DurationGameSeconds, Is.EqualTo(0));
            Assert.That(new SetClockSpeedCommand(0).DurationGameSeconds, Is.EqualTo(0));
        }

        [Test]
        public void TryCreate_SetSpeedRecord_RebuildsTheCommandWithItsLevel()
        {
            Setup(teamMode: false);
            _bus.Submit(Solo, new SetClockSpeedCommand(2));
            _bus.ExecutePending();

            bool created = _bus.TryCreate(_bus.Journal[0], out ICommand command);

            Assert.That(created, Is.True);
            Assert.That(((SetClockSpeedCommand)command).SpeedLevelIndex, Is.EqualTo(2));
        }
    }
}
