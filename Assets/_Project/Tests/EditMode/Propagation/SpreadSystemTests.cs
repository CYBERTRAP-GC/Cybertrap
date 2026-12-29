using System.Collections.Generic;
using Cybertrap.Core.Model;
using Cybertrap.Simulation.Hosts;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Propagation
{
    public sealed class SpreadSystemTests
    {
        private const int LongEnough = 300;
        private const int DeploymentDelay = 100;
        private const double Moderate = 0.4;

        private static readonly string[] ParisUsers = { "PAR-WS-001", "PAR-WS-002", "PAR-WS-003", "PAR-WS-004" };

        private static SpreadWorld Infected(SpreadWorld world, string hostId)
        {
            world.Apply(hostId, HostTrigger.Infect);
            return world;
        }

        [Test]
        public void Step_NoHostHeld_NothingHappens()
        {
            var world = new SpreadWorld(SpreadWorld.Settings(
                sameVlan: SpreadWorld.Certain, allowedFlow: SpreadWorld.Certain, deployment: SpreadWorld.Certain));

            world.Run(LongEnough);

            Assert.That(world.Held(), Is.Empty);
        }

        [Test]
        public void Step_SameVlan_SpreadsToTheVlanAndNoFurther()
        {
            var world = Infected(
                new SpreadWorld(SpreadWorld.Settings(sameVlan: SpreadWorld.Certain)), "PAR-WS-001");

            world.Run(LongEnough);

            Assert.That(world.Held(), Is.EquivalentTo(ParisUsers));
        }

        [Test]
        public void Step_AllowedFlows_AreFollowedOneWay()
        {
            // Users may reach the servers; the IT team may reach the users, not the other way round.
            var world = Infected(
                new SpreadWorld(SpreadWorld.Settings(allowedFlow: SpreadWorld.Certain)), "PAR-WS-001");

            world.Run(LongEnough);

            Assert.That(world.Held(), Is.EquivalentTo(new[] { "PAR-WS-001", "PAR-DC-01", "PAR-BAK-01" }));
        }

        [Test]
        public void Step_InterSiteFlow_CrossesItsLink()
        {
            var world = Infected(
                new SpreadWorld(SpreadWorld.Settings(interSite: SpreadWorld.Certain)), "LON-WS-001");

            world.Run(LongEnough);

            Assert.That(world.Held(), Is.EquivalentTo(new[] { "LON-WS-001", "PAR-DC-01", "PAR-BAK-01" }));
        }

        [Test]
        public void Step_InterSiteFlow_StopsWhenItsLinkIsCut()
        {
            var world = Infected(
                new SpreadWorld(SpreadWorld.Settings(interSite: SpreadWorld.Certain)), "LON-WS-001");
            foreach (NetworkLink link in world.Model.Network.Links)
            {
                world.Links.SetCut(link.Index, link.Id == "par-lon-vpn");
            }

            world.Run(LongEnough);

            Assert.That(world.Held(), Is.EquivalentTo(new[] { "LON-WS-001" }));
        }

        [Test]
        public void Step_DomainDeployment_StartsAfterItsDelayAndReachesTheLinkedSites()
        {
            var world = Infected(
                new SpreadWorld(SpreadWorld.Settings(
                    deployment: SpreadWorld.Certain, deploymentDelay: DeploymentDelay)),
                "PAR-DC-01");

            world.Run(DeploymentDelay);
            Assert.That(world.Held(), Is.EquivalentTo(new[] { "PAR-DC-01" }));
            world.Run(LongEnough);

            Assert.That(world.Held(), Is.SupersetOf(ParisUsers));
            Assert.That(world.Held(), Has.Member("LON-WS-003"));
        }

        [Test]
        public void Step_DomainDeployment_DoesNotCrossACutLink()
        {
            var world = Infected(
                new SpreadWorld(SpreadWorld.Settings(deployment: SpreadWorld.Certain)), "PAR-DC-01");
            foreach (NetworkLink link in world.Model.Network.Links)
            {
                world.Links.SetCut(link.Index, link.Id == "par-lon-vpn");
            }

            world.Run(LongEnough);

            Assert.That(world.Held(), Is.SupersetOf(ParisUsers));
            Assert.That(world.Held(), Has.No.Member("LON-WS-001"));
        }

        [Test]
        public void Step_IsolatedDomainController_DeploysNothing()
        {
            var world = Infected(
                new SpreadWorld(SpreadWorld.Settings(
                    deployment: SpreadWorld.Certain, deploymentDelay: DeploymentDelay)),
                "PAR-DC-01");
            world.Run(DeploymentDelay / 2);
            world.Apply("PAR-DC-01", HostTrigger.Isolate);

            world.Run(LongEnough);

            Assert.That(world.Held(), Is.Empty);
        }

        [Test]
        public void Step_Edr_WeakensTheForceOnItsHost()
        {
            var world = Infected(
                new SpreadWorld(SpreadWorld.Settings(sameVlan: SpreadWorld.Certain, edrFactor: 0)), "PAR-WS-001");

            world.Run(LongEnough);

            Assert.That(world.Held(), Is.EquivalentTo(new[] { "PAR-WS-001" }));
        }

        [Test]
        public void Step_IsolatedHost_IsNotInfected()
        {
            var world = Infected(
                new SpreadWorld(SpreadWorld.Settings(sameVlan: SpreadWorld.Certain)), "PAR-WS-001");
            world.Apply("PAR-WS-002", HostTrigger.Isolate);

            world.Run(LongEnough);

            Assert.That(world.State("PAR-WS-002"), Is.EqualTo(HostState.Isolated));
            Assert.That(world.State("PAR-WS-003"), Is.EqualTo(HostState.Infected));
        }

        [Test]
        public void Step_IsolatedSource_DoesNotSpread()
        {
            var world = Infected(
                new SpreadWorld(SpreadWorld.Settings(sameVlan: SpreadWorld.Certain)), "PAR-WS-001");
            world.Apply("PAR-WS-001", HostTrigger.Isolate);

            world.Run(LongEnough);

            Assert.That(world.Held(), Is.Empty);
        }

        [Test]
        public void Step_HostReachableFromSomeVlansOnly_IgnoresTheOthers()
        {
            string json = SpreadWorld.ModelJson().Replace(
                "\"role\": \"backup\"", "\"role\": \"backup\", \"reachFromVlans\": [ \"par-it\" ]");
            var world = Infected(
                new SpreadWorld(SpreadWorld.Settings(allowedFlow: SpreadWorld.Certain), modelJson: json),
                "PAR-WS-001");

            world.Run(LongEnough);

            Assert.That(world.State("PAR-DC-01"), Is.EqualTo(HostState.Infected));
            Assert.That(world.State("PAR-BAK-01"), Is.EqualTo(HostState.Healthy));
        }

        private static List<string> History(ulong seed)
        {
            var world = Infected(
                new SpreadWorld(SpreadWorld.Settings(sameVlan: Moderate, allowedFlow: Moderate), seed), "PAR-WS-001");
            var history = new List<string>();
            for (int i = 0; i < LongEnough; i++)
            {
                world.Run(1);
                history.Add(string.Join(",", world.Held()));
            }

            return history;
        }

        [Test]
        public void Step_SameSeed_GivesTheSameSpread()
        {
            Assert.That(History(SpreadWorld.Seed), Is.EqualTo(History(SpreadWorld.Seed)));
            Assert.That(History(SpreadWorld.Seed + 1), Is.Not.EqualTo(History(SpreadWorld.Seed)));
        }
    }
}
