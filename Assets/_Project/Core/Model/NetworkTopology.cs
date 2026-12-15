using System.Collections.Generic;

namespace Cybertrap.Core.Model
{
    public sealed class NetworkTopology
    {
        public NetworkTopology(
            IReadOnlyList<Device> devices, IReadOnlyList<NetworkLink> links, IReadOnlyList<Route> routes)
        {
            Devices = devices;
            Links = links;
            Routes = routes;
        }

        public IReadOnlyList<Device> Devices { get; }
        public IReadOnlyList<NetworkLink> Links { get; }
        public IReadOnlyList<Route> Routes { get; }
    }
}
