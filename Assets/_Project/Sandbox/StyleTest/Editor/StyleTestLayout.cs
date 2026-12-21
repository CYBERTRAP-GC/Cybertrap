using UnityEngine;

namespace Cybertrap.Sandbox.StyleTest.Editor
{
    /// <summary>Sizes and positions of the style test floor (T029), in meters. A throwaway dev scene, not the game floor (T021, T065).</summary>
    public static class StyleTestLayout
    {
        public const string SceneFolder = "Assets/_Project/Sandbox/StyleTest";
        public const string OutlineMaterialPath = SceneFolder + "/M_Outline.mat";
        public const float OutlineWidth = 0.04f;
        public const string ShadowTexturePath = SceneFolder + "/T_ContactShadow.png";
        public const string ShadowMaterialPath = SceneFolder + "/M_ContactShadow.mat";
        public const int ShadowTextureSize = 64;
        public const float ShadowOpacity = 0.45f;
        public const float ShadowPlateau = 0.58f;
        public const float ShadowScale = 1.7f;
        public const float ShadowHeight = 0.01f;

        public static string ScenePath(StyleVariant variant)
        {
            return SceneFolder + "/StyleTestFloor_" + variant + ".unity";
        }
        public const string BlockoutFolder = "Assets/_Art/3D/Blockout";
        public const string MeshesPath = BlockoutFolder + "/SM_BlockoutPalette.asset";
        public const string MaterialPath = BlockoutFolder + "/M_Palette.mat";

        public static readonly Vector3 FloorSize = new Vector3(22f, 0.2f, 14f);
        public const float WallHeight = 3f;
        public const float WallThickness = 0.2f;

        public const int DeskRows = 4;
        public const int DeskColumns = 5;
        public const float DeskSpacingX = 3.2f;
        public const float DeskSpacingZ = 2.8f;
        public const float DeskFirstX = -6.4f;
        public const float DeskFirstZ = -4.2f;

        public static readonly Vector3 DeskSize = new Vector3(1.6f, 0.75f, 0.8f);
        public static readonly Vector3 ScreenSize = new Vector3(0.6f, 0.4f, 0.05f);
        public static readonly Vector3 ChairSize = new Vector3(0.5f, 0.9f, 0.5f);
        public const float ScreenHeight = 1.0f;
        public const float ScreenOffsetZ = 0.15f;
        public const float ChairOffsetZ = -0.7f;

        public static readonly Vector3 EmployeeBodySize = new Vector3(0.4f, 0.6f, 0.25f);
        public static readonly Vector3 EmployeeHeadSize = new Vector3(0.22f, 0.22f, 0.22f);
        public const float EmployeeOffsetZ = -0.55f;
        public const int StandingEmployees = 4;
        public const float StandingFirstX = 5.5f;
        public const float StandingZ = 4.5f;
        public const float StandingSpacingX = 1.1f;

        public static readonly Vector3 RackPlatformSize = new Vector3(2.4f, 0.1f, 4.2f);
        public static readonly Vector3 GlassPanelSize = new Vector3(3.2f, 1.4f, 0.06f);
        public const int GlassPanelsPerWall = 3;
        public const float GlassPanelSpacing = 6.5f;
        public const float GlassPanelHeight = 1.7f;
        public static readonly Vector3 PlantPotSize = new Vector3(0.3f, 0.3f, 0.3f);
        public static readonly Vector3 PlantSize = new Vector3(0.6f, 0.7f, 0.6f);

        public static readonly Vector3 RackSize = new Vector3(0.6f, 2f, 0.9f);
        public const int RackCount = 3;
        public const float RackX = 9f;
        public const float RackFirstZ = -2f;
        public const float RackSpacingZ = 1.2f;

        public const float CameraPitch = 30f;
        public const float CameraYaw = 45f;
        public const float CameraDistance = 40f;
        public const float CameraOrthographicSize = 10f;

        public const float LightPitch = 50f;
        public const float LightYaw = -30f;
    }
}
