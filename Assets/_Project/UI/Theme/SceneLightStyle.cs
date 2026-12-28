using System;
using UnityEngine;

namespace Cybertrap.UI.Theme
{
    /// <summary>Sun and flat ambient of one end of Crisis01. The decor keeps its colors, the light changes.</summary>
    [Serializable]
    public sealed class SceneLightStyle
    {
        [SerializeField] private Color _sun;
        [SerializeField] private float _sunIntensity;
        [SerializeField] private Color _ambient;

        public SceneLightStyle(Color sun, float sunIntensity, Color ambient)
        {
            _sun = sun;
            _sunIntensity = sunIntensity;
            _ambient = ambient;
        }

        public Color Sun => _sun;

        public float SunIntensity => _sunIntensity;

        public Color Ambient => _ambient;
    }
}
