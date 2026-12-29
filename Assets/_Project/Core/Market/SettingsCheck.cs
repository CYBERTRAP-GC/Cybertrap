using System;

namespace Cybertrap.Core.Market
{
    internal static class SettingsCheck
    {
        /// <summary>Written so that NaN fails too: every comparison with NaN is false.</summary>
        public static double Range(double value, double min, double max, string key)
        {
            if (!(value >= min && value <= max))
            {
                throw new ArgumentOutOfRangeException(key, value, $"must be between {min} and {max}");
            }

            return value;
        }
    }
}
