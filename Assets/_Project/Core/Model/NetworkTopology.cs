using System.Collections.Generic;

namespace Cybertrap.Core.Model
{
    public sealed class NetworkTopology
    {
        public NetworkTopology(
            IReadOnlyList<Device> devices, IReadOnlyList<NetworkLink> links, IReadOnlyList<Route> routes,
            IReadOnlyList<InterSiteFlow> interSiteFlows)
        {
            Devices = devices;
            Links = links;
            Routes = routes;
            InterSiteFlows = interSiteFlows;
        }

        public IReadOnlyList<Device> Devices { get; }
        public IReadOnlyList<NetworkLink> Links { get; }
        public IReadOnlyList<Route> Routes { get; }
        public IReadOnlyList<InterSiteFlow> InterSiteFlows { get; }
    }
}
