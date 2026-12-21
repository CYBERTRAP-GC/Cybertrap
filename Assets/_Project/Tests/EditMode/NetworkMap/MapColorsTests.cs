using System.Collections.Generic;
using Cybertrap.Screens.NetworkMap.View;
using Cybertrap.UI.Theme;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Cybertrap.Tests.EditMode.NetworkMap
{
    /// <summary>The Network screen painted with the real day and crisis palettes stays readable.</summary>
    public sealed class MapColorsTests
    {
        // WCAG 2.x AA for normal text, as in UIThemeTests.
        private const float MinimumTextContrast = 4.5f;

        private static IEnumerable<TestCaseData> Palettes()
        {
            var theme = AssetDatabase.LoadAssetAtPath<UITheme>(DataFiles.ThemeAssetPath);
            yield return new TestCaseData(theme.Day).SetName("Day");
            yield return new TestCaseData(theme.Crisis).SetName("Crisis");
        }

        [TestCaseSource(nameof(Palettes))]
        public void Labels_AreReadableOnTheirBoxes(PaletteSet palette)
        {
            var colors = new MapColors(palette);

            AssertReadable(colors.SiteTitle, colors.SiteFill);
            AssertReadable(colors.VlanTitle, colors.VlanFill);
            AssertReadable(colors.Text, colors.DeviceFill);
            AssertReadable(colors.Text, colors.HostBlockFill);
            AssertReadable(colors.Text, colors.HudBackground);
            AssertReadable(colors.Text, colors.Background);
        }

        [TestCaseSource(nameof(Palettes))]
        public void VpnLinks_DoNotLookLikeLanLinks(PaletteSet palette)
        {
            var colors = new MapColors(palette);

            Assert.That(colors.VpnLink, Is.Not.EqualTo(colors.LanLink));
        }

        [Test]
        public void TheCrisisPalette_ChangesTheMap()
        {
            var theme = AssetDatabase.LoadAssetAtPath<UITheme>(DataFiles.ThemeAssetPath);

            Assert.That(new MapColors(theme.Crisis).Background, Is.Not.EqualTo(new MapColors(theme.Day).Background));
        }

        private static void AssertReadable(Color foreground, Color background)
        {
            float ratio = ContrastRatio.Between(foreground, background);
            Assert.That(ratio, Is.GreaterThanOrEqualTo(MinimumTextContrast), $"Contrast ratio {ratio}");
        }
    }
}
