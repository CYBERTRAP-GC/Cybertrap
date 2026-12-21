namespace Cybertrap.Screens.NetworkMap.Navigation
{
    /// <summary>What the camera looks at: the world point at the centre of the screen and half the visible height.</summary>
    public readonly struct ViewState
    {
        public ViewState(float centerX, float centerY, float halfHeight)
        {
            CenterX = centerX;
            CenterY = centerY;
            HalfHeight = halfHeight;
        }

        public float CenterX { get; }
        public float CenterY { get; }

        /// <summary>Half the visible height in world units, the orthographic size of a Unity camera.</summary>
        public float HalfHeight { get; }

        public override string ToString()
        {
            return $"({CenterX}, {CenterY}) x {HalfHeight}";
        }
    }
}
