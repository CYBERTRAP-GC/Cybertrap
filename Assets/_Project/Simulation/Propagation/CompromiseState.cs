namespace Cybertrap.Simulation.Propagation
{
    /// <summary>The timers of the compromised hosts, one value per host, in steps.</summary>
    public sealed class CompromiseState
    {
        public long[] HeldSince { get; set; }

        public long[] EncryptAt { get; set; }

        public long[] DetectAt { get; set; }
    }
}
