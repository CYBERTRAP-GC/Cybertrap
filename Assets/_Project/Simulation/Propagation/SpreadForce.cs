using System.Collections.Generic;
using Cybertrap.Core.Model;
using Cybertrap.Core.Propagation;

namespace Cybertrap.Simulation.Propagation
{
    /// <summary>
    /// How hard the attack pushes on a host right now, per game minute: each way into its VLAN weighed
    /// by the share of the source VLAN the attacker holds, plus the deployment by a domain controller.
    /// </summary>
    internal sealed class SpreadForce
    {
        private readonly ItModel _model;
        private readonly PropagationSettings _settings;
        private readonly LinkStates _links;
        private readonly SpreadMap _map;
        private readonly int[] _vlanSizes;
        private readonly int[] _vlanHeld;
        private readonly double[] _vlanForces;
        private readonly List<Host> _deployers = new List<Host>();
        private readonly List<Host> _domainControllers = new List<Host>();

        public SpreadForce(ItModel model, PropagationSettings settings, LinkStates links)
        {
            _model = model;
            _settings = settings;
            _links = links;
            _map = new SpreadMap(model, settings.Rates);
            _vlanSizes = new int[model.Vlans.Count];
            _vlanHeld = new int[model.Vlans.Count];
            _vlanForces = new double[model.Vlans.Count];
            foreach (Host host in model.Hosts)
            {
                _vlanSizes[host.VlanIndex]++;
                if (host.Role == HostRole.DomainController)
                {
                    _domainControllers.Add(host);
                }
            }
        }

        /// <summary>Takes a picture of who is held, before anything new is drawn.</summary>
        public void Update(IHostStates hosts, CompromiseSystem compromise, long step, long deploymentDelaySteps)
        {
            CountHeld(hosts);
            FindDeployers(hosts, compromise, step, deploymentDelaySteps);
            for (int vlan = 0; vlan < _vlanForces.Length; vlan++)
            {
                _vlanForces[vlan] = Sum(vlan, null);
            }
        }

        public double On(Host host)
        {
            return host.ReachFromVlans.Count == 0
                ? _vlanForces[host.VlanIndex]
                : Sum(host.VlanIndex, host.ReachFromVlans);
        }

        private static bool Holds(HostState state)
        {
            return state == HostState.Infected || state == HostState.Encrypted;
        }

        private void CountHeld(IHostStates hosts)
        {
            System.Array.Clear(_vlanHeld, 0, _vlanHeld.Length);
            for (int i = 0; i < _model.Hosts.Count; i++)
            {
                if (Holds(hosts.StateOf(i)))
                {
                    _vlanHeld[_model.Hosts[i].VlanIndex]++;
                }
            }
        }

        // An isolated domain controller is in neither state, so it deploys nothing.
        private void FindDeployers(IHostStates hosts, CompromiseSystem compromise, long step, long delaySteps)
        {
            _deployers.Clear();
            foreach (Host controller in _domainControllers)
            {
                long since = compromise.HeldSince(controller.Index);
                if (since > 0 && step - since >= delaySteps && Holds(hosts.StateOf(controller.Index)))
                {
                    _deployers.Add(controller);
                }
            }
        }

        /// <param name="onlyFrom">The VLANs that can reach the host, or null when the flows decide.</param>
        private double Sum(int vlan, IReadOnlyList<int> onlyFrom)
        {
            double force = 0;
            foreach (Inflow inflow in _map.InflowsOf(vlan))
            {
                int source = inflow.SourceVlan;
                if (_vlanHeld[source] > 0 && Allows(onlyFrom, source) && inflow.IsOpen(_links))
                {
                    force += inflow.Rate * _vlanHeld[source] / _vlanSizes[source];
                }
            }

            if (IsDeployedOn(_model.Vlans[vlan].SiteIndex, onlyFrom))
            {
                force += _settings.Rates.DomainDeployment;
            }

            return force;
        }

        private bool IsDeployedOn(int site, IReadOnlyList<int> onlyFrom)
        {
            foreach (Host controller in _deployers)
            {
                if (Allows(onlyFrom, controller.VlanIndex) && _map.Reaches(controller.SiteIndex, site, _links))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool Allows(IReadOnlyList<int> onlyFrom, int vlan)
        {
            if (onlyFrom == null)
            {
                return true;
            }

            for (int i = 0; i < onlyFrom.Count; i++)
            {
                if (onlyFrom[i] == vlan)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
