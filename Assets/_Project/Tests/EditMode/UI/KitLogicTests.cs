using Cybertrap.Core.Model;
using Cybertrap.UI.Kit;
using Cybertrap.UI.Theme;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Cybertrap.Tests.EditMode.UI
{
    public sealed class KitLogicTests
    {
        private const string ThemePath = "Assets/_Project/UI/Theme/UITheme.asset";

        // WCAG 2.x AA: normal text, then icons and other graphics.
        private const float MinimumText = 4.5f;
        private const float MinimumGraphic = 3f;

        private UITheme _theme;

        [SetUp]
        public void LoadTheme() => _theme = AssetDatabase.LoadAssetAtPath<UITheme>(ThemePath);

        [Test]
        public void SharesFollowTheCounts()
        {
            float[] shares = KitGaugeMath.Shares(new[] { 3, 1, 0 });

            CollectionAssert.AreEqual(new[] { 0.75f, 0.25f, 0f }, shares);
        }

        [Test]
        public void SharesOfNothingAreZero()
        {
            CollectionAssert.AreEqual(new[] { 0f, 0f }, KitGaugeMath.Shares(new[] { 0, 0 }));
        }

        [TestCase(-1, 0)]
        [TestCase(3, 3)]
        [TestCase(9, KitGaugeMath.MoodNotches)]
        public void MoodStaysOnItsNotches(int level, int shown)
        {
            Assert.AreEqual(shown, KitGaugeMath.MoodLevel(level));
        }

        [Test]
        public void BlendGoesFromOnePaletteToTheOther()
        {
            KitPalette day = KitPalette.From(_theme.Day);
            KitPalette crisis = KitPalette.From(_theme.Crisis);

            Assert.AreEqual(day.Slate, KitPalette.Blend(day, crisis, 0f).Slate);
            Assert.AreEqual(crisis.Slate, KitPalette.Blend(day, crisis, 1f).Slate);
        }

        [Test]
        public void ButtonTextIsReadableOnTheFilledButtons()
        {
            foreach (PaletteSet set in new[] { _theme.Day, _theme.Crisis })
            {
                KitPalette palette = KitPalette.From(set);
                AssertContrast(palette.On(palette.AccentFill), palette.AccentFill, MinimumText);
                Color danger = _theme.Crisis.AccentFill;
                AssertContrast(palette.On(danger), danger, MinimumText);
            }
        }

        [Test]
        public void StateIconsAreVisibleOnTheirTile()
        {
            foreach (PaletteSet set in new[] { _theme.Day, _theme.Crisis })
            {
                KitColors colors = KitColors.Of(_theme, KitPalette.From(set));
                foreach (HostState state in KitClass.States)
                {
                    Color tile = colors.State(state);
                    AssertContrast(colors.Palette.On(tile), tile, MinimumGraphic);
                }
            }
        }

        private static void AssertContrast(Color a, Color b, float minimum)
        {
            Assert.GreaterOrEqual(ContrastRatio.Between(a, b), minimum,
                $"{ColorUtility.ToHtmlStringRGB(a)} on {ColorUtility.ToHtmlStringRGB(b)}");
        }
    }
}
