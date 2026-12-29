using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Cybertrap.Screens.Floors3D.Editor
{
    /// <summary>
    /// Where everything stands on the floor of each site, in meters, x east and z north, the room centred on
    /// the origin. This is the intermediate layout of the four sites: the decor of Paris (T065, T072) and the
    /// final floors of the other sites (T077, T088, T089) replace it. One desk stands for a group of hosts, one
    /// rack for one server; site and desk ids are the ones of the IT model.
    /// </summary>
    internal static class FloorsLayout
    {
        public readonly struct Desk
        {
            public Desk(float x, float z, int screens)
            {
                Position = new Vector3(x, 0f, z);
                Screens = screens;
            }

            public Vector3 Position { get; }

            public int Screens { get; }
        }

        public sealed class Zone
        {
            public string DeskId;
            public Vector3 LabelAnchor;

            /// <summary>The tinted floor of the zone: west, east, south and north edges.</summary>
            public Rect Floor;

            public Desk[] Desks = Array.Empty<Desk>();
            public Vector3[] Racks = Array.Empty<Vector3>();
        }

        /// <summary>A straight run of glazed panels, two meters each, from its west or south end.</summary>
        public readonly struct Partition
        {
            public Partition(float x, float z, bool alongX, int panels, int door = NoDoor)
            {
                Start = new Vector3(x, 0f, z);
                AlongX = alongX;
                Panels = panels;
                Door = door;
            }

            public const int NoDoor = -1;

            public Vector3 Start { get; }

            public bool AlongX { get; }

            public int Panels { get; }

            public int Door { get; }
        }

        public sealed class Site
        {
            public string Id;
            public int Width;
            public int Depth;

            /// <summary>Wall piece of the panel at this index, on the north and on the east side.</summary>
            public Func<int, string> NorthWall;

            public Func<int, string> EastWall;
            public Zone[] Zones = Array.Empty<Zone>();
            public Partition[] Partitions = Array.Empty<Partition>();
            public Vector3 NetworkBox;

            /// <summary>Set only where ARIA runs: its platform and the rack that holds it.</summary>
            public Vector3? Platform;

            public Vector3? AriaRack;
        }

        private const string Wall = "SM_Wall";
        private const string Bay = "SM_Wall_Bay";
        private const float PlatformHeight = 0.15f;

        public static IEnumerable<Site> Sites()
        {
            yield return Paris();
            yield return London();
            yield return Stockholm();
            yield return Istanbul();
        }

        private static string Alternate(int panel) => panel % 2 == 1 ? Bay : Wall;

        // Rows run from the front to the back; one desk in three has a second screen.
        private static Desk[] Block(float[] xs, float[] zs) => zs
            .SelectMany((z, row) => xs.Select((x, column) => new Desk(x, z, (row + column) % 3 == 0 ? 2 : 1)))
            .ToArray();

        private static Rect Area(float west, float east, float south, float north) =>
            Rect.MinMaxRect(west, south, east, north);

        private static Site Paris()
        {
            var racks = new[] { -1.2f, 0f, 1.2f }
                .SelectMany(x => new[] { -0.65f, 0.65f }.Select(z => new Vector3(3f + x, PlatformHeight, 7.1f + z)))
                .ToArray();
            return new Site
            {
                Id = "paris",
                Width = 24,
                Depth = 18,
                NorthWall = Alternate,
                EastWall = Alternate,
                NetworkBox = new Vector3(-7f, 1.6f, 8.95f),
                Platform = new Vector3(3f, 0f, 7.1f),
                AriaRack = new Vector3(3f, PlatformHeight, 6.45f),
                Partitions = new[]
                {
                    new Partition(0f, 5f, true, 3, 1), new Partition(0f, 5f, false, 2),
                    new Partition(6f, 5f, false, 2), new Partition(4f, -9f, false, 3),
                    new Partition(4f, -3f, true, 4, 1),
                },
                Zones = new[]
                {
                    new Zone
                    {
                        DeskId = "paris-backoffice", Floor = Area(-11.7f, 1.3f, -7.9f, -2.9f),
                        LabelAnchor = new Vector3(-13.2f, 0f, -5f),
                        Desks = Block(new[] { -10.2f, -7.6f, -5f, -2.4f, 0.2f }, new[] { -6.6f, -3.9f }),
                    },
                    new Zone
                    {
                        DeskId = "paris-finance", Floor = Area(-10.9f, -2.9f, 0.4f, 5.4f),
                        LabelAnchor = new Vector3(-13.2f, 0f, 2.8f),
                        Desks = Block(new[] { -9.4f, -6.8f, -4.2f }, new[] { 1.7f, 4.4f }),
                    },
                    new Zone
                    {
                        DeskId = "paris-it", Floor = Area(0.3f, 8.6f, 0.6f, 3.2f),
                        LabelAnchor = new Vector3(3.35f, 0.2f, -0.55f),
                        Desks = Block(new[] { 1.9f, 4.6f, 7.3f }, new[] { 1.8f }),
                    },
                    new Zone
                    {
                        DeskId = "paris-direction", Floor = Area(4.3f, 11.8f, -8.8f, -3.2f),
                        LabelAnchor = new Vector3(10f, 0f, -10f),
                        Desks = new[] { new Desk(5.8f, -6f, 2), new Desk(8.2f, -6f, 2), new Desk(10.6f, -6f, 2) },
                    },
                    new Zone
                    {
                        DeskId = "paris-serveurs", LabelAnchor = new Vector3(2.4f, 3.5f, 9f), Racks = racks,
                    },
                },
            };
        }

        private static Site London() => new Site
        {
            Id = "london",
            Width = 22,
            Depth = 16,
            NorthWall = _ => Wall,
            EastWall = _ => Wall,
            NetworkBox = new Vector3(-7f, 1.6f, 7.95f),
            Partitions = new[] { new Partition(5f, 4f, true, 3, 1), new Partition(5f, 4f, false, 2) },
            Zones = new[]
            {
                new Zone
                {
                    DeskId = "londres-marches", Floor = Area(-8.9f, -0.7f, -4.1f, 1.2f),
                    LabelAnchor = new Vector3(-4.8f, 0f, -5f),
                    Desks = Block(new[] { -7.4f, -4.8f, -2.2f }, new[] { -2.8f, -0.1f }),
                },
                new Zone
                {
                    DeskId = "londres-support", Floor = Area(1.1f, 6.7f, -4.1f, 1.2f),
                    LabelAnchor = new Vector3(3.9f, 0f, -5f),
                    Desks = Block(new[] { 2.6f, 5.2f }, new[] { -2.8f, -0.1f }),
                },
                new Zone
                {
                    DeskId = "londres-serveurs", LabelAnchor = new Vector3(8f, 3.5f, 8f),
                    Racks = new[] { new Vector3(7f, 0f, 6f), new Vector3(8.2f, 0f, 6f), new Vector3(9.4f, 0f, 6f) },
                },
            },
        };

        private static Site Stockholm() => new Site
        {
            Id = "stockholm",
            Width = 16,
            Depth = 14,
            NorthWall = Alternate,
            EastWall = _ => Bay,
            NetworkBox = new Vector3(-5f, 1.6f, 6.95f),
            Partitions = new[] { new Partition(2f, 3f, true, 3, 1), new Partition(2f, 3f, false, 2) },
            Zones = new[]
            {
                new Zone
                {
                    DeskId = "stockholm-bureaux", Floor = Area(-5.1f, 0.5f, -3.9f, 1.4f),
                    LabelAnchor = new Vector3(-2.3f, 0f, -4.8f),
                    Desks = Block(new[] { -3.6f, -1f }, new[] { -2.6f, 0.1f }),
                },
                new Zone
                {
                    DeskId = "stockholm-technique", LabelAnchor = new Vector3(5f, 3.5f, 7f),
                    Racks = new[] { new Vector3(4.4f, 0f, 5.2f), new Vector3(5.6f, 0f, 5.2f) },
                },
            },
        };

        private static Site Istanbul() => new Site
        {
            Id = "istanbul",
            Width = 18,
            Depth = 14,
            NorthWall = Alternate,
            EastWall = Alternate,
            NetworkBox = new Vector3(-5f, 1.6f, 6.95f),
            Partitions = new[] { new Partition(3f, 3f, true, 3, 1), new Partition(3f, 3f, false, 2) },
            Zones = new[]
            {
                new Zone
                {
                    DeskId = "istanbul-bureaux", Floor = Area(-6.9f, 1.3f, -3.9f, 1.4f),
                    LabelAnchor = new Vector3(-2.8f, 0f, -4.8f),
                    Desks = Block(new[] { -5.4f, -2.8f, -0.2f }, new[] { -2.6f, 0.1f }),
                },
                new Zone
                {
                    DeskId = "istanbul-technique", LabelAnchor = new Vector3(6f, 3.5f, 7f),
                    Racks = new[] { new Vector3(5.4f, 0f, 5.2f), new Vector3(6.6f, 0f, 5.2f) },
                },
            },
        };
    }
}
