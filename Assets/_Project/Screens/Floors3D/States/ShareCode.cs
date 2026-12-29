using System;
using Cybertrap.Core.Model;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>
    /// The shares of the five states packed in one integer, six bits each, for the renderer user value that
    /// the proportion bar reads. The five numbers add up to <see cref="Units"/>.
    /// </summary>
    public static class ShareCode
    {
        public const int Bits = 6;
        public const int Units = (1 << Bits) - 1;

        /// <param name="minUnits">Length of the shortest segment: one host among hundreds must still show.</param>
        public static uint Encode(HostTally tally, int minUnits)
        {
            if (tally.Total == 0)
            {
                return (uint)Units;
            }

            var units = new int[HostTally.MostSevereFirst.Length];
            var sum = 0;
            var largest = 0;
            for (var state = 0; state < units.Length; state++)
            {
                var count = tally.Of((HostState)state);
                if (count > 0)
                {
                    units[state] = Math.Max(minUnits, (int)Math.Round((double)count * Units / tally.Total));
                    sum += units[state];
                    largest = units[state] > units[largest] ? state : largest;
                }
            }

            // Rounding and the floor of the short segments are paid by the longest one.
            units[largest] += Units - sum;
            var code = 0u;
            for (var state = 0; state < units.Length; state++)
            {
                code |= (uint)units[state] << (state * Bits);
            }

            return code;
        }

        public static int Decode(uint code, HostState state) => (int)(code >> ((int)state * Bits) & Units);
    }
}
