namespace Cybertrap.Core.Model
{
    /// <summary>The health of a host during the crisis (GDD, US08 and US17). The transitions are the host automaton's (T020).</summary>
    public enum HostState
    {
        Healthy,
        Suspect,
        Infected,
        Encrypted,
        Isolated,
    }
}
