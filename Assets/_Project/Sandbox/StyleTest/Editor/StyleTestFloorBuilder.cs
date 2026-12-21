using System.IO;
using Cybertrap.UI.Theme;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Cybertrap.Sandbox.StyleTest.Editor
{
    /// <summary>Builds the style test floor scene (T029) from the theme and the palette texture.</summary>
    public static class StyleTestFloorBuilder
    {
        private const string ThemePath = "Assets/_Project/UI/Theme/UITheme.asset";
        private const string CameraName = "Camera Isometric";
        private const string LightName = "Sun";
        private const float Half = 0.5f;

        // Host states shown on the first monitors, to see every state color on the floor.
        private static readonly int[] StateColumns =
        {
            PaletteLayout.SuspectColumn, PaletteLayout.InfectedColumn,
            PaletteLayout.EncryptedColumn, PaletteLayout.IsolatedColumn,
        };

        private static Material _material;
        private static Material _outline;
        private static Material _shadow;
        private static Mesh _quad;
        private static Transform _root;
        private static StyleVariant _variant;

        [MenuItem("Cybertrap/Art/Build style test floors (A, B, C)")]
        public static void BuildAll()
        {
            foreach (StyleVariant variant in System.Enum.GetValues(typeof(StyleVariant)))
            {
                Build(variant);
            }
        }

        public static void Build(StyleVariant variant)
        {
            var theme = AssetDatabase.LoadAssetAtPath<UITheme>(ThemePath);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            _variant = variant;
            _material = BlockoutAssets.LoadOrCreateMaterial();
            _outline = BlockoutAssets.LoadOrCreateOutlineMaterial(theme.Day.Night);
            _shadow = BlockoutAssets.LoadOrCreateShadowMaterial();
            _quad = LoadQuad();
            _root = new GameObject("StyleTestFloor_" + variant).transform;

            BuildRoom();
            BuildWorkstations();
            BuildServerRoom();
            BuildStandingEmployees();
            BuildCamera(theme.Day.Night);
            BuildLight();
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = theme.Kit.Counter;

            var path = StyleTestLayout.ScenePath(variant);
            EditorSceneManager.SaveScene(scene, path);
            AssetDatabase.SaveAssets();
            Debug.Log("Style test floor saved to " + path);
        }

        private static void BuildRoom()
        {
            var size = StyleTestLayout.FloorSize;
            Place("Floor", PaletteLayout.KitRow, PaletteLayout.KitFloorColumn, new Vector3(0f, -size.y * Half, 0f), size);

            var wallY = StyleTestLayout.WallHeight * Half;
            var back = new Vector3(size.x, StyleTestLayout.WallHeight, StyleTestLayout.WallThickness);
            var right = new Vector3(StyleTestLayout.WallThickness, StyleTestLayout.WallHeight, size.z);
            Place("WallBack", PaletteLayout.KitRow, PaletteLayout.KitWallColumn, new Vector3(0f, wallY, size.z * Half), back);
            Place("WallRight", PaletteLayout.KitRow, PaletteLayout.KitWallColumn, new Vector3(size.x * Half, wallY, 0f), right);
            BuildGlassPanels(size);
        }

        private static void BuildGlassPanels(Vector3 floor)
        {
            var panel = StyleTestLayout.GlassPanelSize;
            var inset = StyleTestLayout.WallThickness * Half + panel.z * Half;
            var first = -(StyleTestLayout.GlassPanelsPerWall - 1) * StyleTestLayout.GlassPanelSpacing * Half;
            for (var i = 0; i < StyleTestLayout.GlassPanelsPerWall; i++)
            {
                var offset = first + i * StyleTestLayout.GlassPanelSpacing;
                var backPosition = new Vector3(offset, StyleTestLayout.GlassPanelHeight, floor.z * Half - inset);
                Place("GlassBack_" + i, PaletteLayout.KitRow, PaletteLayout.KitGlassColumn, backPosition, panel);
                var rightPosition = new Vector3(floor.x * Half - inset, StyleTestLayout.GlassPanelHeight, offset);
                var rightScale = new Vector3(panel.z, panel.y, panel.x);
                Place("GlassRight_" + i, PaletteLayout.KitRow, PaletteLayout.KitGlassColumn, rightPosition, rightScale);
            }
        }

        private static void BuildWorkstations()
        {
            var index = 0;
            for (var row = 0; row < StyleTestLayout.DeskRows; row++)
            {
                for (var column = 0; column < StyleTestLayout.DeskColumns; column++)
                {
                    var x = StyleTestLayout.DeskFirstX + column * StyleTestLayout.DeskSpacingX;
                    var z = StyleTestLayout.DeskFirstZ + row * StyleTestLayout.DeskSpacingZ;
                    BuildWorkstation(index, new Vector3(x, 0f, z));
                    index++;
                }
            }
        }

        private static void BuildWorkstation(int index, Vector3 origin)
        {
            var desk = StyleTestLayout.DeskSize;
            var chair = StyleTestLayout.ChairSize;
            var name = "Workstation_" + index;
            Place(name + "_Desk", PaletteLayout.KitRow, PaletteLayout.KitDeskTopColumn, origin + Vector3.up * (desk.y * Half), desk);
            AddShadow(origin, desk.x, desk.z);

            var stateColumn = index < StateColumns.Length ? StateColumns[index] : PaletteLayout.HealthyColumn;
            var screenPosition = origin + new Vector3(0f, StyleTestLayout.ScreenHeight, StyleTestLayout.ScreenOffsetZ);
            Place(name + "_Screen", PaletteLayout.DayRow, stateColumn, screenPosition, StyleTestLayout.ScreenSize);

            var chairPosition = origin + new Vector3(0f, chair.y * Half, StyleTestLayout.ChairOffsetZ);
            Place(name + "_Chair", PaletteLayout.KitRow, PaletteLayout.KitEquipmentColumn, chairPosition, chair);
            PlaceEmployee(name, origin + new Vector3(0f, 0f, StyleTestLayout.EmployeeOffsetZ - 0.2f), chair.y);
        }

        private static void PlaceEmployee(string name, Vector3 feet, float baseHeight)
        {
            var body = StyleTestLayout.EmployeeBodySize;
            var head = StyleTestLayout.EmployeeHeadSize;
            var bodyY = baseHeight + body.y * Half;
            Place(name + "_Body", PaletteLayout.KitRow, PaletteLayout.KitClothingColumn, feet + Vector3.up * bodyY, body);
            var headY = baseHeight + body.y + head.y * Half;
            Place(name + "_Head", PaletteLayout.KitRow, PaletteLayout.KitSkinColumn, feet + Vector3.up * headY, head);
        }

        private static void BuildServerRoom()
        {
            var platform = StyleTestLayout.RackPlatformSize;
            var center = new Vector3(StyleTestLayout.RackX, platform.y * Half, StyleTestLayout.RackFirstZ + StyleTestLayout.RackSpacingZ);
            Place("RackPlatform", PaletteLayout.KitRow, PaletteLayout.KitEquipmentPlatformColumn, center, platform);
            AddShadow(center, platform.x, platform.z);

            var size = StyleTestLayout.RackSize;
            for (var i = 0; i < StyleTestLayout.RackCount; i++)
            {
                var z = StyleTestLayout.RackFirstZ + i * StyleTestLayout.RackSpacingZ;
                var position = new Vector3(StyleTestLayout.RackX, platform.y + size.y * Half, z);
                Place("Rack_" + i, PaletteLayout.KitRow, PaletteLayout.KitEquipmentColumn, position, size);
            }
        }

        private static void BuildStandingEmployees()
        {
            for (var i = 0; i < StyleTestLayout.StandingEmployees; i++)
            {
                var x = StyleTestLayout.StandingFirstX + i * StyleTestLayout.StandingSpacingX;
                var feet = new Vector3(x, 0f, StyleTestLayout.StandingZ);
                PlaceEmployee("Standing_" + i, feet, 0f);
                AddShadow(feet, StyleTestLayout.EmployeeBodySize.x, StyleTestLayout.EmployeeBodySize.z);
            }
        }

        private static Mesh LoadQuad()
        {
            var primitive = GameObject.CreatePrimitive(PrimitiveType.Quad);
            var mesh = primitive.GetComponent<MeshFilter>().sharedMesh;
            Object.DestroyImmediate(primitive);
            return mesh;
        }

        /// <summary>Track C: a soft dark quad lying under an object, a bit larger than its footprint.</summary>
        private static void AddShadow(Vector3 center, float sizeX, float sizeZ)
        {
            if (_variant != StyleVariant.C_ContactShadows)
            {
                return;
            }

            var quad = new GameObject("Shadow");
            quad.transform.SetParent(_root, false);
            quad.transform.localPosition = new Vector3(center.x, StyleTestLayout.ShadowHeight, center.z);
            quad.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            quad.transform.localScale = new Vector3(sizeX * StyleTestLayout.ShadowScale, sizeZ * StyleTestLayout.ShadowScale, 1f);
            quad.AddComponent<MeshFilter>().sharedMesh = _quad;
            quad.AddComponent<MeshRenderer>().sharedMaterial = _shadow;
        }

        private static void Place(string name, int row, int column, Vector3 position, Vector3 scale)
        {
            var box = new GameObject(name);
            box.transform.SetParent(_root, false);
            box.transform.localPosition = position;
            box.transform.localScale = scale;
            box.AddComponent<MeshFilter>().sharedMesh = BlockoutAssets.BoxForCell(column, row);
            var renderer = box.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = _variant == StyleVariant.B_Outline
                ? new[] { _material, _outline }
                : new[] { _material };
        }

        private static void BuildCamera(Color background)
        {
            var go = new GameObject(CameraName) { tag = "MainCamera" };
            var rotation = Quaternion.Euler(StyleTestLayout.CameraPitch, StyleTestLayout.CameraYaw, 0f);
            go.transform.rotation = rotation;
            go.transform.position = rotation * Vector3.back * StyleTestLayout.CameraDistance;
            var camera = go.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = StyleTestLayout.CameraOrthographicSize;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = background;
            go.AddComponent<AudioListener>();
        }

        private static void BuildLight()
        {
            var go = new GameObject(LightName);
            go.transform.rotation = Quaternion.Euler(StyleTestLayout.LightPitch, StyleTestLayout.LightYaw, 0f);
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.shadows = LightShadows.None;
        }
    }
}
