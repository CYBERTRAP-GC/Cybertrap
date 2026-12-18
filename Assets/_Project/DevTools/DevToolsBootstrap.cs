using UnityEngine;

namespace Cybertrap.DevTools
{
    /// <summary>
    /// Puts the developer overlay in every play session of the Editor and of development builds.
    /// The assembly is compiled only there (see its define constraints) and nothing references it,
    /// so a release build contains none of it.
    /// </summary>
    internal static class DevToolsBootstrap
    {
        private const string ObjectName = "DevTools";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Spawn()
        {
            var host = new GameObject(ObjectName);
            Object.DontDestroyOnLoad(host);
            host.AddComponent<DevToolsOverlay>();
        }
    }
}
