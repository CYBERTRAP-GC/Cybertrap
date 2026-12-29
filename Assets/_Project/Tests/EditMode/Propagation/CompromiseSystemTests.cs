using System;
using System.Collections.Generic;
using Cybertrap.Core.Events;
using Cybertrap.Core.Model;
using Cybertrap.Simulation.Hosts;
using Cybertrap.Core.Propagation;
using Cybertrap.Simulation.Propagation;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Propagation
{
    public sealed class CompromiseSystemTests
    {
        private const string EdrHost = "PAR-WS-001";
        private const string BareHost = "LON-WS-001";
        private const int EncryptAfter = 100;
        private const int AlertDelay = 30;
        private const int Always = PropagationLimits.MaxPercent;

        private static SpreadWorld Infected(
            string hostId, int alertChance, List<InfectionDetected> detections = null)
        {
            var world = new SpreadWorld(SpreadWorld.Settings(
                encryptAfter: EncryptAfter, alertChance: alertChance, alertDelay: AlertDelay));
            if (detections != null)
            {
                world.Events.Subscribe<InfectionDetected>(detections.Add);
            }

            world.Apply(hostId, HostTrigger.Infect);
            return world;
        }

        // The step after the infection is the first the system sees it at.
        [Test]
        public void Step_InfectedHost_IsEncryptedAfterTheDelay()
        {
            SpreadWorld world = Infected(EdrHost, 0);

            world.Run(EncryptAfter);
            Assert.That(world.State(EdrHost), Is.EqualTo(HostState.Infected));
            world.Run(1);

            Assert.That(world.State(EdrHost), Is.EqualTo(HostState.Encrypted));
        }

        [Test]
        public void Step_Isolation_StopsTheEncryptionAndReleaseStartsItAgain()
        {
            SpreadWorld world = Infected(EdrHost, 0);
            world.Run(EncryptAfter / 2);
            world.Apply(EdrHost, HostTrigger.Isolate);
            world.Run(EncryptAfter * 2);
            world.Apply(EdrHost, HostTrigger.Release);

            world.Run(EncryptAfter);
            Assert.That(world.State(EdrHost), Is.EqualTo(HostState.Infected));
            world.Run(1);

            Assert.That(world.State(EdrHost), Is.EqualTo(HostState.Encrypted));
        }

        [Test]
        public void Step_HostWithAnEdr_IsReportedOnceAfterTheDelay()
        {
            var detections = new List<InfectionDetected>();
            SpreadWorld world = Infected(EdrHost, Always, detections);

            world.Run(AlertDelay);
            Assert.That(detections, Is.Empty);
            world.Run(EncryptAfter * 2);

            Assert.That(detections.Count, Is.EqualTo(1));
            Assert.That(detections[0].HostIndex, Is.EqualTo(world.Index(EdrHost)));
        }

        [TestCase(BareHost, Always)]
        [TestCase(EdrHost, 0)]
        public void Step_NoEdrOrNoChance_NeverReports(string hostId, int alertChance)
        {
            var detections = new List<InfectionDetected>();
            SpreadWorld world = Infected(hostId, alertChance, detections);

            world.Run(EncryptAfter * 2);

            Assert.That(detections, Is.Empty);
        }

        [Test]
        public void Step_IsolatedBeforeTheReport_IsStillReported()
        {
            var detections = new List<InfectionDetected>();
            SpreadWorld world = Infected(EdrHost, Always, detections);
            world.Run(1);
            world.Apply(EdrHost, HostTrigger.Isolate);

            world.Run(EncryptAfter);

            Assert.That(detections.Count, Is.EqualTo(1));
        }

        [Test]
        public void Step_CleanedHost_IsForgotten()
        {
            SpreadWorld world = Infected(EdrHost, 0);
            world.Run(EncryptAfter / 2);
            world.Apply(EdrHost, HostTrigger.Clean);

            world.Run(1);

            Assert.That(world.Compromise.HeldSince(world.Index(EdrHost)), Is.Zero);
        }

        [Test]
        public void Restore_CapturedTimers_EncryptAtTheSameStep()
        {
            SpreadWorld first = Infected(EdrHost, 0);
            first.Run(EncryptAfter / 2);
            CompromiseState state = first.Compromise.Capture();
            SpreadWorld second = Infected(EdrHost, 0);

            second.Compromise.Restore(state);

            Assert.That(second.Compromise.HeldSince(second.Index(EdrHost)), Is.EqualTo(1));
            second.Run(EncryptAfter);
            Assert.That(second.State(EdrHost), Is.EqualTo(HostState.Infected));
            second.Run(1);
            Assert.That(second.State(EdrHost), Is.EqualTo(HostState.Encrypted));
        }

        [Test]
        public void Restore_TimersOfAnotherModel_Throws()
        {
            SpreadWorld world = Infected(EdrHost, 0);
            var state = new CompromiseState { HeldSince = new long[1], EncryptAt = new long[1], DetectAt = new long[1] };

            Assert.Throws<ArgumentException>(() => world.Compromise.Restore(state));
            Assert.Throws<ArgumentException>(() => world.Links.Restore(new LinkStatesState { Cut = new bool[99] }));
        }
    }
}
