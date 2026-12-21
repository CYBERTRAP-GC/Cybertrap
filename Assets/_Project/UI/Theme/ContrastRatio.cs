using UnityEngine;

namespace Cybertrap.UI.Theme
{
    /// <summary>WCAG 2.x contrast ratio between two colors, used to check the theme (tests) and any future color pick.</summary>
    public static class ContrastRatio
    {
        private const float LinearThreshold = 0.03928f;
        private const float LinearDivisor = 12.92f;
        private const float GammaOffset = 0.055f;
        private const float GammaScale = 1.055f;
        private const float GammaExponent = 2.4f;
        private const float RedWeight = 0.2126f;
        private const float GreenWeight = 0.7152f;
        private const float BlueWeight = 0.0722f;
        private const float LuminanceOffset = 0.05f;

        public static float Between(Color a, Color b)
        {
            var la = RelativeLuminance(a);
            var lb = RelativeLuminance(b);
            var lighter = Mathf.Max(la, lb);
            var darker = Mathf.Min(la, lb);
            return (lighter + LuminanceOffset) / (darker + LuminanceOffset);
        }

        private static float RelativeLuminance(Color c)
        {
            return RedWeight * Linearize(c.r) + GreenWeight * Linearize(c.g) + BlueWeight * Linearize(c.b);
        }

        private static float Linearize(float channel)
        {
            return channel <= LinearThreshold
                ? channel / LinearDivisor
                : Mathf.Pow((channel + GammaOffset) / GammaScale, GammaExponent);
        }
    }
}
