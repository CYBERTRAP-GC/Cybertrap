using Cybertrap.App.Session;
using Cybertrap.Content.Text;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Text;
using Cybertrap.Screens.Soc.View;
using Cybertrap.Session;
using Cybertrap.UI.Theme;
using UnityEngine;

namespace Cybertrap.App
{
    /// <summary>
    /// Opens the SOC screen prototype (T023) on its own, without the boot scene: loads the data files and
    /// runs a game session on them.
    /// </summary>
    public sealed class SocPrototypeBoot : MonoBehaviour
    {
        // A new seed for each game comes with the lobby (T118).
        private const ulong Seed = 1;

        // The solo player, until the lobby gives names and roles (T118).
        private const string PlayerId = "solo";

        [SerializeField] private TextAsset _itModelFile;
        [SerializeField] private TextAsset _textFile;
        [SerializeField] private TextAsset _clockFile;
        [SerializeField] private TextAsset _propagationFile;
        [SerializeField] private TextAsset _economyFile;
        [SerializeField] private TextAsset _alertFile;
        [SerializeField] private TextAsset _alertScriptFile;
        [SerializeField] private UITheme _theme;
        [SerializeField] private SocScreen _screen;

        [Tooltip("Paint the screen with the crisis palette instead of the day palette.")]
        [SerializeField] private bool _crisisPalette = true;

        private GameSession _session;

        private void Start()
        {
            TextTableLoadResult texts = TextTableCsvReader.Read(_textFile.text, TextFileConstants.DefaultLanguage);
            BalanceData balance = BalanceData.Load(_clockFile, _propagationFile, _economyFile, this);
            AlertData alerts = AlertData.Load(_itModelFile, _alertFile, _alertScriptFile, this);
            if (LoadErrors.Check(_textFile, texts.Errors, this) & balance != null & alerts != null)
            {
                Open(alerts.NewSetup(balance, Seed, false), texts.Table);
            }
        }

        private void Update()
        {
            _session?.RunFrame(Time.unscaledDeltaTime);
        }

        private void OnDestroy()
        {
            _session?.Dispose();
        }

        private void Open(SessionSetup setup, TextTable texts)
        {
            _session = new GameSession(setup);
            SocContext context = SocContexts.Of(_session, texts, new Actor(ActorRole.SocAnalyst, PlayerId));
            _screen.Show(context, _crisisPalette ? _theme.Crisis : _theme.Day);
        }
    }
}
