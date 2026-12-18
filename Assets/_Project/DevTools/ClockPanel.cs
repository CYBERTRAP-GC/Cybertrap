using System;
using Cybertrap.Core.Clock;
using Cybertrap.Core.Commands;
using UnityEngine;

namespace Cybertrap.DevTools
{
    /// <summary>
    /// The panel of the sandbox game clock. Pause, resume and speed are not applied directly: each
    /// button submits a command to the bus as the chosen actor, so a refusal (team mode, a player
    /// pausing) shows here exactly as it will in the game.
    /// </summary>
    internal static class ClockPanel
    {
        private const string TimeFormat = @"d\.hh\:mm\:ss";

        /// <returns>True when the user asked for a reset (the caller rebuilds the sandbox).</returns>
        public static bool Draw(CommandSandbox sandbox)
        {
            GameClock clock = sandbox.Clock;
            GUILayout.Label("Game clock (sandbox)");
            GUILayout.Label($"Game time {TimeSpan.FromSeconds(clock.GameSeconds).ToString(TimeFormat)}  ({clock.StepCount} steps)");
            GUILayout.Label($"Speed x{clock.SpeedLevel}  =  {clock.EffectiveSpeed} game s per real s" + (clock.IsPaused ? "  (paused)" : string.Empty));
            DrawActor(sandbox);
            DrawSpeedButtons(sandbox);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(clock.IsPaused ? "Resume" : "Pause"))
            {
                sandbox.Submit(clock.IsPaused ? (ICommand)new ResumeClockCommand() : new PauseClockCommand());
            }

            bool reset = GUILayout.Button("Reset");
            GUILayout.EndHorizontal();
            GUILayout.Label("Last command: " + sandbox.LastResult);
            foreach (string line in sandbox.JournalTail())
            {
                GUILayout.Label(line);
            }

            return reset;
        }

        private static void DrawActor(CommandSandbox sandbox)
        {
            GUILayout.BeginHorizontal();
            sandbox.SetTeamMode(GUILayout.Toggle(sandbox.IsTeamMode, "Team mode (trainer-only pause)"));
            sandbox.ActsAsTrainer = GUILayout.Toggle(sandbox.ActsAsTrainer, "Act as trainer");
            GUILayout.EndHorizontal();
        }

        private static void DrawSpeedButtons(CommandSandbox sandbox)
        {
            GameClock clock = sandbox.Clock;
            GUILayout.BeginHorizontal();
            for (int i = 0; i < clock.Settings.SpeedLevels.Count; i++)
            {
                if (GUILayout.Toggle(clock.SpeedLevelIndex == i, "x" + clock.Settings.SpeedLevels[i], GUI.skin.button)
                    && clock.SpeedLevelIndex != i)
                {
                    sandbox.Submit(new SetClockSpeedCommand(i));
                }
            }

            GUILayout.EndHorizontal();
        }
    }
}
