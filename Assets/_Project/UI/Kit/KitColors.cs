using System;
using Cybertrap.Core.Model;
using Cybertrap.UI.Theme;
using UnityEngine;

namespace Cybertrap.UI.Kit
{
    /// <summary>What the kit paints with: the current palette, the day and crisis ones, the host state colors.</summary>
    public readonly struct KitColors
    {
        public KitColors(KitPalette current, Color dangerFill, HostStateColors states)
        {
            Palette = current;
            DangerFill = dangerFill;
            States = states;
        }

        public KitPalette Palette { get; }

        /// <summary>The red of destructive actions: the same by day and in crisis.</summary>
        public Color DangerFill { get; }

        public HostStateColors States { get; }

        public static KitColors Of(UITheme theme, KitPalette current) =>
            new KitColors(current, theme.Crisis.AccentFill, theme.HostStates);

        public Color State(HostState state) => state switch
        {
            HostState.Healthy => States.Healthy,
            HostState.Suspect => States.Suspect,
            HostState.Infected => States.Infected,
            HostState.Encrypted => States.Encrypted,
            HostState.Isolated => States.Isolated,
            _ => throw new ArgumentOutOfRangeException(nameof(state), state, null),
        };
    }
}
