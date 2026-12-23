using System;
using System.Collections.Generic;
using Cybertrap.Core.Events;
using Cybertrap.Core.Model;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Events
{
    /// <summary>The bus has no randomness, so there is no seed: the same calls always give the same deliveries.</summary>
    public sealed class EventBusTests
    {
        private readonly struct Ping : IGameEvent
        {
            public Ping(int value)
            {
                Value = value;
            }

            public int Value { get; }
        }

        private readonly struct Pong : IGameEvent
        {
            public Pong(int value)
            {
                Value = value;
            }

            public int Value { get; }
        }

        private static EventBus MakeBus()
        {
            return new EventBus();
        }

        [Test]
        public void Publish_BeforeFlush_DeliversNothing()
        {
            EventBus bus = MakeBus();
            var received = new List<int>();
            bus.Subscribe<Ping>(e => received.Add(e.Value));

            bus.Publish(new Ping(1));

            Assert.That(received, Is.Empty);
            Assert.That(bus.PendingCount, Is.EqualTo(1));
        }

        [Test]
        public void Flush_PublishedEvents_AreDeliveredInOrderOfPublication()
        {
            EventBus bus = MakeBus();
            var received = new List<int>();
            bus.Subscribe<Ping>(e => received.Add(e.Value));

            bus.Publish(new Ping(1));
            bus.Publish(new Ping(2));
            bus.Publish(new Ping(3));
            bus.Flush(1);

            Assert.That(received, Is.EqualTo(new[] { 1, 2, 3 }));
            Assert.That(bus.PendingCount, Is.EqualTo(0));
        }

        [Test]
        public void Flush_EventsOfSeveralTypes_KeepTheGlobalOrderOfPublication()
        {
            EventBus bus = MakeBus();
            var log = new List<string>();
            bus.Subscribe<Ping>(e => log.Add("ping" + e.Value));
            bus.Subscribe<Pong>(e => log.Add("pong" + e.Value));

            bus.Publish(new Ping(1));
            bus.Publish(new Pong(2));
            bus.Publish(new Ping(3));
            bus.Publish(new Pong(4));
            bus.Flush(1);

            Assert.That(log, Is.EqualTo(new[] { "ping1", "pong2", "ping3", "pong4" }));
        }

        [Test]
        public void Flush_SeveralListeners_AreCalledInSubscriptionOrder()
        {
            EventBus bus = MakeBus();
            var log = new List<string>();
            bus.Subscribe<Ping>(e => log.Add("first"));
            bus.Subscribe<Ping>(e => log.Add("second"));
            bus.Subscribe<Ping>(e => log.Add("third"));

            bus.Publish(new Ping(1));
            bus.Flush(1);

            Assert.That(log, Is.EqualTo(new[] { "first", "second", "third" }));
        }

        [Test]
        public void Flush_ListenerOfAnotherType_IsNotCalled()
        {
            EventBus bus = MakeBus();
            int pongs = 0;
            bus.Subscribe<Pong>(e => pongs++);

            bus.Publish(new Ping(1));
            bus.Flush(1);

            Assert.That(pongs, Is.EqualTo(0));
        }

        [Test]
        public void Flush_Twice_DoesNotDeliverAnEventAgain()
        {
            EventBus bus = MakeBus();
            int calls = 0;
            bus.Subscribe<Ping>(e => calls++);

            bus.Publish(new Ping(1));
            bus.Flush(1);
            bus.Flush(2);

            Assert.That(calls, Is.EqualTo(1));
        }

        [Test]
        public void Flush_NobodyListening_DropsTheEvent()
        {
            EventBus bus = MakeBus();
            bus.Publish(new Ping(1));
            bus.Flush(1);
            var received = new List<int>();

            bus.Subscribe<Ping>(e => received.Add(e.Value));
            bus.Flush(2);

            Assert.That(received, Is.Empty);
        }

        [Test]
        public void Flush_SubscribedAfterPublishButBeforeFlush_ReceivesTheEvent()
        {
            EventBus bus = MakeBus();
            var received = new List<int>();
            bus.Publish(new Ping(7));

            bus.Subscribe<Ping>(e => received.Add(e.Value));
            bus.Flush(1);

            Assert.That(received, Is.EqualTo(new[] { 7 }));
        }

        [Test]
        public void CurrentStep_DuringFlush_IsTheStepPassedToFlush()
        {
            EventBus bus = MakeBus();
            var steps = new List<long>();
            bus.Subscribe<Ping>(e => steps.Add(bus.CurrentStep));

            bus.Publish(new Ping(1));
            bus.Flush(42);

            Assert.That(steps, Is.EqualTo(new[] { 42L }));
        }

        [Test]
        public void Flush_EventPublishedByAListener_WaitsForTheNextBatch()
        {
            EventBus bus = MakeBus();
            var log = new List<string>();
            bus.Subscribe<Ping>(e =>
            {
                log.Add("ping" + e.Value);
                bus.Publish(new Pong(e.Value));
            });
            bus.Subscribe<Pong>(e => log.Add("pong" + e.Value));

            bus.Publish(new Ping(1));
            bus.Flush(1);

            Assert.That(log, Is.EqualTo(new[] { "ping1" }));
            Assert.That(bus.PendingCount, Is.EqualTo(1));

            bus.Flush(2);

            Assert.That(log, Is.EqualTo(new[] { "ping1", "pong1" }));
        }

        [Test]
        public void Dispose_Subscription_StopsDelivery()
        {
            EventBus bus = MakeBus();
            int calls = 0;
            IDisposable subscription = bus.Subscribe<Ping>(e => calls++);
            bus.Publish(new Ping(1));
            bus.Flush(1);

            subscription.Dispose();
            bus.Publish(new Ping(2));
            bus.Flush(2);

            Assert.That(calls, Is.EqualTo(1));
        }

        [Test]
        public void Dispose_CalledTwice_IsHarmless()
        {
            EventBus bus = MakeBus();
            int calls = 0;
            IDisposable first = bus.Subscribe<Ping>(e => calls++);
            bus.Subscribe<Ping>(e => calls += 10);

            first.Dispose();
            first.Dispose();
            bus.Publish(new Ping(1));
            bus.Flush(1);

            Assert.That(calls, Is.EqualTo(10));
        }

        [Test]
        public void Subscribe_SameHandlerTwice_IsCalledTwiceAndEachSubscriptionIsIndependent()
        {
            EventBus bus = MakeBus();
            int calls = 0;
            Action<Ping> handler = e => calls++;
            IDisposable first = bus.Subscribe(handler);
            bus.Subscribe(handler);

            first.Dispose();
            bus.Publish(new Ping(1));
            bus.Flush(1);

            Assert.That(calls, Is.EqualTo(1));
        }

        [Test]
        public void Dispose_ByAnEarlierListenerDuringFlush_StopsALaterOneInTheSameFlush()
        {
            EventBus bus = MakeBus();
            var log = new List<string>();
            IDisposable second = null;
            bus.Subscribe<Ping>(e =>
            {
                log.Add("first");
                second.Dispose();
            });
            second = bus.Subscribe<Ping>(e => log.Add("second"));

            bus.Publish(new Ping(1));
            bus.Publish(new Ping(2));
            bus.Flush(1);

            Assert.That(log, Is.EqualTo(new[] { "first", "first" }));
        }

        [Test]
        public void Subscribe_DuringFlush_TakesEffectOnTheNextBatch()
        {
            EventBus bus = MakeBus();
            var log = new List<string>();
            bool added = false;
            bus.Subscribe<Ping>(e =>
            {
                log.Add("early" + e.Value);
                if (!added)
                {
                    added = true;
                    bus.Subscribe<Ping>(late => log.Add("late" + late.Value));
                }
            });

            bus.Publish(new Ping(1));
            bus.Publish(new Ping(2));
            bus.Flush(1);
            bus.Publish(new Ping(3));
            bus.Flush(2);

            Assert.That(log, Is.EqualTo(new[] { "early1", "early2", "early3", "late3" }));
        }

        [Test]
        public void Flush_OneListenerThrows_TheOthersStillRunAndTheFailureIsThrownAtTheEnd()
        {
            EventBus bus = MakeBus();
            var log = new List<string>();
            bus.Subscribe<Ping>(e => log.Add("before"));
            bus.Subscribe<Ping>(e => throw new InvalidOperationException("boom"));
            bus.Subscribe<Ping>(e => log.Add("after"));
            bus.Publish(new Ping(1));
            bus.Publish(new Ping(2));

            var exception = Assert.Throws<AggregateException>(() => bus.Flush(1));

            Assert.That(log, Is.EqualTo(new[] { "before", "after", "before", "after" }));
            Assert.That(exception.InnerExceptions, Has.Count.EqualTo(2));
            Assert.That(exception.InnerExceptions[0].Message, Is.EqualTo("boom"));
        }

        [Test]
        public void Flush_AfterAFailure_TheBusIsCleanAndWorksAgain()
        {
            EventBus bus = MakeBus();
            int calls = 0;
            IDisposable bad = bus.Subscribe<Ping>(e => throw new InvalidOperationException());
            bus.Subscribe<Ping>(e => calls++);
            bus.Publish(new Ping(1));
            Assert.Throws<AggregateException>(() => bus.Flush(1));

            bad.Dispose();
            bus.Publish(new Ping(2));
            bus.Flush(2);

            Assert.That(calls, Is.EqualTo(2));
            Assert.That(bus.PendingCount, Is.EqualTo(0));
        }

        [Test]
        public void Flush_CalledFromAListener_IsRefused()
        {
            EventBus bus = MakeBus();
            bus.Subscribe<Ping>(e => bus.Flush(99));
            bus.Publish(new Ping(1));

            var exception = Assert.Throws<AggregateException>(() => bus.Flush(1));

            Assert.That(exception.InnerExceptions[0], Is.TypeOf<InvalidOperationException>());
        }

        [Test]
        public void Subscribe_NullHandler_Throws()
        {
            EventBus bus = MakeBus();

            Assert.Throws<ArgumentNullException>(() => bus.Subscribe<Ping>(null));
        }

        [Test]
        public void Flush_NothingPublished_DoesNothing()
        {
            EventBus bus = MakeBus();

            Assert.DoesNotThrow(() => bus.Flush(1));
        }

        [Test]
        public void Flush_SameCallsOnTwoBuses_GiveTheSameDeliveries()
        {
            List<string> first = RunScript();
            List<string> second = RunScript();

            Assert.That(first, Is.EqualTo(second));
            Assert.That(first, Is.Not.Empty);
        }

        private static List<string> RunScript()
        {
            EventBus bus = MakeBus();
            var log = new List<string>();
            bus.Subscribe<Ping>(e => log.Add($"{bus.CurrentStep}:ping{e.Value}"));
            bus.Subscribe<Pong>(e => log.Add($"{bus.CurrentStep}:pong{e.Value}"));
            bus.Subscribe<Ping>(e => bus.Publish(new Pong(e.Value * 10)));
            for (int step = 1; step <= 5; step++)
            {
                bus.Publish(new Ping(step));
                bus.Publish(new Pong(-step));
                bus.Flush(step);
            }

            return log;
        }

        [Test]
        public void Flush_SteadyState_DoesNotAllocate()
        {
            EventBus bus = MakeBus();
            long sum = 0;
            bus.Subscribe<Ping>(e => sum += e.Value);
            bus.Subscribe<Pong>(e => sum += e.Value);
            RunBatch(bus, 8);

            long before = GC.GetAllocatedBytesForCurrentThread();
            RunBatch(bus, 8);
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;

            Assert.That(allocated, Is.EqualTo(0), "publishing and delivering events must not allocate once the lists have grown");
            Assert.That(sum, Is.GreaterThan(0));
        }

        private static void RunBatch(EventBus bus, int count)
        {
            for (int i = 0; i < count; i++)
            {
                bus.Publish(new Ping(i + 1));
                bus.Publish(new Pong(i + 1));
            }

            bus.Flush(1);
        }

        [Test]
        public void Flush_GameEvents_ReachTheirListenersWithTheirData()
        {
            EventBus bus = MakeBus();
            HostStateChanged host = default;
            AlertRaised alert = default;
            DecisionTaken decision = default;
            bus.Subscribe<HostStateChanged>(e => host = e);
            bus.Subscribe<AlertRaised>(e => alert = e);
            bus.Subscribe<DecisionTaken>(e => decision = e);

            bus.Publish(new HostStateChanged(12, HostState.Infected, HostState.Encrypted));
            bus.Publish(new AlertRaised(7, "aria-beacon", AlertRaised.NoHost));
            bus.Publish(new DecisionTaken("isolate-vlan", "network-admin"));
            bus.Flush(1);

            Assert.That(host.HostIndex, Is.EqualTo(12));
            Assert.That(host.Previous, Is.EqualTo(HostState.Infected));
            Assert.That(host.Current, Is.EqualTo(HostState.Encrypted));
            Assert.That(alert.Number, Is.EqualTo(7));
            Assert.That(alert.AlertId, Is.EqualTo("aria-beacon"));
            Assert.That(alert.HostIndex, Is.EqualTo(AlertRaised.NoHost));
            Assert.That(decision.DecisionId, Is.EqualTo("isolate-vlan"));
            Assert.That(decision.ActorId, Is.EqualTo("network-admin"));
        }
    }
}
