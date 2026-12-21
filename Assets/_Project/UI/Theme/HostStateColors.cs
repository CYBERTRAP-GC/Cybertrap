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
        [SerializeField] private Color _healthy;
        [SerializeField] private Color _suspect;
        [SerializeField] private Color _infected;
        [SerializeField] private Color _encrypted;
        [SerializeField] private Color _isolated;

        public Color Healthy => _healthy;

        public Color Suspect => _suspect;

        public Color Infected => _infected;

        public Color Encrypted => _encrypted;

        public Color Isolated => _isolated;
    }
}
