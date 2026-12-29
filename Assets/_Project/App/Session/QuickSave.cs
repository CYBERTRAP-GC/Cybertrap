using System;
using System.IO;
using Cybertrap.Session;
using Cybertrap.UI.Shell;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Cybertrap.App.Session
{
    /// <summary>
    /// One save file, written with F5 and taken back with F9: to try saves in a build until the game
    /// saves on its own (US78). In team mode the trainer alone goes back, it changes everyone's game.
    /// </summary>
    internal sealed class QuickSave
    {
        private const string FileName = "quicksave.json";
        private const Key SaveKey = Key.F5;
        private const Key LoadKey = Key.F9;

        private readonly GameSession _session;
        private readonly string _path;
        private readonly bool _canLoad;

        public QuickSave(GameSession session, bool canLoad)
        {
            _session = session;
            _canLoad = canLoad;
            _path = Path.Combine(Application.persistentDataPath, FileName);
        }

        /// <returns>The key of the message to show for the key pressed this frame, or null.</returns>
        public string Tick()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return null;
            }

            if (keyboard[SaveKey].wasPressedThisFrame)
            {
                return Save();
            }

            return _canLoad && keyboard[LoadKey].wasPressedThisFrame ? Load() : null;
        }

        private string Save()
        {
            try
            {
                File.WriteAllText(_path, _session.Save());
                Debug.Log($"Game saved to {_path}");
                return ShellTextKeys.GameSaved;
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                Debug.LogError($"Could not write {_path}: {exception.Message}");
                return ShellTextKeys.GameNotSaved;
            }
        }

        private string Load()
        {
            string error;
            try
            {
                if (_session.TryLoad(File.ReadAllText(_path), out error))
                {
                    return ShellTextKeys.GameLoaded;
                }
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                error = exception.Message;
            }

            Debug.LogError($"Could not load {_path}: {error}");
            return ShellTextKeys.GameNotLoaded;
        }
    }
}
