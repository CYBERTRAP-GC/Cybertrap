namespace Cybertrap.Simulation.Hosts
{
    /// <summary>
    /// What can happen to a host. A system or a command asks for a trigger, never for a target state:
    /// the automaton decides whether the host accepts it and where it goes.
    /// </summary>
    public enum HostTrigger
    {
        /// <summary>A signal makes the host suspect (an alert, an odd log line). It may still be a false positive.</summary>
        Flag,

        /// <summary>The suspicion is dismissed (a false positive).</summary>
        Clear,

        /// <summary>The attacker compromises the host.</summary>
        Infect,

        /// <summary>The cryptolocker encrypts the host.</summary>
        Encrypt,

        /// <summary>The player cuts the host off the network.</summary>
        Isolate,

        /// <summary>The player reconnects an isolated host. It is as it was when it was cut off.</summary>
        Release,

        /// <summary>The host is cleaned: reset, or restored from a backup.</summary>
        Clean,
    }
}
