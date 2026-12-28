using System;
using UnityEngine;

namespace Cybertrap.UI.Theme
{
    /// <summary>Dashed square and host name of the selected desk (meters on the floor, pixels at 1080p for the label).</summary>
    [Serializable]
    public sealed class SelectionStyle
    {
        [SerializeField] private Font _labelFont;
        [SerializeField] private float _width = 2.2f;
        [SerializeField] private float _depth = 1.9f;
        [SerializeField] private float _lineWidth = 0.07f;
        [SerializeField] private float _casingWidth = 0.025f;
        [SerializeField] private float _dashLength = 0.24f;
        [SerializeField] private float _gapLength = 0.16f;
        [SerializeField] private float _floorOffset = 0.012f;
        [SerializeField] private float _labelHeight = 1.82f;
        [SerializeField] private float _bareLabelHeight = 1.3f;
        [SerializeField] private int _fontSize = 17;
        [SerializeField] private Vector2 _padding = new Vector2(12f, 7f);
        [SerializeField] private float _borderWidth = 1.5f;
        [SerializeField] private float _leaderLength = 18f;

        public Font LabelFont => _labelFont;

        public float Width => _width;

        public float Depth => _depth;

        public float LineWidth => _lineWidth;

        public float CasingWidth => _casingWidth;

        public float DashLength => _dashLength;

        public float GapLength => _gapLength;

        public float FloorOffset => _floorOffset;

        /// <summary>Just above the pictogram.</summary>
        public float LabelHeight => _labelHeight;

        /// <summary>Just above the screen, when the desk shows no pictogram.</summary>
        public float BareLabelHeight => _bareLabelHeight;

        public int FontSize => _fontSize;

        public Vector2 Padding => _padding;

        public float BorderWidth => _borderWidth;

        public float LeaderLength => _leaderLength;
    }
}
