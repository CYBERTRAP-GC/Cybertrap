using Cybertrap.Screens.NetworkMap.Navigation;
using UnityEngine;

namespace Cybertrap.Screens.NetworkMap.View
{
    /// <summary>
    /// The map is drawn once, in four layers that are shown or hidden by the detail level: zooming
    /// never rebuilds anything, it only switches layers on and off.
    /// </summary>
    internal sealed class DetailLayers
    {
        public DetailLayers(Transform root)
        {
            Always = NewLayer(root, nameof(Always));
            GroupOnly = NewLayer(root, nameof(GroupOnly));
            Equipment = NewLayer(root, nameof(Equipment));
            VlanDetail = NewLayer(root, nameof(VlanDetail));
        }

        /// <summary>Sites and VPN links, at every level.</summary>
        public Transform Always { get; }

        /// <summary>The summary of each site, only when the whole group is shown.</summary>
        public Transform GroupOnly { get; }

        /// <summary>Devices, head office VLANs, host blocks and LAN links, from the equipment level down.</summary>
        public Transform Equipment { get; }

        /// <summary>Subnets, server roles and the VLAN boxes of branch sites, at the VLAN level.</summary>
        public Transform VlanDetail { get; }

        public void Show(DetailLevel level)
        {
            GroupOnly.gameObject.SetActive(level == DetailLevel.Group);
            // Relies on the order of DetailLevel, pinned by DetailLevelSelectorTests.
            Equipment.gameObject.SetActive(level >= DetailLevel.Equipment);
            VlanDetail.gameObject.SetActive(level == DetailLevel.Vlan);
        }

        private static Transform NewLayer(Transform root, string name)
        {
            var layer = new GameObject(name).transform;
            layer.SetParent(root, false);
            return layer;
        }
    }
}
