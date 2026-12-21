using System.Collections.Generic;
using Cybertrap.UI.Theme;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Cybertrap.Tests.EditMode.Theme
{
    public sealed class UIThemeTests
    {
        private const string ThemePath = "Assets/_Project/UI/Theme/UITheme.asset";

        // WCAG 2.x AA for normal text.
        private const float MinimumTextContrast = 4.5f;

        private UITheme theme;

        [SetUp]
        public void LoadTheme()
        {
            theme = AssetDatabase.LoadAssetAtPath<UITheme>(ThemePath);
            Assert.IsNotNull(theme, "The theme asset is missing at " + ThemePath);
        }

        [Test]
        public void EveryPaletteSlotIsFilledAndOpaque()
        {
            foreach (var color in AllColors())
            {
                Assert.AreEqual(1f, color.a, "A theme color is unset or transparent.");
            }
        }

        [Test]
        public void DayTextAndAccentAreReadableOnTheSlatePanel()
        {
            AssertReadable(theme.Day.Text, theme.Day.Slate);
            AssertReadable(theme.Day.AccentText, theme.Day.Slate);
        }

        [Test]
        public void CrisisTextAndRedTextAreReadableOnTheWarmSlatePanel()
        {
            AssertReadable(theme.Crisis.Text, theme.Crisis.Slate);
            AssertReadable(theme.Crisis.AccentText, theme.Crisis.Slate);
        }

        [Test]
        public void CrisisTextIsReadableOnTheRedFill()
        {
            AssertReadable(theme.Crisis.Text, theme.Crisis.AccentFill);
        }

        [Test]
        public void HostStateColorsAreAllDifferent()
        {
            var states = theme.HostStates;
            var colors = new List<Color>
            {
                states.Healthy, states.Suspect, states.Infected, states.Encrypted, states.Isolated,
            };
            Assert.AreEqual(colors.Count, new HashSet<Color>(colors).Count);
        }

        private static void AssertReadable(Color foreground, Color background)
        {
            var ratio = ContrastRatio.Between(foreground, background);
            Assert.GreaterOrEqual(ratio, MinimumTextContrast, "Contrast ratio " + ratio);
        }

        private IEnumerable<Color> AllColors()
        {
            foreach (var set in new[] { theme.Day, theme.Crisis })
            {
                yield return set.Night;
                yield return set.Slate;
                yield return set.Surface;
                yield return set.Rule;
                yield return set.Text;
                yield return set.AccentText;
                yield return set.AccentFill;
            }

            var states = theme.HostStates;
            yield return states.Healthy;
            yield return states.Suspect;
            yield return states.Infected;
            yield return states.Encrypted;
            yield return states.Isolated;

            var kit = theme.Kit;
            yield return kit.Floor;
            yield return kit.FloorAlt;
            yield return kit.Wall;
            yield return kit.Glass;
            yield return kit.DeskTop;
            yield return kit.Equipment;
            yield return kit.EquipmentPlatform;
            yield return kit.Plant;
            yield return kit.PlantPot;
            yield return kit.Counter;
            yield return kit.Skin;
            yield return kit.Clothing;
        }
    }
}
