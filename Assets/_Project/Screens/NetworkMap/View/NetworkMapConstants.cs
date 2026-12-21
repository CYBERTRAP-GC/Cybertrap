namespace Cybertrap.Screens.NetworkMap.View
{
    /// <summary>Technical constants of the Network screen view. Visual values are in the UI theme.</summary>
    public static class NetworkMapConstants
    {
        /// <summary>Font built into Unity, used until the project fonts are imported (IBM Plex, ASSET_NEEDS).</summary>
        public const string BuiltinFontName = "LegacyRuntime.ttf";

        /// <summary>A TextMesh line is about fontSize x characterSize / 10 world units high.</summary>
        public const float TextMeshPointsPerUnit = 10f;

        /// <summary>Side of the textures the shapes are made from, in pixels.</summary>
        public const int ShapeTextureSize = 64;

        /// <summary>Drawing order, back to front.</summary>
        public const int SiteOrder = 0;
        public const int VlanOrder = 10;
        public const int AttachmentOrder = 20;
        public const int LinkOrder = 30;
        public const int NodeOrder = 40;
        public const int TextOrder = 50;

        /// <summary>A border is drawn as a box one step behind its fill.</summary>
        public const int BorderOrderOffset = -1;

        public const float DiamondAngleDegrees = 45f;
        public const float CameraDistance = 10f;
    }
}
