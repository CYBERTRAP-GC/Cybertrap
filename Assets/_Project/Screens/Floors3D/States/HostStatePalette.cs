using System;
using Cybertrap.Core.Model;
using Cybertrap.UI.Theme;
using UnityEngine;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>Where each host state sits in the 3D palette, and which glyph color reads on it.</summary>
    public static class HostStatePalette
    {
        /// <summary>UV distance between two neighbour cells of the palette.</summary>
        public const float ColumnStep = (float)PaletteLayout.CellSize / PaletteLayout.TextureWidth;

        /// <summary>The five state cells follow the healthy one, in HostState order.</summary>
        public static int Column(HostState state) => PaletteLayout.HealthyColumn + (int)state;

        public static Color ColorOf(HostStateColors colors, HostState state)
        {
            switch (state)
            {
                case HostState.Healthy: return colors.Healthy;
                case HostState.Suspect: return colors.Suspect;
                case HostState.Infected: return colors.Infected;
                case HostState.Encrypted: return colors.Encrypted;
                case HostState.Isolated: return colors.Isolated;
                default: throw new ArgumentOutOfRangeException(nameof(state), state, null);
            }
        }

        /// <summary>Bit i is set when the light glyph contrasts better than the dark one on state i.</summary>
        public static int LightGlyphMask(UITheme theme)
        {
            var mask = 0;
            foreach (HostState state in Enum.GetValues(typeof(HostState)))
            {
                var disc = ColorOf(theme.HostStates, state);
                if (ContrastRatio.Between(theme.Day.Text, disc) > ContrastRatio.Between(theme.Day.Night, disc))
                {
                    mask |= 1 << (int)state;
                }
            }

            return mask;
        }
    }
}
