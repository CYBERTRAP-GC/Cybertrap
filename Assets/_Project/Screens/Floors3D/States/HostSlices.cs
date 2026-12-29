using System;
using System.Collections.Generic;
using Cybertrap.Core.Model;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>Which hosts each desk of a zone stands for.</summary>
    public static class HostSlices
    {
        /// <summary>
        /// Cuts the hosts of a desk of the IT model into one run per desk of the floor, in model order. Runs
        /// differ by one host at most, so a host always shows on the same desk.
        /// </summary>
        public static int[][] Split(ItModel model, string deskId, int stations)
        {
            if (stations <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(stations), stations, "a zone needs a desk");
            }

            var desk = IndexOf(model, deskId);
            var hosts = new List<int>();
            foreach (var host in model.Hosts)
            {
                if (host.DeskIndex == desk)
                {
                    hosts.Add(host.Index);
                }
            }

            var slices = new int[stations][];
            for (var i = 0; i < stations; i++)
            {
                var from = i * hosts.Count / stations;
                var to = (i + 1) * hosts.Count / stations;
                slices[i] = hosts.GetRange(from, to - from).ToArray();
            }

            return slices;
        }

        private static int IndexOf(ItModel model, string deskId)
        {
            foreach (var desk in model.Desks)
            {
                if (desk.Id == deskId)
                {
                    return desk.Index;
                }
            }

            throw new ArgumentException($"the IT model has no desk '{deskId}'", nameof(deskId));
        }
    }
}
