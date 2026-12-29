namespace Cybertrap.Core.Propagation
{
    /// <summary>How fast the attack passes, per game minute, for each way it can take (record 0006).</summary>
    public readonly struct SpreadRates
    {
        public SpreadRates(double sameVlan, double allowedFlow, double interSiteFlow, double domainDeployment)
        {
            SameVlan = sameVlan;
            AllowedFlow = allowedFlow;
            InterSiteFlow = interSiteFlow;
            DomainDeployment = domainDeployment;
        }

        public double SameVlan { get; }

        public double AllowedFlow { get; }

        public double InterSiteFlow { get; }

        public double DomainDeployment { get; }
    }
}
