using System;
using Cybertrap.Core.Model;
using Cybertrap.Screens.Floors3D;
using Cybertrap.UI.Theme;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Cybertrap.Tests.EditMode.Floors3D
{
    /// <summary>The state materials hold values copied from the theme: they must not drift from it.</summary>
    public sealed class HostStateAssetsTests
    {
        private const string ThemePath = "Assets/_Project/UI/Theme/UITheme.asset";
        private const string Folder = "Assets/_Art/3D/Kit/States/";
        private const float ColorTolerance = 1f / 255f;

        private static UITheme Theme => AssetDatabase.LoadAssetAtPath<UITheme>(ThemePath);

        private static Material Load(string name) => AssetDatabase.LoadAssetAtPath<Material>(Folder + name + ".mat");

        [Test]
        public void Materials_TileAndBadge_FollowTheTheme()
        {
            HostStateStyle style = Theme.Floors.HostState;

            Assert.That(Load("M_HostTile").GetFloat("_Opacity"), Is.EqualTo(style.TileOpacity));
            Assert.That(Load("M_HostBadge").GetFloat("_Diameter"), Is.EqualTo(style.BadgeDiameter));
            Assert.That(Load("M_HostBadge").GetTexture("_Pictograms"), Is.SameAs(style.Pictograms));
            Assert.That(Load("M_HostBadge").GetFloat("_LightGlyphMask"),
                Is.EqualTo(HostStatePalette.LightGlyphMask(Theme)));
        }

        [TestCase("M_HostScreen")]
        [TestCase("M_HostTile")]
        [TestCase("M_HostBadge")]
        public void Materials_StateShader_StepsOneCellPerState(string name)
        {
            Assert.That(Load(name).GetFloat("_StateStep"), Is.EqualTo(HostStatePalette.ColumnStep));
        }

        [TestCase("M_HostScreen")]
        [TestCase("M_HostTile")]
        public void Materials_StateShader_MovesTheHealthyCellOnly(string name)
        {
            Vector2 healthy = PaletteLayout.CellCenterUv(PaletteLayout.HealthyColumn, PaletteLayout.DayRow);

            Assert.That(Load(name).GetFloat("_HealthyU"), Is.EqualTo(healthy.x));
        }

        [Test]
        public void Materials_ShareBar_FollowsTheTheme()
        {
            HostStateStyle style = Theme.Floors.HostState;
            Material bar = Load("M_HostShareBar");

            Assert.That(bar.GetVector("_Size"), Is.EqualTo(new Vector4(style.BarWidth, style.BarHeight)));
            Assert.That(bar.GetFloat("_Drop"), Is.EqualTo(style.BarDrop));
            Assert.That(bar.GetFloat("_Border"), Is.EqualTo(style.BarBorder));
            Assert.That(bar.GetFloat("_StateStep"), Is.EqualTo(HostStatePalette.ColumnStep));
            Vector2 healthy = PaletteLayout.CellCenterUv(PaletteLayout.HealthyColumn, PaletteLayout.DayRow);
            Assert.That((Vector2)bar.GetVector("_HealthyUv"), Is.EqualTo(healthy));
        }

        [Test]
        public void Materials_Badge_HasOneAtlasCellPerState()
        {
            int states = Enum.GetValues(typeof(HostState)).Length;

            Assert.That(Load("M_HostBadge").GetFloat("_StateCount"), Is.EqualTo(states));
            Assert.That(Theme.Floors.HostState.Pictograms.width,
                Is.EqualTo(states * Theme.Floors.HostState.Pictograms.height));
        }

        [Test]
        public void Materials_SelectionSquare_UsesTheDayColors()
        {
            AssertSameColor(Load("M_SelectionMarker").GetColor("_BaseColor"), Theme.Day.Text);
            AssertSameColor(Load("M_SelectionCasing").GetColor("_BaseColor"), Theme.Day.Night);
        }

        // A material stores its colors as rounded decimals.
        private static void AssertSameColor(Color actual, Color expected)
        {
            Assert.That(Vector4.Distance(actual, expected), Is.LessThan(ColorTolerance), expected.ToString());
        }
    }
}
