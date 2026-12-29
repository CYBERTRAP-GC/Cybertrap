using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>
    /// Reads the mouse and keyboard of the floors screen. Keys are read by position, so the turn keys are
    /// A and E on a French keyboard. It only says what the player asked; the screen decides what to do.
    /// </summary>
    internal sealed class FloorsInput
    {
        private readonly Func<Vector2, bool> _isOnFloor;
        private Vector2 _pressedAt;
        private bool _isPressed;
        private bool _isDragging;

        /// <param name="isOnFloor">False where the pointer belongs to the interface or to the shell.</param>
        public FloorsInput(Func<Vector2, bool> isOnFloor)
        {
            _isOnFloor = isOnFloor;
        }

        /// <summary>Quarter turns asked: -1 or +1.</summary>
        public event Action<int> Turned;

        public event Action WholeFloorAsked;

        public event Action SelectionCleared;

        /// <summary>Sites to go through (Tab): +1 for the next one, -1 with Shift.</summary>
        public event Action<int> SiteStepped;

        /// <summary>A key that the interface also reads to move its focus: Tab or a pan key.</summary>
        public event Action NavigationKeyUsed;

        /// <summary>Wheel notch (+1 to come closer) and pointer position.</summary>
        public event Action<float, Vector2> Scrolled;

        /// <summary>Pixels the floor was dragged by.</summary>
        public event Action<Vector2> Dragged;

        public event Action<Vector2> Clicked;

        /// <param name="keyboardStep">Pixels the arrow keys move the floor by during this frame.</param>
        public void Read(Mouse mouse, Keyboard keyboard, float keyboardStep)
        {
            if (keyboard != null)
            {
                ReadKeyboard(keyboard, keyboardStep);
            }

            if (mouse != null)
            {
                ReadMouse(mouse);
            }
        }

        private void ReadKeyboard(Keyboard keyboard, float step)
        {
            if (keyboard.qKey.wasPressedThisFrame)
            {
                Turned?.Invoke(-1);
            }

            if (keyboard.eKey.wasPressedThisFrame)
            {
                Turned?.Invoke(1);
            }

            if (keyboard.fKey.wasPressedThisFrame || keyboard.homeKey.wasPressedThisFrame)
            {
                WholeFloorAsked?.Invoke();
            }

            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                SelectionCleared?.Invoke();
            }

            // With Alt it belongs to the window switcher of the system.
            if (keyboard.tabKey.wasPressedThisFrame && !keyboard.altKey.isPressed)
            {
                NavigationKeyUsed?.Invoke();
                SiteStepped?.Invoke(keyboard.shiftKey.isPressed ? -1 : 1);
            }

            var x = Axis(keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed,
                keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed);
            var y = Axis(keyboard.upArrowKey.isPressed || keyboard.wKey.isPressed,
                keyboard.downArrowKey.isPressed || keyboard.sKey.isPressed);
            if (x != 0f || y != 0f)
            {
                NavigationKeyUsed?.Invoke();
                // The view goes where the arrow points, so the floor is dragged the other way.
                Dragged?.Invoke(new Vector2(-x, -y) * step);
            }
        }

        private static float Axis(bool positive, bool negative) => (positive ? 1f : 0f) - (negative ? 1f : 0f);

        private void ReadMouse(Mouse mouse)
        {
            var position = mouse.position.ReadValue();
            var onFloor = _isOnFloor(position);
            var scroll = mouse.scroll.ReadValue().y;
            if (onFloor && scroll != 0f)
            {
                Scrolled?.Invoke(Mathf.Sign(scroll), position);
            }

            if (mouse.leftButton.wasPressedThisFrame)
            {
                _isPressed = onFloor;
                _isDragging = false;
                _pressedAt = position;
            }

            if (!_isPressed)
            {
                return;
            }

            if (!_isDragging && (position - _pressedAt).magnitude > FloorsConstants.ClickSlopPixels)
            {
                _isDragging = true;
                Dragged?.Invoke(position - _pressedAt);
            }
            else if (_isDragging)
            {
                Dragged?.Invoke(mouse.delta.ReadValue());
            }

            if (!mouse.leftButton.isPressed)
            {
                _isPressed = false;
                if (!_isDragging)
                {
                    Clicked?.Invoke(position);
                }
            }
        }
    }
}
