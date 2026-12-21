namespace Cybertrap.Sandbox.StyleTest.Editor
{
    /// <summary>The three render tracks compared by T029 (mockup board 06).</summary>
    public enum StyleVariant
    {
        /// <summary>A: flat colors, no outline, no shadow.</summary>
        A_Flat,

        /// <summary>B: flat colors and a dark outline around each volume.</summary>
        B_Outline,

        /// <summary>C: flat colors and a soft shadow under each object.</summary>
        C_ContactShadows,
    }
}
