using System.IO;
using Cybertrap.Content.Text;
using Cybertrap.Core.Text;
using NUnit.Framework;
using UnityEngine;

namespace Cybertrap.Tests.PlayMode.Shell
{
    /// <summary>The real text table of the game.</summary>
    internal static class TestTexts
    {
        private const string TextTablePath = "_Project/Data/Localization/texts.csv";

        public static TextTable Load()
        {
            string csv = File.ReadAllText(Path.Combine(Application.dataPath, TextTablePath));
            TextTableLoadResult result = TextTableCsvReader.Read(csv, TextFileConstants.DefaultLanguage);
            Assert.That(result.IsSuccess, Is.True, string.Join("; ", result.Errors));
            return result.Table;
        }
    }
}
