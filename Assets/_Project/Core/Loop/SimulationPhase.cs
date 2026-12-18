namespace Cybertrap.Core.Loop
{
    /// <summary>
    /// The phases of a simulation step, in the order they run. This enum is the one place the order is
    /// written (architecture page, "Time and the simulation step"): a system joins a phase, and the
    /// loop runs the phases top to bottom. Events are not a phase: the loop delivers them last, always.
    /// Reordering or adding a phase changes every replay, so the order is checked by a test.
    /// </summary>
    public enum SimulationPhase
    {
        /// <summary>Finish queued actions.</summary>
        ActionQueue,

        /// <summary>Attacker decisions.</summary>
        Attacker,

        /// <summary>Propagation.</summary>
        Propagation,

        /// <summary>Scenario triggers.</summary>
        ScenarioTriggers,

        /// <summary>Economy.</summary>
        Economy,
    }
}
