using System;

namespace Cybertrap.Screens.NetworkMap.Navigation
{
    /// <summary>
    /// Picks the detail level from the zoom. The zoom ratio is the visible height divided by the height
    /// that shows the whole map: 1 is the whole group, smaller is closer.
    /// </summary>
    public sealed class DetailLevelSelector
    {
        public DetailLevelSelector(float equipmentLevelZoomRatio, float vlanLevelZoomRatio)
        {
            if (!(vlanLevelZoomRatio > 0f) || !(equipmentLevelZoomRatio > vlanLevelZoomRatio))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(equipmentLevelZoomRatio), "Need 0 < VLAN level ratio < equipment level ratio.");
            }

            EquipmentLevelZoomRatio = equipmentLevelZoomRatio;
            VlanLevelZoomRatio = vlanLevelZoomRatio;
        }

        public float EquipmentLevelZoomRatio { get; }
        public float VlanLevelZoomRatio { get; }

        public DetailLevel Select(float zoomRatio)
        {
            if (zoomRatio < VlanLevelZoomRatio)
            {
                return DetailLevel.Vlan;
            }

            return zoomRatio < EquipmentLevelZoomRatio ? DetailLevel.Equipment : DetailLevel.Group;
        }
    }
}
