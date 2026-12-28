using System.Collections.Generic;
using UnityEngine;

namespace Cybertrap.App
{
    /// <summary>Tells in the console what is wrong with a data file.</summary>
    internal static class LoadErrors
    {
        /// <returns>True when the file was read without error.</returns>
        public static bool Check(TextAsset file, IReadOnlyList<string> errors, Object context)
        {
            if (errors.Count == 0)
            {
                return true;
            }

            Debug.LogError($"{file.name} could not be loaded:\n" + string.Join("\n", errors), context);
            return false;
        }
    }
}
