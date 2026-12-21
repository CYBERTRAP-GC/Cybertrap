using System;
using UnityEngine;

namespace Cybertrap.UI.Theme
{
    /// <summary>
    /// One state of the interface palette (day or crisis). Seven slots, the same in both states,
    /// so a screen reads a slot and never knows which state is active.
    /// </summary>
    [Serializable]
    public sealed class PaletteSet
    {
        [SerializeField] private Color night;
        [SerializeField] private Color slate;
        [SerializeField] private Color surface;
        [SerializeField] private Color rule;
        [SerializeField] private Color text;
        [SerializeField] private Color accentText;
        [SerializeField] private Color accentFill;

        /// <summary>Background of menus and of the SOC screen.</summary>
        public Color Night => night;

        /// <summary>Panels and the banner.</summary>
        public Color Slate => slate;

        /// <summary>Cards, fields and buttons.</summary>
        public Color Surface => surface;

        /// <summary>Separators, 1 px.</summary>
        public Color Rule => rule;

        /// <summary>Body text.</summary>
        public Color Text => text;

        /// <summary>Accent used as a text or icon color on a panel.</summary>
        public Color AccentText => accentText;

        /// <summary>Accent used as a fill (button, badge), with <see cref="Text"/> on top.</summary>
        public Color AccentFill => accentFill;
    }
}
