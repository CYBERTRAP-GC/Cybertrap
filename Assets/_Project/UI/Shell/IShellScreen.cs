namespace Cybertrap.UI.Shell
{
    /// <summary>
    /// What the shell asks of a screen, on a component of its scene. Each screen hides itself its own
    /// way: disabling a UIDocument, for one, throws away what was built in it. A scene without such a
    /// component is shown and hidden as a whole.
    /// </summary>
    public interface IShellScreen
    {
        /// <summary>True while the player types in a field of the screen: the number keys then do not switch.</summary>
        bool CapturesKeyboard { get; }

        /// <summary>Also called again when the room under the shell changes.</summary>
        /// <param name="coveredTop">Share of the window height, from the top, that the shell hides (0 to 1).</param>
        void OnShow(float coveredTop);

        void OnHide();
    }
}
