using Cybertrap.App.Session;
using Cybertrap.Content.Balance;
using Cybertrap.Content.Text;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Commands;
using Cybertrap.Core.Events;
using Cybertrap.Core.Loop;
using Cybertrap.Core.Randomness;
using Cybertrap.Core.Text;
using Cybertrap.Screens.Soc.View;
using Cybertrap.UI.Theme;
using UnityEngine;

namespace Cybertrap.App
{
    /// <summary>
    /// Opens the SOC screen prototype (T023) on its own, without the boot scene: loads the data files and
    /// runs the alert session on the real clock and event bus.
    /// </summary>
    public sealed class SocPrototypeBoot : MonoBehaviour
    {
        // The prototype draws no random number yet, the loop still wants a generator.
        private const ulong Seed = 1;

        // The solo player, until the lobby gives names and roles (T118).
        private const string PlayerId = "solo";

        [SerializeField] private TextAsset _itModelFile;
        [SerializeField] private TextAsset _textFile;
        [SerializeField] private TextAsset _clockFile;
        [SerializeField] private TextAsset _alertFile;
        [SerializeField] private TextAsset _alertScriptFile;
        [SerializeField] private UITheme _theme;
        [SerializeField] private SocScreen _screen;

        [Tooltip("Paint the screen with the crisis palette instead of the day palette.")]
        [SerializeField] private bool _crisisPalette = true;

        private SimulationLoop _loop;
        private AlertSession _alerts;

        private void Start()
        {
            TextTableLoadResult texts = TextTableCsvReader.Read(_textFile.text, TextFileConstants.DefaultLanguage);
            var clock = ClockBalanceLoader.Load(new BalanceSource(_clockFile.name, _clockFile.text));
            AlertData alerts = AlertData.Load(_itModelFile, _alertFile, _alertScriptFile, this);
            if (LoadErrors.Check(_textFile, texts.Errors, this) & LoadErrors.Check(_clockFile, clock.Errors, this)
                & alerts != null)
            {
                Open(alerts, texts.Table, clock.Settings);
            }
        }

        private void Update()
        {
            _loop?.RunFrame(Time.unscaledDeltaTime);
        }

        private void OnDestroy()
        {
            _alerts?.Dispose();
        }

        private void Open(AlertData data, TextTable texts, ClockSettings settings)
        {
            var clock = new GameClock(settings);
            var events = new EventBus();
            var commands = new CommandBus(() => clock.StepCount);
            _loop = new SimulationLoop(clock, commands, events, new SimRandom(Seed));
            _alerts = new AlertSession(data, _loop, events, commands, settings.StepsPerGameSecond);
            SocContext context = _alerts.NewSocContext(texts, new Actor(ActorRole.SocAnalyst, PlayerId));
            _screen.Show(context, _crisisPalette ? _theme.Crisis : _theme.Day);
        }
    }
}
