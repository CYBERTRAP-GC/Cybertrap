using Cybertrap.Core.Model;
using Cybertrap.Core.Text;
using Cybertrap.Screens.NetworkMap.Layout;

namespace Cybertrap.Screens.NetworkMap.Labels
{
    /// <summary>
    /// The texts written on the map. Names from the model (hosts, devices, desks, subnets) are content
    /// and shown as they are; everything else goes through the text table.
    /// </summary>
    public sealed class NetworkMapLabels
    {
        private readonly ItModel _model;
        private readonly TextTable _texts;

        public NetworkMapLabels(ItModel model, TextTable texts)
        {
            _model = model;
            _texts = texts;
        }

        public string SiteTitle(int siteIndex)
        {
            return _texts.Get(_model.Sites[siteIndex].NameKey);
        }

        public string SiteSummary(int siteIndex)
        {
            int vlans = 0;
            foreach (Vlan vlan in _model.Vlans)
            {
                vlans += vlan.SiteIndex == siteIndex ? 1 : 0;
            }

            int workstations = 0;
            int servers = 0;
            foreach (Host host in _model.Hosts)
            {
                bool here = host.SiteIndex == siteIndex;
                bool workstation = host.Role == HostRole.Workstation;
                workstations += here && workstation ? 1 : 0;
                servers += here && !workstation ? 1 : 0;
            }

            return _texts.Format(
                NetworkMapTextKeys.SiteSummary,
                vlans,
                _texts.Format(NetworkMapTextKeys.ForHostCount(workstations), workstations),
                _texts.Format(NetworkMapTextKeys.ForServerCount(servers), servers));
        }

        public string VlanTitle(int vlanIndex)
        {
            Vlan vlan = _model.Vlans[vlanIndex];
            return _texts.Format(NetworkMapTextKeys.VlanTitle, vlan.Tag, _texts.Get(NetworkMapTextKeys.ForVlanKind(vlan.Kind)));
        }

        public string VlanSubnet(int vlanIndex)
        {
            return _model.Vlans[vlanIndex].Subnet;
        }

        public string DeviceName(int deviceIndex)
        {
            return _model.Network.Devices[deviceIndex].Id;
        }

        public string DeviceKind(int deviceIndex)
        {
            return _texts.Get(NetworkMapTextKeys.ForDeviceKind(_model.Network.Devices[deviceIndex].Kind));
        }

        public string HostBlockTitle(HostBlock block)
        {
            return block.Kind == HostBlockKind.WorkstationGroup
                ? _model.Desks[block.DeskIndex].Id
                : _model.Hosts[block.FirstHostIndex].Id;
        }

        public string HostBlockDetail(HostBlock block)
        {
            return block.Kind == HostBlockKind.WorkstationGroup
                ? _texts.Format(NetworkMapTextKeys.ForHostCount(block.HostCount), block.HostCount)
                : _texts.Get(NetworkMapTextKeys.ForHostRole(_model.Hosts[block.FirstHostIndex].Role));
        }
    }
}
