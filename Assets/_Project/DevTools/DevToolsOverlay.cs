using Cybertrap.Content.Balance;
using Cybertrap.Core.Clock;
using UnityEngine;

namespace Cybertrap.DevTools
{
    /// <summary>
    /// The developer overlay: a button in a corner that opens the tool panels. For now it holds a
    /// sandbox game clock, built from clock.json and driven by real time, to try pause and speed
    /// levels by hand. It will show the live clock once a session owns one.
    /// </summary>
    internal sealed class DevToolsOverlay : MonoBehaviour
    {
        private const string ClockFileName = "clock.json";
        private const string ToggleLabel = "DevTools";

        private GameClock _clock;
        private string _clockError;
        private bool _isOpen;

        private void Awake()
        {
            LoadClock();
        }

        private void Update()
        {
            // The steps are not run: this clock only shows what the real one would hand out.
            _clock?.Advance(Time.unscaledDeltaTime);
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
            else if (ClockPanel.Draw(_clock))
            {
                LoadClock();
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
