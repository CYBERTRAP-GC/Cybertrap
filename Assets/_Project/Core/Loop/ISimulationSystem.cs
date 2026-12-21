namespace Cybertrap.Core.Loop
{
    /// <summary>One part of the simulation (propagation, attacker, economy...) that does its work once per step.</summary>
    public interface ISimulationSystem
    {
        /// <summary>
        /// Runs once per step, in the phase the system was added to. It changes only its own state,
        /// tells the others through events, and asks for changes to the world through commands.
        /// </summary>
        void Step(in StepContext context);
    }
}
