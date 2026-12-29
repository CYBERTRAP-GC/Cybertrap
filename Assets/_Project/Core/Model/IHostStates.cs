namespace Cybertrap.Core.Model
{
    /// <summary>
    /// The read side of the host table: what a screen or a system outside the host automaton may ask.
    /// A host is a row in an array, never an object, so this is all indexes. Only the automaton changes a state.
    /// </summary>
    public interface IHostStates
    {
        /// <summary>The number of hosts, the same as in the IT model.</summary>
        int Count { get; }

        /// <summary>The state of a host, by its index in the IT model.</summary>
        HostState StateOf(int hostIndex);

        /// <summary>What an isolated host goes back to when released; healthy for any other host.</summary>
        HostState StateBeforeIsolation(int hostIndex);
    }
}
