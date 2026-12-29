using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cybertrap.Core.Model;
using Cybertrap.UI.Theme;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace Cybertrap.Screens.Floors3D.Editor
{
    /// <summary>
    /// Writes Screen_Floors.unity from <see cref="FloorsLayout"/> and the 3D kit. The scene is generated:
    /// change the layout or this builder and run it again, do not edit the scene by hand.
    /// </summary>
    public static class FloorsSceneBuilder
    {
        public const string ScenePath = "Assets/_Project/Screens/Floors3D/Screen_Floors.unity";

        private const string ThemeFolder = "Assets/_Project/UI/Theme/";
        private const string Kit = "Assets/_Art/3D/Kit/";
        private const string Generated = "Assets/_Art/3D/Floors";
        private const string PalettePath = "Assets/_Art/3D/T_Palette.png";
        private const string PaletteMaterialPath = Kit + "Materials/M_Palette.mat";
        private const string LitShader = "Universal Render Pipeline/Lit";
        private const string ShareBarShader = "Cybertrap/HostShareBar";
        private const string ShareBarMaterialPath = Kit + "States/M_HostShareBar.mat";
        private const float WallHeight = 3f;
        private const float WallOffset = 0.1f;
        private const float SectorHeight = 0.002f;
        private const float TileHeight = 0.004f;
        private const float CasingDrop = 0.002f;
        private const float DeskTopHeight = 0.75f;
        private const float RackBadgeHeight = 2.3f;
        private const float RackLabelHeight = 3.1f;
        private const float CameraFarPlane = 200f;

        private static readonly Vector3 RackSize = new Vector3(0.9f, 2f, 1.35f);
        private static readonly Vector3 TileOffset = new Vector3(-0.1f, TileHeight, -0.25f);
        private static readonly Vector3 MonitorOffset = new Vector3(0f, DeskTopHeight, 0.15f);
        private static readonly Vector3 KeyboardOffset = new Vector3(-0.05f, DeskTopHeight, -0.2f);
        private static readonly Vector3 TowerOffset = new Vector3(-0.93f, 0f, -0.04f);
        private static readonly Vector3 ChairOffset = new Vector3(0f, 0f, -0.66f);
        private static readonly Vector3 DeskVolume = new Vector3(2f, 1.2f, 1.7f);
        private static readonly string[] SideNames = { "North", "East", "South", "West" };
        private static readonly Vector3[] Outwards = { Vector3.forward, Vector3.right, Vector3.back, Vector3.left };

        [MenuItem("Cybertrap/Art/Build floors scene")]
        public static void Build()
        {
            var active = SceneManager.GetActiveScene();
            if (active.isDirty)
            {
                Debug.LogError("Save or close the open scene first: building the floors replaces it.");
                return;
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var kit = new Materials();
            var theme = kit.Theme;

            var world = new GameObject("World");
            var view = NewCamera(world.transform, theme);
            var sun = NewSun(world.transform, theme);
            var rig = world.AddComponent<IsometricRig>();
            rig.Initialize(theme, view, sun);

            var sites = FloorsLayout.Sites().Select(layout => NewSite(layout, world.transform, kit)).ToArray();
            var selection = NewSelection(world.transform, kit, view, sites[0].View, out var labelBackground);
            var crisis = world.AddComponent<CrisisView>();
            Wire(crisis, ("_theme", theme), ("_sun", sun), ("_camera", view), ("_labelBackground", labelBackground));

            NewScreen(theme, world, view, rig, selection, crisis, sites);
            for (var i = 1; i < sites.Length; i++)
            {
                sites[i].gameObject.SetActive(false);
            }

            rig.Show(sites[0]);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("Floors scene written to " + ScenePath);
        }

        private static Camera NewCamera(Transform parent, UITheme theme)
        {
            var item = Group("Camera Isometric", parent);
            var view = item.AddComponent<Camera>();
            view.orthographic = true;
            view.farClipPlane = CameraFarPlane;
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = theme.Day.Night;
            return view;
        }

        // The ambient light and the lack of a sky are settings of the scene: the shell makes it the active
        // one while the screen is shown.
        private static Light NewSun(Transform parent, UITheme theme)
        {
            var light = Group("Sun", parent).AddComponent<Light>();
            light.type = LightType.Directional;
            light.shadows = LightShadows.None;
            light.color = theme.Floors.DayLight.Sun;
            light.intensity = theme.Floors.DayLight.SunIntensity;
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = theme.Floors.DayLight.Ambient;
            return light;
        }

        private static FloorSite NewSite(FloorsLayout.Site layout, Transform parent, Materials kit)
        {
            var root = Group("Site_" + layout.Id, parent).transform;
            var decor = Group("Decor", root).transform;
            var states = Group("States", root).transform;
            var walls = SideNames.Select(side => Group("Walls_" + side, root).transform).ToArray();
            var curbs = SideNames.Select(side => Group("Curbs_" + side, root).transform).ToArray();

            BuildFloor(layout, decor, kit);
            BuildSides(layout, walls, curbs, kit);
            var corners = BuildCorners(layout, root, kit);
            BuildProps(layout, decor, walls[0], kit);

            var views = new List<DeskView>();
            var zones = new List<FloorSite.Zone>();
            foreach (var zone in layout.Zones)
            {
                var first = views.Count;
                views.AddRange(zone.Desks.Select(desk => NewDesk(desk, decor, states, kit)));
                views.AddRange(zone.Racks.Select(at => NewRack(at, at == layout.AriaRack, decor, states, kit)));
                if (zone.Desks.Length > 0)
                {
                    BuildSector(zone.Floor, decor, kit);
                }

                zones.Add(new FloorSite.Zone
                {
                    DeskId = zone.DeskId,
                    Floor = zone.Desks.Length > 0 ? zone.Floor : default,
                    LabelAnchor = zone.Racks.Length > 0 ? Above(zone.Racks) : default,
                    FirstStation = first,
                    StationCount = views.Count - first,
                });
            }

            var floor = root.gameObject.AddComponent<FloorStateView>();
            floor.Initialize(kit.Theme, views.ToArray());
            var sides = Outwards
                .Select((outward, i) => new FloorSite.Side
                {
                    Outward = outward, Walls = walls[i].gameObject, Curbs = curbs[i].gameObject,
                })
                .ToArray();
            var site = root.gameObject.AddComponent<FloorSite>();
            site.Initialize(layout.Id, new Vector3(layout.Width, WallHeight, layout.Depth), floor, sides, corners,
                zones.ToArray());
            return site;
        }

        private static Vector3 Above(Vector3[] racks)
        {
            var center = racks.Aggregate(Vector3.zero, (sum, rack) => sum + rack) / racks.Length;
            return new Vector3(center.x, RackLabelHeight, center.z);
        }

        private static void BuildFloor(FloorsLayout.Site layout, Transform parent, Materials kit)
        {
            for (var i = 0; i < layout.Width; i++)
            {
                for (var j = 0; j < layout.Depth; j++)
                {
                    var name = (i + j) % 2 == 0 ? "SM_Floor" : "SM_Floor_Alt";
                    var at = new Vector3(-layout.Width / 2f + 0.5f + i, 0f, -layout.Depth / 2f + 0.5f + j);
                    Place(kit, "Architecture/" + name, parent, at);
                }
            }
        }

        // The layout gives the north and east walls and the south and west curbs; the other two sides are
        // the same pieces after half a turn about the room centre.
        private static void BuildSides(FloorsLayout.Site layout, Transform[] walls, Transform[] curbs, Materials kit)
        {
            var x = layout.Width / 2f + WallOffset;
            var z = layout.Depth / 2f + WallOffset;
            for (var k = 0; k < layout.Width / 2; k++)
            {
                var along = -layout.Width / 2f + 1f + 2f * k;
                var wall = "Architecture/" + layout.NorthWall(k);
                Place(kit, wall, walls[0], new Vector3(along, 0f, z));
                Place(kit, wall, walls[2], new Vector3(-along, 0f, -z), 180f);
                Place(kit, "Architecture/SM_Curb", curbs[2], new Vector3(along, 0f, -z));
                Place(kit, "Architecture/SM_Curb", curbs[0], new Vector3(-along, 0f, z), 180f);
            }

            for (var k = 0; k < layout.Depth / 2; k++)
            {
                var along = -layout.Depth / 2f + 1f + 2f * k;
                var wall = "Architecture/" + layout.EastWall(k);
                Place(kit, wall, walls[1], new Vector3(x, 0f, along), 90f);
                Place(kit, wall, walls[3], new Vector3(-x, 0f, -along), 270f);
                Place(kit, "Architecture/SM_Curb", curbs[3], new Vector3(-x, 0f, along), 90f);
                Place(kit, "Architecture/SM_Curb", curbs[1], new Vector3(x, 0f, -along), 270f);
            }
        }

        private static FloorSite.Corner[] BuildCorners(FloorsLayout.Site layout, Transform root, Materials kit)
        {
            var corners = new List<FloorSite.Corner>();
            foreach (var (first, second) in new[] { (0, 1), (2, 1), (2, 3), (0, 3) })
            {
                var outward = Outwards[first] + Outwards[second];
                var at = new Vector3(outward.x * (layout.Width / 2f + WallOffset), 0f,
                    outward.z * (layout.Depth / 2f + WallOffset));
                var name = SideNames[first] + SideNames[second];
                var wall = Group("Corner_Wall_" + name, root);
                var curb = Group("Corner_Curb_" + name, root);
                Place(kit, "Architecture/SM_Wall_Corner", wall.transform, at);
                Place(kit, "Architecture/SM_Curb_Corner", curb.transform, at);
                corners.Add(new FloorSite.Corner { FirstSide = first, SecondSide = second, Wall = wall, Curb = curb });
            }

            return corners.ToArray();
        }

        private static void BuildProps(FloorsLayout.Site layout, Transform parent, Transform northWall, Materials kit)
        {
            foreach (var partition in layout.Partitions)
            {
                var step = partition.AlongX ? Vector3.right : Vector3.forward;
                for (var k = 0; k < partition.Panels; k++)
                {
                    var name = k == partition.Door ? "SM_Partition_Door" : "SM_Partition_Glass";
                    var at = partition.Start + step * (1f + 2f * k);
                    Place(kit, "Architecture/" + name, parent, at, partition.AlongX ? 0f : 90f);
                }
            }

            // Hung on the north wall: it goes when the wall goes.
            Outlined(Place(kit, "Servers/SM_NetworkBox", northWall, layout.NetworkBox), kit);
            if (layout.Platform.HasValue)
            {
                Outlined(Place(kit, "Servers/SM_Platform_Aria", parent, layout.Platform.Value), kit);
            }
        }

        private static DeskView NewDesk(FloorsLayout.Desk desk, Transform decor, Transform states, Materials kit)
        {
            var at = desk.Position;
            Outlined(Place(kit, "Workstation/SM_Desk_A", decor, at), kit);
            var monitor = Place(kit, "Workstation/SM_Monitor_" + desk.Screens, decor, at + MonitorOffset);
            monitor.sharedMaterials = new[] { kit.Palette, kit.HostScreen };
            Outlined(monitor, kit);
            Outlined(Place(kit, "Workstation/SM_Keyboard", decor, at + KeyboardOffset), kit);
            Outlined(Place(kit, "Workstation/SM_Tower", decor, at + TowerOffset), kit);
            Outlined(Place(kit, "Workstation/SM_Chair", decor, at + ChairOffset), kit);

            var tile = Place(kit, "States/SM_StateTile", states, at + TileOffset);
            tile.sharedMaterial = kit.HostTile;
            var badgeAt = at + new Vector3(0f, kit.Theme.Floors.HostState.BadgeHeight, MonitorOffset.z);
            var badge = Spawn("Badge", states, kit.BadgeQuad, badgeAt, 0f, kit.HostBadge);
            var bar = Spawn("Bar", states, kit.BadgeQuad, badgeAt, 0f, kit.HostBar);
            bar.enabled = false;

            var footprint = new Bounds(at + new Vector3(TileOffset.x, DeskVolume.y / 2f, TileOffset.z), DeskVolume);
            return new DeskView(string.Empty, HostState.Healthy, at + new Vector3(0f, 0f, MonitorOffset.z),
                footprint, monitor, tile, badge, null, bar);
        }

        // A rack is one server: its status bands carry the state, without a floor tile.
        private static DeskView NewRack(Vector3 at, bool aria, Transform decor, Transform states, Materials kit)
        {
            var rack = Place(kit, "Servers/" + (aria ? "SM_Rack_Aria" : "SM_Rack"), decor, at);
            rack.sharedMaterials = new[] { kit.Palette, kit.HostScreen };
            Outlined(rack, kit);
            var badge = Spawn("Badge", states, kit.BadgeQuad, at + Vector3.up * RackBadgeHeight, 0f, kit.HostBadge);
            var footprint = new Bounds(at + Vector3.up * (RackSize.y / 2f), RackSize);
            return new DeskView(string.Empty, HostState.Healthy, at + Vector3.up * (RackSize.y / 2f), footprint,
                rack, null, badge, null);
        }

        private static void BuildSector(Rect area, Transform parent, Materials kit)
        {
            var at = new Vector3(area.center.x, SectorHeight, area.center.y);
            var sector = Spawn("Sector", parent, kit.SectorQuad, at, 0f, kit.Palette);
            sector.transform.localScale = new Vector3(area.width, 1f, area.height);
        }

        private static SelectionView NewSelection(Transform world, Materials kit, Camera view, FloorStateView floor,
            out Graphic labelBackground)
        {
            var theme = kit.Theme;
            var style = theme.Floors.Selection;
            var canvasObject = new GameObject("SelectionCanvas", typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(world, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = view;
            canvas.planeDistance = 1f;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;

            var label = Box("Label", canvasObject.transform);
            label.pivot = new Vector2(0.5f, 0f);
            label.anchoredPosition = new Vector2(0f, style.LeaderLength);
            label.gameObject.AddComponent<UnityEngine.UI.Image>().color = theme.Day.Text;
            var leader = Box("Leader", label);
            leader.anchorMin = leader.anchorMax = new Vector2(0.5f, 0f);
            leader.pivot = new Vector2(0.5f, 1f);
            leader.sizeDelta = new Vector2(style.BorderWidth, style.LeaderLength);
            leader.gameObject.AddComponent<UnityEngine.UI.Image>().color = theme.Day.Text;
            var inner = Box("Background", label);
            Stretch(inner, style.BorderWidth);
            var background = inner.gameObject.AddComponent<UnityEngine.UI.Image>();
            background.color = theme.Day.Slate;
            labelBackground = background;
            var textBox = Box("Name", label);
            Stretch(textBox, 0f);
            var text = textBox.gameObject.AddComponent<Text>();
            text.font = style.LabelFont;
            text.fontSize = style.FontSize;
            text.color = theme.Day.Text;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;

            var deskMarker = NewMarker("SelectionMarker", world, kit, kit.SelectionSquare, kit.SelectionCasing);
            var rackMarker = NewMarker("RackSelectionMarker", world, kit, kit.RackSquare, kit.RackCasing);
            label.gameObject.SetActive(false);

            var selection = world.gameObject.AddComponent<SelectionView>();
            Wire(selection, ("_theme", theme), ("_floor", floor), ("_camera", view), ("_marker", deskMarker),
                ("_rackMarker", rackMarker), ("_label", label), ("_hostName", text));
            return selection;
        }

        private static MeshRenderer NewMarker(string name, Transform parent, Materials kit, Mesh dashes, Mesh casing)
        {
            var marker = Spawn(name, parent, dashes, Vector3.zero, 0f, kit.Marker);
            Spawn("Casing", marker.transform, casing, Vector3.down * CasingDrop, 0f, kit.Casing);
            marker.gameObject.SetActive(false);
            return marker;
        }

        private static void NewScreen(UITheme theme, GameObject world, Camera view, IsometricRig rig,
            SelectionView selection, CrisisView crisis, FloorSite[] sites)
        {
            var item = new GameObject("FloorsScreen");
            item.AddComponent<UIDocument>().panelSettings = LoadOrCopyPanelSettings();
            var styles = new[]
            {
                Load<StyleSheet>(ThemeFolder + "Kit.uss"), Load<StyleSheet>(ThemeFolder + "Floors.uss"),
            };
            item.AddComponent<FloorsScreen>()
                .Initialize(theme, styles, world, view, rig, selection, crisis, sites);
        }

        private static PanelSettings LoadOrCopyPanelSettings()
        {
            const string path = ThemeFolder + "FloorsPanelSettings.asset";
            if (AssetDatabase.LoadAssetAtPath<PanelSettings>(path) == null)
            {
                AssetDatabase.CopyAsset(ThemeFolder + "SocPanelSettings.asset", path);
            }

            return Load<PanelSettings>(path);
        }

        private static GameObject Group(string name, Transform parent)
        {
            var item = new GameObject(name);
            item.transform.SetParent(parent, false);
            return item;
        }

        private static MeshRenderer Spawn(string name, Transform parent, Mesh mesh, Vector3 local, float yaw,
            params Material[] materials)
        {
            var item = Group(name, parent);
            item.transform.localPosition = local;
            item.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            item.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = item.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = materials;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            return renderer;
        }

        // The second slot of a piece is its glass pane for a partition, its unlit screens otherwise.
        private static MeshRenderer Place(Materials kit, string piece, Transform parent, Vector3 local,
            float yaw = 0f)
        {
            var mesh = Load<GameObject>($"{Kit}{piece}.fbx").GetComponentInChildren<MeshFilter>().sharedMesh;
            var name = Path.GetFileName(piece);
            var second = name.StartsWith("SM_Partition") ? kit.Glass : kit.Screen;
            var slots = mesh.subMeshCount > 1 ? new[] { kit.Palette, second } : new[] { kit.Palette };
            return Spawn(name, parent, mesh, local, yaw, slots);
        }

        // Outlines go on furniture only: the architecture has its own edges.
        private static void Outlined(MeshRenderer renderer, Materials kit)
        {
            var mesh = renderer.GetComponent<MeshFilter>().sharedMesh;
            var materials = Enumerable.Repeat(kit.Outline, mesh.subMeshCount).ToArray();
            Spawn("Outline", renderer.transform, mesh, Vector3.zero, 0f, materials);
        }

        private static RectTransform Box(string name, Transform parent)
        {
            var item = new GameObject(name, typeof(RectTransform));
            item.transform.SetParent(parent, false);
            return (RectTransform)item.transform;
        }

        private static void Stretch(RectTransform rect, float inset)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.one * inset;
            rect.offsetMax = -Vector2.one * inset;
        }

        private static void Wire(Object component, params (string field, Object value)[] fields)
        {
            var data = new SerializedObject(component);
            foreach (var (field, value) in fields)
            {
                data.FindProperty(field).objectReferenceValue = value;
            }

            data.ApplyModifiedPropertiesWithoutUndo();
        }

        private static T Load<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                throw new FileNotFoundException("Missing asset", path);
            }

            return asset;
        }

        /// <summary>The materials and meshes of the floors, created when the repository does not have them.</summary>
        private sealed class Materials
        {
            public Materials()
            {
                Directory.CreateDirectory(Generated);
                AssetDatabase.Refresh();
                Theme = Load<UITheme>(ThemeFolder + "UITheme.asset");
                Palette = LoadOrCreatePalette();
                Screen = Load<Material>(Kit + "Materials/M_Screen.mat");
                Glass = Load<Material>(Kit + "Materials/M_Glass.mat");
                Outline = Load<Material>(Kit + "Materials/M_Outline.mat");
                HostScreen = Load<Material>(Kit + "States/M_HostScreen.mat");
                HostTile = Load<Material>(Kit + "States/M_HostTile.mat");
                HostBadge = Load<Material>(Kit + "States/M_HostBadge.mat");
                HostBar = LoadOrCreateShareBar(Theme);
                Marker = Load<Material>(Kit + "States/M_SelectionMarker.mat");
                Casing = Load<Material>(Kit + "States/M_SelectionCasing.mat");
                BadgeQuad = Load<Mesh>(Kit + "States/BadgeQuad.asset");
                SelectionSquare = Load<Mesh>(Kit + "States/SelectionSquare.asset");
                SelectionCasing = Load<Mesh>(Kit + "States/SelectionCasing.asset");
                var style = Theme.Floors.Selection;
                RackSquare = LoadOrCreate("SM_RackSelection", () => DashedSquare.Build(RackSize.x, RackSize.z,
                    style.LineWidth, style.DashLength, style.GapLength));
                RackCasing = LoadOrCreate("SM_RackSelectionCasing", () => DashedSquare.Build(RackSize.x,
                    RackSize.z, style.LineWidth, style.DashLength, style.GapLength, style.CasingWidth));
                SectorQuad = LoadOrCreate("SM_FloorSector", NewSectorQuad);
            }

            public UITheme Theme { get; }
            public Material Palette { get; }
            public Material Screen { get; }
            public Material Glass { get; }
            public Material Outline { get; }
            public Material HostScreen { get; }
            public Material HostTile { get; }
            public Material HostBadge { get; }
            public Material HostBar { get; }
            public Material Marker { get; }
            public Material Casing { get; }
            public Mesh BadgeQuad { get; }
            public Mesh SelectionSquare { get; }
            public Mesh SelectionCasing { get; }
            public Mesh RackSquare { get; }
            public Mesh RackCasing { get; }
            public Mesh SectorQuad { get; }

            private static Material LoadOrCreatePalette()
            {
                var material = AssetDatabase.LoadAssetAtPath<Material>(PaletteMaterialPath);
                if (material != null)
                {
                    return material;
                }

                material = new Material(Shader.Find(LitShader)) { name = "M_Palette", enableInstancing = true };
                material.SetTexture("_BaseMap", Load<Texture2D>(PalettePath));
                material.SetFloat("_Smoothness", 0f);
                material.SetFloat("_Metallic", 0f);
                material.SetFloat("_SpecularHighlights", 0f);
                material.SetFloat("_EnvironmentReflections", 0f);
                material.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
                material.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
                AssetDatabase.CreateAsset(material, PaletteMaterialPath);
                return material;
            }

            // The values are the theme's, rewritten at each build so that a change in the theme reaches it.
            private static Material LoadOrCreateShareBar(UITheme theme)
            {
                var material = AssetDatabase.LoadAssetAtPath<Material>(ShareBarMaterialPath);
                if (material == null)
                {
                    material = new Material(Shader.Find(ShareBarShader)) { name = "M_HostShareBar" };
                    AssetDatabase.CreateAsset(material, ShareBarMaterialPath);
                }

                var style = theme.Floors.HostState;
                material.SetTexture("_Palette", Load<Texture2D>(PalettePath));
                material.SetVector("_Size", new Vector4(style.BarWidth, style.BarHeight));
                material.SetFloat("_Drop", style.BarDrop);
                material.SetFloat("_Border", style.BarBorder);
                material.SetFloat("_StateStep", HostStatePalette.ColumnStep);
                material.SetVector("_HealthyUv",
                    PaletteLayout.CellCenterUv(PaletteLayout.HealthyColumn, PaletteLayout.DayRow));
                material.SetVector("_DarkUv",
                    PaletteLayout.CellCenterUv(PaletteLayout.NightColumn, PaletteLayout.DayRow));
                EditorUtility.SetDirty(material);
                return material;
            }

            private static Mesh LoadOrCreate(string name, System.Func<Mesh> build)
            {
                var path = $"{Generated}/{name}.asset";
                var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if (mesh != null)
                {
                    return mesh;
                }

                mesh = build();
                mesh.name = name;
                AssetDatabase.CreateAsset(mesh, path);
                return mesh;
            }

            // A square meter of floor, facing up, on the palette cell of the zone floor.
            private static Mesh NewSectorQuad()
            {
                var uv = PaletteLayout.CellCenterUv(PaletteLayout.KitFloorSectorColumn, PaletteLayout.KitRow);
                var mesh = new Mesh
                {
                    vertices = new[]
                    {
                        new Vector3(-0.5f, 0f, -0.5f), new Vector3(-0.5f, 0f, 0.5f),
                        new Vector3(0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, -0.5f),
                    },
                    uv = new[] { uv, uv, uv, uv },
                    normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up },
                    triangles = new[] { 0, 1, 2, 0, 2, 3 },
                };
                mesh.RecalculateBounds();
                return mesh;
            }
        }
    }
}
