namespace Cybertrap.Simulation.Hosts
{
    /// <summary>A captured <see cref="HostTable"/>: one byte per host, which keeps a save of 3,000 hosts small.</summary>
    public sealed class HostTableState
    {
        public byte[] States { get; set; }

        public byte[] StatesBeforeIsolation { get; set; }
    }
}
