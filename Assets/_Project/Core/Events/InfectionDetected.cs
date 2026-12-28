namespace Cybertrap.Core.Events
{
    /// <summary>A security tool noticed that a host is infected, some time after it was.</summary>
    public readonly struct InfectionDetected : IGameEvent
    {
        public InfectionDetected(int hostIndex)
        {
            HostIndex = hostIndex;
        }

        public int HostIndex { get; }
    }
}
