using System.IO;
using UnityEngine;

namespace Cybertrap.DevTools
{
    /// <summary>
    /// Finds clock.json for the sandbox clock. Balance files are not packed into builds yet (the
    /// boot code that does it comes with the session), so outside the Editor there is nothing to read.
    /// </summary>
    internal static class ClockFileSource
    {
        private const string RelativePath = "_Project/Data/Balance/clock.json";

        public static bool TryRead(out string json, out string error)
        {
            json = null;
            error = null;
#if UNITY_EDITOR
            string path = Path.Combine(Application.dataPath, RelativePath);
            if (!File.Exists(path))
            {
                error = "file not found: " + path;
                return false;
            }

            json = File.ReadAllText(path);
            return true;
#else
            error = "clock.json is only read in the Editor for now";
            return false;
#endif
        }
    }
}
