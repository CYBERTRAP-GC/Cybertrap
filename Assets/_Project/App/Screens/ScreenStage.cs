using System;
using System.Collections.Generic;
using Cybertrap.Core.Screens;
using Cybertrap.UI.Shell;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace Cybertrap.App.Screens
{
    /// <summary>
    /// Holds the screen scenes on top of the boot scene (decision D6). A scene is loaded the first
    /// time its screen is asked for, then kept: switching only hides one and shows another.
    /// </summary>
    internal sealed class ScreenStage
    {
        private readonly Dictionary<string, Loaded> _loaded = new Dictionary<string, Loaded>(StringComparer.Ordinal);
        private readonly HashSet<string> _loading = new HashSet<string>(StringComparer.Ordinal);
        private readonly Action<Scene> _prepare;
        private ScreenDefinition _wanted;
        private Loaded _shown;
        private float _coveredTop;

        /// <param name="prepare">Called once with each screen scene, right after it is loaded.</param>
        public ScreenStage(Action<Scene> prepare)
        {
            _prepare = prepare;
        }

        /// <summary>A screen is on display; true when its scene holds nothing yet.</summary>
        public event Action<bool> Presented;

        public bool CapturesKeyboard => _shown != null && _shown.Screen.CapturesKeyboard;

        public void Present(ScreenDefinition screen)
        {
            _wanted = screen;
            if (_loaded.ContainsKey(screen.Id))
            {
                SwitchTo(screen);
            }
            else if (_loading.Add(screen.Id))
            {
                Load(screen);
            }
        }

        /// <summary>Tells the screen on display how much room the shell takes.</summary>
        public void Fit(float coveredTop)
        {
            _coveredTop = coveredTop;
            _shown?.Screen.OnShow(coveredTop);
        }

        private void Load(ScreenDefinition screen)
        {
            AsyncOperation loading = SceneManager.LoadSceneAsync(screen.SceneName, LoadSceneMode.Additive);
            if (loading == null)
            {
                _loading.Remove(screen.Id);
                Debug.LogError($"The scene '{screen.SceneName}' of screen '{screen.Id}' is not in the build list.");
                return;
            }

            loading.completed += _ => OnLoaded(screen);
        }

        private void OnLoaded(ScreenDefinition screen)
        {
            Scene scene = SceneManager.GetSceneByName(screen.SceneName);
            SwitchOffDuplicates(scene);
            _prepare(scene);
            _loading.Remove(screen.Id);
            var loaded = new Loaded(scene, FindScreen(scene) ?? new SceneScreen(scene));
            _loaded.Add(screen.Id, loaded);

            // The player may have asked for another screen while this one was loading.
            if (_wanted == screen)
            {
                SwitchTo(screen);
            }
            else
            {
                loaded.Screen.OnHide();
            }
        }

        private void SwitchTo(ScreenDefinition screen)
        {
            Loaded next = _loaded[screen.Id];
            if (_shown != next)
            {
                _shown?.Screen.OnHide();
                _shown = next;
            }

            // The light and the sky of a 3D screen come from the active scene.
            SceneManager.SetActiveScene(next.Scene);
            next.Screen.OnShow(_coveredTop);
            Presented?.Invoke(next.Screen is SceneScreen whole && whole.IsEmpty);
        }

        private static IShellScreen FindScreen(Scene scene)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                var screen = root.GetComponentInChildren<IShellScreen>(true);
                if (screen != null)
                {
                    return screen;
                }
            }

            return null;
        }

        // The boot scene holds the one audio listener and the one event system of the game.
        private static void SwitchOffDuplicates(Scene scene)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (AudioListener listener in root.GetComponentsInChildren<AudioListener>(true))
                {
                    listener.enabled = false;
                }

                foreach (EventSystem events in root.GetComponentsInChildren<EventSystem>(true))
                {
                    events.enabled = false;
                }
            }
        }

        private sealed class Loaded
        {
            public Loaded(Scene scene, IShellScreen screen)
            {
                Scene = scene;
                Screen = screen;
            }

            public Scene Scene { get; }

            public IShellScreen Screen { get; }
        }
    }
}
