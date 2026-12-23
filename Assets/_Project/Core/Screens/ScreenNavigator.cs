using System;
using System.Collections.Generic;
using Cybertrap.Core.Acts;
using Cybertrap.Core.Commands;

namespace Cybertrap.Core.Screens
{
    /// <summary>
    /// Which screen the player looks at and which ones they may open. A screen change is not a command:
    /// it changes nothing in the game.
    /// </summary>
    public sealed class ScreenNavigator
    {
        private readonly IActProgress _acts;
        private readonly List<ScreenDefinition> _screens = new List<ScreenDefinition>();

        public ScreenNavigator(ScreenTable table, IActProgress acts, ActorRole role, bool teamMode)
        {
            if (table == null)
            {
                throw new ArgumentNullException(nameof(table));
            }

            _acts = acts ?? throw new ArgumentNullException(nameof(acts));

            // In team mode a player sees the screen of their role only, and cannot switch (ADR 0003).
            AllowsSwitching = !teamMode;
            foreach (ScreenDefinition screen in table.Screens)
            {
                if (!teamMode || screen.IsFor(role))
                {
                    _screens.Add(screen);
                }
            }
        }

        public event Action<ScreenDefinition> Changed;

        /// <summary>The screens of this player, locked ones included.</summary>
        public IReadOnlyList<ScreenDefinition> Screens => _screens;

        /// <summary>False when the bar and the number keys are off.</summary>
        public bool AllowsSwitching { get; }

        /// <summary>Null until a screen has been opened.</summary>
        public ScreenDefinition Current { get; private set; }

        public bool IsLocked(ScreenDefinition screen)
        {
            return screen.IsLockedIn(_acts.CurrentAct);
        }

        /// <summary>Opens the first screen that is not locked, if there is one.</summary>
        public ScreenRequest OpenFirst()
        {
            foreach (ScreenDefinition screen in _screens)
            {
                if (!IsLocked(screen))
                {
                    return Open(screen);
                }
            }

            return _screens.Count > 0 ? ScreenRequest.Locked : ScreenRequest.NotAvailable;
        }

        /// <summary>What a tab of the bar asks for.</summary>
        public ScreenRequest Request(ScreenDefinition screen)
        {
            return AllowsSwitching && _screens.Contains(screen) ? Open(screen) : ScreenRequest.NotAvailable;
        }

        /// <summary>The screen of a number key, or null when this player has none for it.</summary>
        public ScreenDefinition ForKey(int key)
        {
            foreach (ScreenDefinition screen in _screens)
            {
                if (screen.Key == key)
                {
                    return screen;
                }
            }

            return null;
        }

        private ScreenRequest Open(ScreenDefinition screen)
        {
            if (IsLocked(screen))
            {
                return ScreenRequest.Locked;
            }

            if (screen == Current)
            {
                return ScreenRequest.AlreadyShown;
            }

            Current = screen;
            Changed?.Invoke(screen);
            return ScreenRequest.Opened;
        }
    }
}
