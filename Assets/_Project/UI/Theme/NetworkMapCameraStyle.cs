using System;
using UnityEngine;

namespace Cybertrap.UI.Theme
{
    /// <summary>How the Network screen camera moves, and when it shows more detail.</summary>
    [Serializable]
    public sealed class NetworkMapCameraStyle
    {
        [Tooltip("Room left around the map when it is shown whole, as a fraction of its size.")]
        [SerializeField] private float _fitMargin;

        [Tooltip("Closest zoom, as a fraction of the zoom that shows the whole map.")]
        [SerializeField] private float _minZoomRatio;

        [Tooltip("Farthest zoom, as a multiple of the zoom that shows the whole map.")]
        [SerializeField] private float _maxZoomRatio;

        [Tooltip("Zoom change for one wheel notch or one key press (1.2 means 20 % closer).")]
        [SerializeField] private float _zoomStep;

        [Tooltip("Keyboard pan speed, in screen heights per second.")]
        [SerializeField] private float _keyboardPanSpeed;

        [Tooltip("Below this zoom ratio the devices and VLANs show up.")]
        [SerializeField] private float _equipmentLevelZoomRatio;

        [Tooltip("Below this zoom ratio the hosts of each VLAN show up.")]
        [SerializeField] private float _vlanLevelZoomRatio;

        public float FitMargin => _fitMargin;
        public float MinZoomRatio => _minZoomRatio;
        public float MaxZoomRatio => _maxZoomRatio;
        public float ZoomStep => _zoomStep;
        public float KeyboardPanSpeed => _keyboardPanSpeed;
        public float EquipmentLevelZoomRatio => _equipmentLevelZoomRatio;
        public float VlanLevelZoomRatio => _vlanLevelZoomRatio;
    }
}
