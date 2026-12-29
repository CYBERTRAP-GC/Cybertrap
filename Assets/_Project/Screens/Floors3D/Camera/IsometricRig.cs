using Cybertrap.UI.Theme;
using UnityEngine;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>
    /// Orthographic isometric camera of the floors (US16): quarter turns, wheel zoom about the cursor, drag,
    /// focus on a desk. It moves on unscaled time: the trainer's pause does not freeze the view.
    /// </summary>
    public sealed class IsometricRig : MonoBehaviour
    {
        [SerializeField] private UITheme _theme;
        [SerializeField] private Camera _camera;
        [SerializeField] private Light _sun;

        private FloorSite _site;
        private int _quarterTurns;
        private float _yaw;
        private Vector3 _focus;
        private Vector3 _targetFocus;
        private float _size;
        private float _targetSize;
        private bool _isWholeFloor;

        public FloorSite Site => _site;

        /// <summary>True until the player zooms or drags: the floor then stays fitted to the window.</summary>
        public bool IsWholeFloor => _isWholeFloor;

        private FloorCameraStyle Style => _theme.Floors.Camera;

        public void Initialize(UITheme theme, Camera view, Light sun)
        {
            _theme = theme;
            _camera = view;
            _sun = sun;
        }

        /// <summary>Jumps to the whole floor of a site, seen from the current side.</summary>
        public void Show(FloorSite site)
        {
            _site = site;
            FrameFloor();
            Snap();
        }

        public void Turn(int quarters) => _quarterTurns += quarters;

        public void FrameFloor()
        {
            _isWholeFloor = true;
            _targetFocus = _site.Center;
            _targetSize = FloorSize();
        }

        public void FocusOn(Vector3 floorPoint)
        {
            _isWholeFloor = false;
            _targetFocus = floorPoint + Vector3.up * Style.DeskFocusHeight;
            _targetSize = Style.DeskHalfHeight;
        }

        /// <summary>Wheel notches, positive to come closer. The floor point under the cursor stays under it.</summary>
        public void Scroll(float notches, Vector2 screenPoint)
        {
            var floorSize = FloorSize();
            var size = IsometricFraming.Zoomed(_targetSize, notches, Style.ZoomStep, Style.DeskHalfHeight, floorSize);
            if (Mathf.Approximately(size, floorSize))
            {
                FrameFloor();
                return;
            }

            var ray = _camera.ScreenPointToRay(screenPoint);
            if (new Plane(Vector3.up, _targetFocus).Raycast(ray, out var distance))
            {
                var about = IsometricFraming.ZoomAbout(_targetFocus, ray.GetPoint(distance), _targetSize, size);
                _targetFocus = IsometricFraming.Inside(about, _site.Center, _site.RoomSize);
            }

            _isWholeFloor = false;
            _targetSize = size;
        }

        /// <summary>The floor follows the pointer, at once: a drag that lags feels loose.</summary>
        public void Pan(Vector2 pixels)
        {
            if (_isWholeFloor || pixels == Vector2.zero)
            {
                return;
            }

            var unitsPerPixel = 2f * _size / _camera.pixelHeight;
            var panned = IsometricFraming.Panned(_targetFocus, pixels, unitsPerPixel, Style.Pitch, _yaw);
            _targetFocus = IsometricFraming.Inside(panned, _site.Center, _site.RoomSize);
            _focus = _targetFocus;
            Apply();
        }

        /// <summary>Ends every movement at once: site changes, and a window that changed size.</summary>
        public void Snap()
        {
            Refit();
            _yaw = TargetYaw();
            _focus = _targetFocus;
            _size = _targetSize;
            Apply();
        }

        public void Advance(float seconds)
        {
            if (_site == null)
            {
                return;
            }

            Refit();
            _yaw = Mathf.MoveTowards(_yaw, TargetYaw(), IsometricFraming.QuarterTurn * seconds / Style.TurnSeconds);
            var share = 1f - Mathf.Exp(-Style.FollowRate * seconds);
            _focus = Vector3.Lerp(_focus, _targetFocus, share);
            _size = Mathf.Lerp(_size, _targetSize, share);
            Apply();
        }

        // The fit of the whole floor depends on the window and on the side looked from.
        private void Refit()
        {
            if (_isWholeFloor)
            {
                _targetFocus = _site.Center;
                _targetSize = FloorSize();
            }
        }

        private float TargetYaw() => Style.BaseYaw + _quarterTurns * IsometricFraming.QuarterTurn;

        private float FloorSize() => IsometricFraming.FitHalfHeight(_site.RoomSize, Style.Pitch, TargetYaw(),
            _camera.aspect, Style.FitMargin);

        private void Apply()
        {
            var rotation = Quaternion.Euler(Style.Pitch, _yaw, 0f);
            _camera.transform.SetPositionAndRotation(_focus + rotation * Vector3.back * Style.Distance, rotation);
            _camera.orthographicSize = _size;
            _sun.transform.rotation = Quaternion.Euler(Style.SunPitch, _yaw + Style.SunYawOffset, 0f);
            _site.Face(_yaw);
        }

        private void LateUpdate() => Advance(Time.unscaledDeltaTime);
    }
}
