using Cybertrap.Screens.NetworkMap.Navigation;
using Cybertrap.Screens.NetworkMap.View;
using Cybertrap.UI.Theme;
using NUnit.Framework;
using UnityEditor;

namespace Cybertrap.Tests.EditMode.NetworkMap
{
    /// <summary>The values of the real theme asset must be usable by the Network screen.</summary>
    public sealed class ThemeAssetTests
    {
        private static NetworkMapTheme Theme()
        {
            var theme = AssetDatabase.LoadAssetAtPath<NetworkMapTheme>(DataFiles.ThemeAssetPath);
            Assert.That(theme, Is.Not.Null, $"No theme at {DataFiles.ThemeAssetPath}.");
            return theme;
        }

        [Test]
        public void Theme_NetworkMapSizes_MakeValidLayoutSettings()
        {
            Assert.DoesNotThrow(() => NetworkMapThemeSettings.Layout(Theme().NetworkMapSizes));
        }

        [Test]
        public void Theme_NetworkMapCamera_MakesValidDetailLevels()
        {
            Assert.DoesNotThrow(() => NetworkMapThemeSettings.DetailLevels(Theme().NetworkMapCamera));
        }

        [Test]
        public void Theme_NetworkMapCamera_MakesAValidViewport()
        {
            NetworkMapCameraStyle camera = Theme().NetworkMapCamera;

            Assert.DoesNotThrow(() => new MapViewport(
                0f, 0f, 1f, 1f, 1f, camera.FitMargin, camera.MinZoomRatio, camera.MaxZoomRatio));
            Assert.That(camera.ZoomStep, Is.GreaterThan(1f));
            Assert.That(camera.MinZoomRatio, Is.LessThan(camera.VlanLevelZoomRatio));
            Assert.That(camera.MaxZoomRatio, Is.GreaterThanOrEqualTo(1f));
        }

        [Test]
        public void Theme_NetworkMapText_HasPositiveSizes()
        {
            NetworkMapSizes sizes = Theme().NetworkMapSizes;

            Assert.That(sizes.FontRasterSize, Is.GreaterThan(0));
            Assert.That(sizes.HudFontSize, Is.GreaterThan(0));
            Assert.That(sizes.HudReferenceResolution.x, Is.GreaterThan(0f));
            Assert.That(sizes.HudReferenceResolution.y, Is.GreaterThan(0f));
            Assert.That(sizes.LabelSize, Is.GreaterThan(0f));
            Assert.That(sizes.VpnDashLength, Is.GreaterThan(0f));
        }
    }
}
