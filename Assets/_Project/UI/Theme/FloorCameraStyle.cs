using System;
using UnityEngine;

namespace Cybertrap.UI.Theme
{
    /// <summary>How the camera of the 3D floors looks and moves (US16). Angles in degrees, sizes in meters.</summary>
    [Serializable]
    public sealed class FloorCameraStyle
    {
        [SerializeField] private float _pitch = 30f;
        [SerializeField] private float _baseYaw = 45f;
        [SerializeField] private float _distance = 60f;

        [Tooltip("Room left around the floor when it is shown whole, as a fraction of its size.")]
        [SerializeField] private float _fitMargin = 0.03f;

        [Tooltip("Half height of the view at the closest zoom, on one desk.")]
        [SerializeField] private float _deskHalfHeight = 2.6f;

        [SerializeField] private float _deskFocusHeight = 0.8f;

        [Tooltip("Zoom change for one wheel notch (1.2 means 20 % closer).")]
        [SerializeField] private float _zoomStep = 1.18f;

        [SerializeField] private float _turnSeconds = 0.35f;
        [SerializeField] private float _followRate = 12f;

        [Tooltip("Keyboard pan speed, in screen heights per second.")]
        [SerializeField] private float _keyboardPanSpeed = 0.9f;

        [SerializeField] private float _sunPitch = 50f;

        [Tooltip("The sun turns with the camera by this offset, so that walls are lit the same from each side.")]
        [SerializeField] private float _sunYawOffset = 15f;

        public float Pitch => _pitch;

        public float BaseYaw => _baseYaw;

        public float Distance => _distance;

        public float FitMargin => _fitMargin;

        public float DeskHalfHeight => _deskHalfHeight;

        public float DeskFocusHeight => _deskFocusHeight;

        public float ZoomStep => _zoomStep;

        public float TurnSeconds => _turnSeconds;

        public float FollowRate => _followRate;

        public float KeyboardPanSpeed => _keyboardPanSpeed;

        public float SunPitch => _sunPitch;

        public float SunYawOffset => _sunYawOffset;
    }
}
