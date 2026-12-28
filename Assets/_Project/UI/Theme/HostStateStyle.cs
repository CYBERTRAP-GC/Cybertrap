using System;
using UnityEngine;

namespace Cybertrap.UI.Theme
{
    /// <summary>How a desk shows the state of its hosts on the floor (sizes in meters).</summary>
    [Serializable]
    public sealed class HostStateStyle
    {
        [SerializeField] private Texture2D _pictograms;
        [SerializeField] private float _badgeDiameter = 0.48f;
        [SerializeField] private float _badgeHeight = 1.55f;
        [SerializeField] private float _tileOpacity = 0.6f;
        [SerializeField] private bool _showHealthyBadge;

        public Texture2D Pictograms => _pictograms;

        public float BadgeDiameter => _badgeDiameter;

        public float BadgeHeight => _badgeHeight;

        public float TileOpacity => _tileOpacity;

        /// <summary>A check mark over every healthy desk is noise; off unless the team wants it.</summary>
        public bool ShowHealthyBadge => _showHealthyBadge;
    }
}
