using System;
using Cybertrap.Screens.Floors3D;
using Cybertrap.UI.Theme;
using UnityEditor;
using UnityEngine;

namespace Cybertrap.Tests.EditMode.Floors3D
{
    /// <summary>A site of 24 by 18 meters with its four sides and corners, built for one test.</summary>
    internal sealed class FloorRoom : IDisposable
    {
        public static readonly Vector3 Size = new Vector3(24f, 3f, 18f);

        private readonly GameObject _root = new GameObject(nameof(FloorRoom));

        public FloorRoom()
        {
            var outwards = new[] { Vector3.forward, Vector3.right, Vector3.back, Vector3.left };
            Sides = Array.ConvertAll(outwards, outward => new FloorSite.Side
            {
                Outward = outward, Walls = NewChild("Walls"), Curbs = NewChild("Curbs"),
            });
            Corner = new FloorSite.Corner
            {
                FirstSide = 0, SecondSide = 1, Wall = NewChild("CornerWall"), Curb = NewChild("CornerCurb"),
            };
            Site = _root.AddComponent<FloorSite>();
            Site.Initialize("room", Size, null, Sides, new[] { Corner }, Array.Empty<FloorSite.Zone>());
            Camera = NewChild("Camera").AddComponent<Camera>();
            Camera.orthographic = true;
            Camera.aspect = 16f / 9f;
            var sun = NewChild("Sun").AddComponent<Light>();
            Rig = _root.AddComponent<IsometricRig>();
            Rig.Initialize(AssetDatabase.LoadAssetAtPath<UITheme>(DataFiles.ThemeAssetPath), Camera, sun);
        }

        public FloorSite Site { get; }

        public FloorSite.Side[] Sides { get; }

        public FloorSite.Corner Corner { get; }

        public Camera Camera { get; }

        public IsometricRig Rig { get; }

        public void Dispose() => UnityEngine.Object.DestroyImmediate(_root);

        private GameObject NewChild(string name)
        {
            var child = new GameObject(name);
            child.transform.SetParent(_root.transform);
            return child;
        }
    }
}
