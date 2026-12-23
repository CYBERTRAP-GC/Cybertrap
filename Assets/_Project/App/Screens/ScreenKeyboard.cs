using Cybertrap.Core.Screens;
using UnityEngine.InputSystem;

namespace Cybertrap.App.Screens
{
    /// <summary>Reads the number keys of the screens, on the row above the letters or on the number pad.</summary>
    internal static class ScreenKeyboard
    {
        /// <summary>No screen key was pressed this frame.</summary>
        public const int None = 0;

        // Key positions, not characters: on a French keyboard the row types digits only with Shift,
        // and needs none here.
        private static readonly Key[] Row = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4 };
        private static readonly Key[] Pad = { Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4 };

        public static int Pressed()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return None;
            }

            for (int key = ScreenKeys.First; key <= ScreenKeys.Last; key++)
            {
                int index = key - ScreenKeys.First;
                if (keyboard[Row[index]].wasPressedThisFrame || keyboard[Pad[index]].wasPressedThisFrame)
                {
                    return key;
                }
            }

            return None;
        }
    }
}
