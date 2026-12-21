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
        [SerializeField] private Color _night;
        [SerializeField] private Color _slate;
        [SerializeField] private Color _surface;
        [SerializeField] private Color _rule;
        [SerializeField] private Color _text;
        [SerializeField] private Color _accentText;
        [SerializeField] private Color _accentFill;

        /// <summary>Background of menus and of the SOC screen.</summary>
        public Color Night => _night;

        /// <summary>Panels and the banner.</summary>
        public Color Slate => _slate;

        /// <summary>Cards, fields and buttons.</summary>
        public Color Surface => _surface;

        /// <summary>Separators, 1 px.</summary>
        public Color Rule => _rule;

        /// <summary>Body text.</summary>
        public Color Text => _text;

        /// <summary>Accent used as a text or icon color on a panel.</summary>
        public Color AccentText => _accentText;

        /// <summary>Accent used as a fill (button, badge), with <see cref="Text"/> on top.</summary>
        public Color AccentFill => _accentFill;
    }
}
