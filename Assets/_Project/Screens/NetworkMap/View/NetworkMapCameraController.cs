using System;
using Cybertrap.Screens.NetworkMap.Navigation;
using Cybertrap.UI.Theme;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Cybertrap.Screens.NetworkMap.View
{
    /// <summary>
    /// Moves the orthographic camera of the Network screen: wheel to zoom around the cursor, drag or
    /// arrow keys to pan, F or Home to see the whole map, + and - to zoom on the centre. The rules are in
    /// <see cref="MapViewport"/>; this class only reads the input and moves the camera. Camera moves are
    /// presentation, so they use frame time, never the game clock.
    /// </summary>
    internal sealed class NetworkMapCameraController : MonoBehaviour
    {
        private Camera _camera;
        private NetworkMapCameraStyle _style;
        private DetailLevelSelector _levels;
        private Rect _worldBounds;
        private MapViewport _viewport;
        private ViewState _view;
        private float _aspect;
        private DetailLevel _level;
        private bool _isDragging;

        public event Action<DetailLevel> LevelChanged;

        public DetailLevel Level => _level;

        public void Init(Camera targetCamera, NetworkMapCameraStyle style, Rect worldBounds)
        {
            _camera = targetCamera;
            _style = style;
            _worldBounds = worldBounds;
            _levels = NetworkMapThemeSettings.DetailLevels(style);
            _camera.orthographic = true;
            RebuildViewport();
            _view = _viewport.Fit();
            Apply(true);
        }

        private void Update()
        {
            if (_camera == null)
            {
                return;
            }

            if (!Mathf.Approximately(_camera.aspect, _aspect))
            {
                RebuildViewport();
                _view = _viewport.Keep(_view);
            }

            ReadKeyboard(Keyboard.current);
            ReadMouse(Mouse.current);
            Apply(false);
        }

        private void RebuildViewport()
        {
            _aspect = _camera.aspect;
            _viewport = new MapViewport(
                _worldBounds.xMin, _worldBounds.yMin, _worldBounds.xMax, _worldBounds.yMax, _aspect,
                _style.FitMargin, _style.MinZoomRatio, _style.MaxZoomRatio);
        }

        private void ReadKeyboard(Keyboard keyboard)
        {
            if (keyboard == null)
            {
                return;
            }

            if (keyboard.fKey.wasPressedThisFrame || keyboard.homeKey.wasPressedThisFrame)
            {
                _view = _viewport.Fit();
            }

            if (keyboard.numpadPlusKey.wasPressedThisFrame || keyboard.equalsKey.wasPressedThisFrame)
            {
                _view = _viewport.Zoom(_view, _style.ZoomStep, _view.CenterX, _view.CenterY);
            }

            if (keyboard.numpadMinusKey.wasPressedThisFrame || keyboard.minusKey.wasPressedThisFrame)
            {
                _view = _viewport.Zoom(_view, 1f / _style.ZoomStep, _view.CenterX, _view.CenterY);
            }

            Vector2 direction = KeyboardDirection(keyboard);
            float step = _style.KeyboardPanSpeed * 2f * _view.HalfHeight * Time.unscaledDeltaTime;
            _view = _viewport.Pan(_view, direction.x * step, direction.y * step);
        }

        // Key positions, not letters: W A S D are Z Q S D on a French keyboard.
        private static Vector2 KeyboardDirection(Keyboard keyboard)
        {
            float x = Axis(keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed,
                keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed);
            float y = Axis(keyboard.upArrowKey.isPressed || keyboard.wKey.isPressed,
                keyboard.downArrowKey.isPressed || keyboard.sKey.isPressed);
            return new Vector2(x, y);
        }

        private static float Axis(bool positive, bool negative)
        {
            return (positive ? 1f : 0f) - (negative ? 1f : 0f);
        }

        private void ReadMouse(Mouse mouse)
        {
            if (mouse == null)
            {
                return;
            }

            // Outside the camera's part of the window, the pointer belongs to the shared interface.
            Vector2 position = mouse.position.ReadValue();
            bool isOnMap = _camera.pixelRect.Contains(position);
            if (isOnMap)
            {
                ReadWheel(mouse, position);
            }

            ReadDrag(mouse, isOnMap);
        }

        private void ReadWheel(Mouse mouse, Vector2 position)
        {
            float scroll = mouse.scroll.ReadValue().y;
            if (scroll != 0f)
            {
                Vector3 anchor = _camera.ScreenToWorldPoint(position);
                float factor = scroll > 0f ? _style.ZoomStep : 1f / _style.ZoomStep;
                _view = _viewport.Zoom(_view, factor, anchor.x, anchor.y);
            }
        }

        // The right button stays free for the context menu of the GDD (part 5).
        private void ReadDrag(Mouse mouse, bool isOnMap)
        {
            if (mouse.leftButton.wasPressedThisFrame || mouse.middleButton.wasPressedThisFrame)
            {
                _isDragging = isOnMap;
            }

            if (_isDragging && (mouse.leftButton.isPressed || mouse.middleButton.isPressed))
            {
                Vector2 delta = mouse.delta.ReadValue();
                float unitsPerPixel = 2f * _view.HalfHeight / _camera.pixelHeight;
                _view = _viewport.Pan(_view, -delta.x * unitsPerPixel, -delta.y * unitsPerPixel);
            }
        }

        private void Apply(bool force)
        {
            Transform cameraTransform = _camera.transform;
            cameraTransform.position = new Vector3(_view.CenterX, _view.CenterY, -NetworkMapConstants.CameraDistance);
            _camera.orthographicSize = _view.HalfHeight;

            DetailLevel level = _levels.Select(_viewport.ZoomRatio(_view));
            if (force || level != _level)
            {
                _level = level;
                LevelChanged?.Invoke(level);
            }
        }
    }
}
