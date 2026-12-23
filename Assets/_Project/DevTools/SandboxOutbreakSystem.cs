using Cybertrap.Core.Loop;
using Cybertrap.Simulation.Hosts;

namespace Cybertrap.DevTools
{
    /// <summary>
    /// A stand-in for propagation: every few steps it tries to infect a random host through the host
    /// automaton, drawing from the seeded generator. A host that is already infected refuses, so no event.
    /// Same seed, same hosts at the same steps: reset the sandbox and watch the events repeat.
    /// </summary>
    internal sealed class SandboxOutbreakSystem : ISimulationSystem
    {
        // Demo values, not game data.
        public const int HostCount = 8;
        private const int StepsBetweenInfections = 4;

        private readonly HostAutomaton _automaton;

        public SandboxOutbreakSystem(HostAutomaton automaton)
        {
            _automaton = automaton;
        }

        public void Step(in StepContext context)
        {
            if (context.Step % StepsBetweenInfections != 0)
            {
                return;
            }

            int host = context.Random.NextInt(HostCount);
            _automaton.TryApply(host, HostTrigger.Infect);
        }
    }
}
