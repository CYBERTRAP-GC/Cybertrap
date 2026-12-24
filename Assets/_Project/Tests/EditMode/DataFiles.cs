using System.IO;
using Cybertrap.Content.Text;
using Cybertrap.Core.Text;
using NUnit.Framework;

namespace Cybertrap.Tests.EditMode
{
    /// <summary>
    /// The real data files of the game, read as the build reads them. They are found from the current
    /// directory and not through the engine, so the same tests run in Unity and under dotnet/.
    /// </summary>
    internal static class DataFiles
    {
        public const string TextTablePath = "_Project/Data/Localization/texts.csv";
        public const string PrototypeItModelPath = "_Project/Data/Scenario/it-model.prototype.json";
        public const string PrototypeAlertsPath = "_Project/Data/Scenario/alerts.prototype.csv";
        public const string PrototypeAlertScriptPath = "_Project/Data/Scenario/alert-script.prototype.json";
        public const string ThemeAssetPath = "Assets/_Project/UI/Theme/UITheme.asset";

        private const string AssetsFolder = "Assets";
        private const string ProjectFolder = "_Project";

        public static string AssetsDirectory { get; } = FindAssetsDirectory();

        public static string Read(string pathUnderAssets)
        {
            return File.ReadAllText(Path.Combine(AssetsDirectory, pathUnderAssets));
        }

        public static TextTable LoadTextTable()
        {
            TextTableLoadResult result = TextTableCsvReader.Read(Read(TextTablePath), TextFileConstants.DefaultLanguage);
            Assert.That(result.IsSuccess, Is.True, string.Join("; ", result.Errors));
            return result.Table;
        }

        // Unity runs from the project root, dotnet test from a bin folder below it.
        private static string FindAssetsDirectory()
        {
            for (var folder = new DirectoryInfo(Directory.GetCurrentDirectory()); folder != null; folder = folder.Parent)
            {
                string assets = Path.Combine(folder.FullName, AssetsFolder);
                if (Directory.Exists(Path.Combine(assets, ProjectFolder)))
                {
                    return assets;
                }
            }

            throw new DirectoryNotFoundException("No Assets/_Project folder above " + Directory.GetCurrentDirectory());
        }
    }
}
