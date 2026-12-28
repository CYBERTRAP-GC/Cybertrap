using System.Collections.Generic;
using Cybertrap.UI.Shell;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Cybertrap.App.Screens
{
    /// <summary>
    /// A screen scene with no component of its own to show it: its root objects are switched on and
    /// off together, and its cameras draw under the shell. The scene is not modified on disk.
    /// </summary>
    internal sealed class SceneScreen : IShellScreen
    {
        private readonly List<GameObject> _roots = new List<GameObject>();
        private readonly List<Camera> _cameras = new List<Camera>();

        public SceneScreen(Scene scene)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                // An object the scene keeps off stays off.
                if (root.activeSelf)
                {
                    _roots.Add(root);
                    _cameras.AddRange(root.GetComponentsInChildren<Camera>(true));
                }
            }
        }

        public bool IsEmpty => _roots.Count == 0;

        public bool CapturesKeyboard => false;

        public void OnShow(float coveredTop)
        {
            SetActive(true);
            foreach (Camera camera in _cameras)
            {
                camera.rect = new Rect(0f, 0f, 1f, 1f - coveredTop);
            }
        }

        public void OnHide()
        {
            SetActive(false);
        }

        private void SetActive(bool active)
        {
            foreach (GameObject root in _roots)
            {
                root.SetActive(active);
            }
        }
    }
}
