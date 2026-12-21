using Cybertrap.Core.Events;
using Cybertrap.Core.Loop;
using Cybertrap.Core.Model;

namespace Cybertrap.DevTools
{
    /// <summary>
    /// A stand-in for propagation: every few steps it infects a random host, drawing from the seeded
    /// generator. Same seed, same hosts at the same steps: reset the sandbox and watch the events repeat.
    /// </summary>
    internal sealed class SandboxOutbreakSystem : ISimulationSystem
    {
        // Demo values, not game data.
        private const int HostCount = 8;
        private const int StepsBetweenInfections = 4;

        public void Step(in StepContext context)
        {
            if (context.Step % StepsBetweenInfections != 0)
            {
                return;
            }

            int host = context.Random.NextInt(HostCount);
            context.Events.Publish(new HostStateChanged(host, HostState.Healthy, HostState.Infected));
        }
    }
}
