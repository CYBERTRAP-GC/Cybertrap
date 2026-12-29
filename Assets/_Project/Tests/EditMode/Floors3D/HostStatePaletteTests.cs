using System;
using System.Linq;
using Cybertrap.Core.Model;
using Cybertrap.UI.Theme;
using Cybertrap.Screens.Floors3D;
using NUnit.Framework;
using UnityEditor;

namespace Cybertrap.Tests.EditMode.Floors3D
{
    public sealed class HostStatePaletteTests
    {
        private const string ThemePath = "Assets/_Project/UI/Theme/UITheme.asset";

        private static UITheme Theme => AssetDatabase.LoadAssetAtPath<UITheme>(ThemePath);

        [Test]
        public void Column_EveryState_PointsAtItsThemeColor()
        {
            var cells = PaletteLayout.UsedCells(Theme).Where(c => c.Row == PaletteLayout.DayRow).ToList();

            foreach (HostState state in Enum.GetValues(typeof(HostState)))
            {
                var cell = cells.Single(c => c.Column == HostStatePalette.Column(state));
                Assert.That(cell.Color, Is.EqualTo(HostStatePalette.ColorOf(Theme.HostStates, state)), state.ToString());
            }
        }

        [Test]
        public void LightGlyphMask_ProjectTheme_OnlyEncryptedUsesTheLightGlyph()
        {
            Assert.That(HostStatePalette.LightGlyphMask(Theme), Is.EqualTo(1 << (int)HostState.Encrypted));
        }
    }
}
