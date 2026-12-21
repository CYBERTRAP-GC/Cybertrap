using System.IO;
using Cybertrap.UI.Theme;
using UnityEditor;
using UnityEngine;

namespace Cybertrap.UI.Editor
{
    /// <summary>Generates T_Palette.png from the theme and forces its import settings (ASSET_PIPELINE section 6).</summary>
    public static class PaletteTextureBuilder
    {
        public const string ThemePath = "Assets/_Project/UI/Theme/UITheme.asset";
        public const string TexturePath = "Assets/_Art/3D/T_Palette.png";

        [MenuItem("Cybertrap/Art/Build palette texture")]
        public static void Build()
        {
            var theme = AssetDatabase.LoadAssetAtPath<UITheme>(ThemePath);
            if (theme == null)
            {
                throw new FileNotFoundException("Theme asset not found", ThemePath);
            }

            WritePng(theme);
            AssetDatabase.ImportAsset(TexturePath, ImportAssetOptions.ForceUpdate);
            ApplyImportSettings();
            Debug.Log("Palette texture written to " + TexturePath);
        }

        private static void WritePng(UITheme theme)
        {
            var texture = new Texture2D(
                PaletteLayout.TextureWidth, PaletteLayout.TextureHeight, TextureFormat.RGBA32, false, false);
            Fill(texture, PaletteLayout.UnusedColor);
            foreach (var cell in PaletteLayout.UsedCells(theme))
            {
                FillCell(texture, cell.Column, cell.Row, cell.Color);
            }

            texture.Apply();
            var directory = Path.GetDirectoryName(TexturePath);
            Directory.CreateDirectory(directory);
            File.WriteAllBytes(TexturePath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
        }

        private static void Fill(Texture2D texture, Color color)
        {
            var pixels = new Color[texture.width * texture.height];
            for (var i = 0; i < pixels.Length; i++)
            {
                pixels[i] = color;
            }

            texture.SetPixels(pixels);
        }

        private static void FillCell(Texture2D texture, int column, int row, Color color)
        {
            // Row 0 is the top of the picture, and Unity's pixel origin is the bottom left.
            var x = column * PaletteLayout.CellSize;
            var y = PaletteLayout.TextureHeight - (row + 1) * PaletteLayout.CellSize;
            var block = new Color[PaletteLayout.CellSize * PaletteLayout.CellSize];
            for (var i = 0; i < block.Length; i++)
            {
                block[i] = color;
            }

            texture.SetPixels(x, y, PaletteLayout.CellSize, PaletteLayout.CellSize, block);
        }

        private static void ApplyImportSettings()
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(TexturePath);
            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = PaletteLayout.TextureWidth;
            importer.isReadable = false;
            importer.SaveAndReimport();
        }
    }
}
