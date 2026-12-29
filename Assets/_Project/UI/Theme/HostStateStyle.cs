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
        [SerializeField] private float _badgeHeight = 1.72f;
        [SerializeField] private float _tileOpacity = 0.6f;
        [SerializeField] private bool _showHealthyBadge;

        [Header("Proportion bar of a mixed desk (decision D9)")]
        [SerializeField] private float _barWidth = 0.9f;
        [SerializeField] private float _barHeight = 0.13f;
        [SerializeField] private float _barGap = 0.03f;
        [SerializeField] private float _barBorder = 0.018f;

        [Tooltip("Shortest segment, as a share of the bar: one host among hundreds must still show.")]
        [SerializeField] private float _barMinShare = 0.06f;

        public Texture2D Pictograms => _pictograms;

        public float BadgeDiameter => _badgeDiameter;

        public float BadgeHeight => _badgeHeight;

        public float TileOpacity => _tileOpacity;

        /// <summary>A check mark over every healthy desk is noise; off unless the team wants it.</summary>
        public bool ShowHealthyBadge => _showHealthyBadge;

        public float BarWidth => _barWidth;

        public float BarHeight => _barHeight;

        public float BarBorder => _barBorder;

        public float BarMinShare => _barMinShare;

        /// <summary>From the middle of the pictogram down to the middle of the bar.</summary>
        public float BarDrop => _badgeDiameter / 2f + _barGap + _barHeight / 2f;
    }
}
