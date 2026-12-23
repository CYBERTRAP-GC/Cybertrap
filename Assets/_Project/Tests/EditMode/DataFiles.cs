using System.IO;
using UnityEngine;

namespace Cybertrap.Tests.EditMode
{
    /// <summary>The real data files of the game, read as the build reads them.</summary>
    internal static class DataFiles
    {
        public const string TextTablePath = "_Project/Data/Localization/texts.csv";
        public const string PrototypeItModelPath = "_Project/Data/Scenario/it-model.prototype.json";
        public const string PrototypeAlertsPath = "_Project/Data/Scenario/alerts.prototype.csv";
        public const string PrototypeAlertScriptPath = "_Project/Data/Scenario/alert-script.prototype.json";
        public const string ThemeAssetPath = "Assets/_Project/UI/Theme/UITheme.asset";

        public static string Read(string pathUnderAssets)
        {
            return File.ReadAllText(Path.Combine(Application.dataPath, pathUnderAssets));
        }
    }
}
