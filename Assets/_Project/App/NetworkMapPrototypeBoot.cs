using System.Collections.Generic;
using Cybertrap.Content.Schema;
using Cybertrap.Content.Text;
using Cybertrap.Screens.NetworkMap.View;
using Cybertrap.UI.Theme;
using UnityEngine;

namespace Cybertrap.App
{
    /// <summary>
    /// Opens the Network screen prototype (T022) on its own: loads the IT model file and the text table,
    /// then hands them to the screen with the theme. The screen cannot load files itself, because
    /// screens never reference Content (CONVENTIONS section 2). The real boot scene replaces this.
    /// </summary>
    public sealed class NetworkMapPrototypeBoot : MonoBehaviour
    {
        [SerializeField] private TextAsset _itModelFile;
        [SerializeField] private TextAsset _textFile;
        [SerializeField] private UITheme _theme;
        [SerializeField] private NetworkMapScreen _screen;

        [Tooltip("Paint the map with the crisis palette instead of the day palette.")]
        [SerializeField] private bool _crisisPalette;

        private void Start()
        {
            ItModelLoadResult model = ItModelLoader.Load(_itModelFile.text);
            if (!model.IsSuccess)
            {
                LogErrors(_itModelFile, model.Errors);
                return;
            }

            TextTableLoadResult texts = TextTableCsvReader.Read(_textFile.text, TextFileConstants.DefaultLanguage);
            if (!texts.IsSuccess)
            {
                LogErrors(_textFile, texts.Errors);
                return;
            }

            _screen.Show(model.Model, texts.Table, _theme, _crisisPalette ? _theme.Crisis : _theme.Day);
        }

        private void LogErrors(TextAsset file, IReadOnlyList<string> errors)
        {
            Debug.LogError($"{file.name} could not be loaded:\n" + string.Join("\n", errors), this);
        }
    }
}
