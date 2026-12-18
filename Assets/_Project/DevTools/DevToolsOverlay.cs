using Cybertrap.Content.Balance;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Events;
using UnityEngine;

namespace Cybertrap.DevTools
{
    /// <summary>
    /// The developer overlay: a button in a corner that opens the tool panels. For now it holds a
    /// sandbox game clock, built from clock.json and driven by real time, to try pause and speed
    /// levels by hand through the command bus, and a sandbox event bus flushed at the end of each
    /// of its steps. It will show the live clock and buses once a session owns them.
    /// </summary>
    internal sealed class DevToolsOverlay : MonoBehaviour
    {
        private const string ClockFileName = "clock.json";
        private const string ToggleLabel = "DevTools";

        private readonly EventBus _bus = new EventBus();
        private CommandSandbox _sandbox;
        private EventLog _log;
        private string _clockError;
        private bool _isOpen;

        private void Awake()
        {
            _log = new EventLog(_bus);
            LoadClock();
        }

        private void OnDestroy()
        {
            _log?.Dispose();
        }

        private void Update()
        {
            _sandbox?.Tick(Time.unscaledDeltaTime, _bus);
        }

        private void OnGUI()
        {
            var toggle = new Rect(DevToolsLayout.Margin, DevToolsLayout.Margin, DevToolsLayout.ToggleWidth, DevToolsLayout.ToggleHeight);
            if (GUI.Button(toggle, ToggleLabel))
            {
                _isOpen = !_isOpen;
            }

            if (_isOpen)
            {
                DrawPanel();
            }
        }

        private void DrawPanel()
        {
            float top = DevToolsLayout.Margin * 2 + DevToolsLayout.ToggleHeight;
            GUILayout.BeginArea(new Rect(DevToolsLayout.Margin, top, DevToolsLayout.PanelWidth, DevToolsLayout.PanelHeight), GUI.skin.box);
            if (_sandbox == null)
            {
                GUILayout.Label("Clock unavailable: " + _clockError);
            }
            else
            {
                if (ClockPanel.Draw(_sandbox))
                {
                    LoadClock();
                }

                EventsPanel.Draw(_bus, _log);
            }

            GUILayout.EndArea();
        }

        private void LoadClock()
        {
            if (!ClockFileSource.TryRead(out string json, out _clockError))
            {
                _sandbox = null;
                return;
            }

            BalanceLoadResult<ClockSettings> result = ClockBalanceLoader.Load(new BalanceSource(ClockFileName, json));
            _sandbox = result.IsSuccess ? new CommandSandbox(result.Settings) : null;
            _clockError = result.IsSuccess ? null : string.Join("\n", result.Errors);
        }
    }
}
