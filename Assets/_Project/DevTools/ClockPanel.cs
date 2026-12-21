using System;
using Cybertrap.Core.Clock;
using UnityEngine;

namespace Cybertrap.DevTools
{
    /// <summary>The panel of the sandbox game clock: readouts, pause, speed levels, reset.</summary>
    internal static class ClockPanel
    {
        private const string TimeFormat = @"d\.hh\:mm\:ss";

        /// <returns>True when the user asked for a reset (the caller rebuilds the clock).</returns>
        public static bool Draw(GameClock clock)
        {
            GUILayout.Label("Game clock (sandbox)");
            GUILayout.Label($"Game time {TimeSpan.FromSeconds(clock.GameSeconds).ToString(TimeFormat)}  ({clock.StepCount} steps)");
            GUILayout.Label($"Speed x{clock.SpeedLevel}  =  {clock.EffectiveSpeed} game s per real s" + (clock.IsPaused ? "  (paused)" : string.Empty));
            DrawSpeedButtons(clock);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(clock.IsPaused ? "Resume" : "Pause"))
            {
                TogglePause(clock);
            }

            bool reset = GUILayout.Button("Reset");
            GUILayout.EndHorizontal();
            return reset;
        }

        private static void DrawSpeedButtons(GameClock clock)
        {
            GUILayout.BeginHorizontal();
            for (int i = 0; i < clock.Settings.SpeedLevels.Count; i++)
            {
                if (GUILayout.Toggle(clock.SpeedLevelIndex == i, "x" + clock.Settings.SpeedLevels[i], GUI.skin.button))
                {
                    clock.SetSpeedLevel(i);
                }
            }

            GUILayout.EndHorizontal();
        }

        private static void TogglePause(GameClock clock)
        {
            if (clock.IsPaused)
            {
                clock.Resume();
            }
            else
            {
                clock.Pause();
            }
        }
    }
}
