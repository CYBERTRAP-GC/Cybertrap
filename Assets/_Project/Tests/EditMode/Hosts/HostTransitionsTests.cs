using System;
using System.Collections.Generic;
using Cybertrap.Core.Model;
using Cybertrap.Simulation.Hosts;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode.Hosts
{
    /// <summary>The rules are a table with no randomness, so there is no seed: the same input always gives the same answer.</summary>
    public sealed class HostTransitionsTests
    {
        // The complete list of accepted transitions. Anything else must be refused.
        private static readonly (HostState From, HostTrigger Trigger, HostState To)[] Accepted =
        {
            (HostState.Healthy, HostTrigger.Flag, HostState.Suspect),
            (HostState.Healthy, HostTrigger.Infect, HostState.Infected),
            (HostState.Healthy, HostTrigger.Isolate, HostState.Isolated),
            (HostState.Suspect, HostTrigger.Clear, HostState.Healthy),
            (HostState.Suspect, HostTrigger.Infect, HostState.Infected),
            (HostState.Suspect, HostTrigger.Isolate, HostState.Isolated),
            (HostState.Suspect, HostTrigger.Clean, HostState.Healthy),
            (HostState.Infected, HostTrigger.Encrypt, HostState.Encrypted),
            (HostState.Infected, HostTrigger.Isolate, HostState.Isolated),
            (HostState.Infected, HostTrigger.Clean, HostState.Healthy),
            (HostState.Encrypted, HostTrigger.Isolate, HostState.Isolated),
            (HostState.Encrypted, HostTrigger.Clean, HostState.Healthy),
        };

        private static IEnumerable<HostState> AllStates => (HostState[])Enum.GetValues(typeof(HostState));

        private static IEnumerable<HostTrigger> AllTriggers => (HostTrigger[])Enum.GetValues(typeof(HostTrigger));

        [Test]
        public void TryResolve_EveryAcceptedTransition_GoesToItsTarget()
        {
            foreach ((HostState from, HostTrigger trigger, HostState to) in Accepted)
            {
                bool accepted = HostTransitions.TryResolve(from, trigger, HostState.Healthy, out HostState next);

                Assert.That(accepted, Is.True, $"{from} + {trigger}");
                Assert.That(next, Is.EqualTo(to), $"{from} + {trigger}");
            }
        }

        [Test]
        public void TryResolve_EveryOtherCombination_IsRefusedAndKeepsTheState()
        {
            var acceptedKeys = new HashSet<(HostState, HostTrigger)>();
            foreach ((HostState from, HostTrigger trigger, _) in Accepted)
            {
                acceptedKeys.Add((from, trigger));
            }

            foreach (HostState state in AllStates)
            {
                foreach (HostTrigger trigger in AllTriggers)
                {
                    bool isReleaseOfIsolated = state == HostState.Isolated && trigger == HostTrigger.Release;
                    if (acceptedKeys.Contains((state, trigger)) || isReleaseOfIsolated)
                    {
                        continue;
                    }

                    bool accepted = HostTransitions.TryResolve(state, trigger, HostState.Infected, out HostState next);

                    Assert.That(accepted, Is.False, $"{state} + {trigger}");
                    Assert.That(next, Is.EqualTo(state), $"{state} + {trigger}");
                }
            }
        }

        [Test]
        public void TryResolve_ReleaseOfAnIsolatedHost_GoesBackToTheStateItHadBefore()
        {
            foreach (HostState before in AllStates)
            {
                if (before == HostState.Isolated)
                {
                    continue;
                }

                bool accepted = HostTransitions.TryResolve(HostState.Isolated, HostTrigger.Release, before, out HostState next);

                Assert.That(accepted, Is.True, $"before {before}");
                Assert.That(next, Is.EqualTo(before), $"before {before}");
            }
        }

        [Test]
        public void TryResolve_ReleaseOfAHostThatIsNotIsolated_IsRefused()
        {
            foreach (HostState state in AllStates)
            {
                if (state == HostState.Isolated)
                {
                    continue;
                }

                Assert.That(HostTransitions.TryResolve(state, HostTrigger.Release, HostState.Healthy, out _), Is.False, state.ToString());
            }
        }

        [Test]
        public void TryResolve_AnEncryptedHost_CanOnlyBeIsolatedOrCleaned()
        {
            foreach (HostTrigger trigger in AllTriggers)
            {
                bool accepted = HostTransitions.TryResolve(HostState.Encrypted, trigger, HostState.Healthy, out _);

                Assert.That(accepted, Is.EqualTo(trigger == HostTrigger.Isolate || trigger == HostTrigger.Clean), trigger.ToString());
            }
        }

        [Test]
        public void TryResolve_UnknownState_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => HostTransitions.TryResolve((HostState)99, HostTrigger.Infect, HostState.Healthy, out _));
        }

        [Test]
        public void TryResolve_UnknownTrigger_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => HostTransitions.TryResolve(HostState.Healthy, (HostTrigger)99, HostState.Healthy, out _));
        }
    }
}
