using System;
using System.Collections.Generic;

namespace Cybertrap.UI.Kit
{
    /// <summary>The numbers behind the gauges, apart from the elements so that they can be tested.</summary>
    public static class KitGaugeMath
    {
        public const int MoodNotches = 5;

        public static int MoodLevel(int level) => Math.Min(MoodNotches, Math.Max(0, level));

        public static float Progress(float done01) => Math.Min(1f, Math.Max(0f, done01));

        /// <summary>The share of each count in the total, all zero when there is nothing to share.</summary>
        public static float[] Shares(IReadOnlyList<int> counts)
        {
            var total = 0;
            foreach (int count in counts)
            {
                total += Math.Max(0, count);
            }

            var shares = new float[counts.Count];
            for (var i = 0; i < shares.Length && total > 0; i++)
            {
                shares[i] = Math.Max(0, counts[i]) / (float)total;
            }

            return shares;
        }
    }
}
