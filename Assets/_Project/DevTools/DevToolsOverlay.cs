using Cybertrap.Content.Balance;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Events;
using UnityEngine;

namespace Cybertrap.DevTools
{
    /// <summary>
    /// The developer overlay: a button in a corner that opens the tool panels. For now it holds a
    /// sandbox game clock, built from clock.json and driven by real time, to try pause and speed
    /// levels by hand, and a sandbox event bus flushed at the end of each of its steps. It will
    /// show the live clock and bus once a session owns them.
    /// </summary>
    internal sealed class DevToolsOverlay : MonoBehaviour
    {
        private const string ClockFileName = "clock.json";
        private const string ToggleLabel = "DevTools";

        private readonly EventBus _bus = new EventBus();
        private GameClock _clock;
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
            if (_clock == null)
            {
                return;
            }

            // No simulation runs: each step only ends by delivering the events, as the real loop will.
            int steps = _clock.Advance(Time.unscaledDeltaTime);
            for (int i = 1; i <= steps; i++)
            {
                _bus.Flush(_clock.StepCount - steps + i);
            }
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
            if (_clock == null)
            {
                GUILayout.Label("Clock unavailable: " + _clockError);
            }
            else
            {
                if (ClockPanel.Draw(_clock))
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
                _clock = null;
                return;
            }

            BalanceLoadResult<ClockSettings> result = ClockBalanceLoader.Load(new BalanceSource(ClockFileName, json));
            _clock = result.IsSuccess ? new GameClock(result.Settings) : null;
            _clockError = result.IsSuccess ? null : string.Join("\n", result.Errors);
        }
    }
}
