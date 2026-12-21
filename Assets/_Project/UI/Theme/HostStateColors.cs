using System;
using UnityEngine;

namespace Cybertrap.UI.Theme
{
    /// <summary>
    /// The color of each host state, defined once (CONVENTIONS section 5). A state is never told by
    /// color alone: the pictogram is added with the host state display (T036).
    /// </summary>
    [Serializable]
    public sealed class HostStateColors
    {
        [SerializeField] private Color healthy;
        [SerializeField] private Color suspect;
        [SerializeField] private Color infected;
        [SerializeField] private Color encrypted;
        [SerializeField] private Color isolated;

        public Color Healthy => healthy;

        public Color Suspect => suspect;

        public Color Infected => infected;

        public Color Encrypted => encrypted;

        public Color Isolated => isolated;
    }
}
