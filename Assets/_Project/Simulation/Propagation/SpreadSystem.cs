using System;
using Cybertrap.Core.Loop;
using Cybertrap.Core.Model;
using Cybertrap.Core.Propagation;
using Cybertrap.Core.Randomness;
using Cybertrap.Simulation.Hosts;

namespace Cybertrap.Simulation.Propagation
{
    /// <summary>
    /// The spread of the attack (US08, record 0006). Every tick, each healthy host that can be reached
    /// draws once: p = 1 - exp(-force x period). An EDR weakens the force on its host.
    /// </summary>
    public sealed class SpreadSystem : ISimulationSystem
    {
        private readonly ItModel _model;
        private readonly PropagationSettings _settings;
        private readonly IHostStates _hosts;
        private readonly HostAutomaton _automaton;
        private readonly CompromiseSystem _compromise;
        private readonly SpreadForce _force;
        private readonly long _stepsPerTick;
        private readonly long _deploymentDelaySteps;

        public SpreadSystem(
            ItModel model, PropagationSettings settings, int stepsPerGameSecond, IHostStates hosts,
            HostAutomaton automaton, LinkStates links, CompromiseSystem compromise)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _hosts = hosts ?? throw new ArgumentNullException(nameof(hosts));
            _automaton = automaton ?? throw new ArgumentNullException(nameof(automaton));
            _compromise = compromise ?? throw new ArgumentNullException(nameof(compromise));
            _force = new SpreadForce(model, settings, links ?? throw new ArgumentNullException(nameof(links)));
            _stepsPerTick = (long)settings.TickPeriodGameSeconds * stepsPerGameSecond;
            _deploymentDelaySteps = (long)settings.DomainDeploymentDelayGameSeconds * stepsPerGameSecond;
        }

        public void Step(in StepContext context)
        {
            if (context.Step % _stepsPerTick != 0)
            {
                return;
            }

            _force.Update(_hosts, _compromise, context.Step, _deploymentDelaySteps);
            Draw(context.Random);
        }

        private void Draw(SimRandom random)
        {
            double minutes = _settings.TickPeriodGameSeconds / PropagationConstants.SecondsPerMinute;
            for (int i = 0; i < _model.Hosts.Count; i++)
            {
                HostState state = _hosts.StateOf(i);
                if (state != HostState.Healthy && state != HostState.Suspect)
                {
                    continue;
                }

                Host host = _model.Hosts[i];
                double force = _force.On(host) * (host.HasEdr ? _settings.EdrRateFactor : 1);
                if (force > 0 && random.Chance(1 - Math.Exp(-force * minutes)))
                {
                    _automaton.TryApply(i, HostTrigger.Infect);
                }
            }
        }
    }
}
