using System.IO;
using Cybertrap.UI.Theme;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Cybertrap.Tests.EditMode.Theme
{
    public sealed class PaletteTextureTests
    {
        private const string ThemePath = "Assets/_Project/UI/Theme/UITheme.asset";
        private const string TexturePath = "Assets/_Art/3D/T_Palette.png";

        // One 8-bit step: the PNG stores each channel on 8 bits.
        private const float ChannelTolerance = 1f / 255f;

        private Texture2D picture;
        private UITheme theme;

        [SetUp]
        public void LoadPicture()
        {
            theme = AssetDatabase.LoadAssetAtPath<UITheme>(ThemePath);
            Assert.IsNotNull(theme, "The theme asset is missing.");
            Assert.IsTrue(File.Exists(TexturePath), "T_Palette.png is missing: run Cybertrap > Art > Build palette texture.");
            picture = new Texture2D(2, 2, TextureFormat.RGBA32, false, false);
            Assert.IsTrue(picture.LoadImage(File.ReadAllBytes(TexturePath)));
        }

        [TearDown]
        public void DestroyPicture()
        {
            Object.DestroyImmediate(picture);
        }

        [Test]
        public void PictureHasTheExpectedSize()
        {
            Assert.AreEqual(PaletteLayout.TextureWidth, picture.width);
            Assert.AreEqual(PaletteLayout.TextureHeight, picture.height);
        }

        [Test]
        public void EveryUsedCellMatchesTheTheme()
        {
            foreach (var cell in PaletteLayout.UsedCells(theme))
            {
                var uv = PaletteLayout.CellCenterUv(cell.Column, cell.Row);
                var pixel = picture.GetPixelBilinear(uv.x, uv.y);
                AssertSameColor(cell.Color, pixel, cell.Column, cell.Row);
            }
        }

        [Test]
        public void ImportSettingsFollowThePipeline()
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(TexturePath);
            Assert.AreEqual(FilterMode.Point, importer.filterMode);
            Assert.IsFalse(importer.mipmapEnabled);
            Assert.IsTrue(importer.sRGBTexture);
            Assert.AreEqual(TextureImporterCompression.Uncompressed, importer.textureCompression);
        }

        private static void AssertSameColor(Color expected, Color actual, int column, int row)
        {
            var where = " (column " + column + ", row " + row + ")";
            Assert.AreEqual(expected.r, actual.r, ChannelTolerance, "red" + where);
            Assert.AreEqual(expected.g, actual.g, ChannelTolerance, "green" + where);
            Assert.AreEqual(expected.b, actual.b, ChannelTolerance, "blue" + where);
        }
    }
}
