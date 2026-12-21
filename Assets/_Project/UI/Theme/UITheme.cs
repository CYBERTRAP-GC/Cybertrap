using UnityEngine;

namespace Cybertrap.UI.Theme
{
    /// <summary>
    /// The single theme asset (CONVENTIONS section 5): every visual value of the game is read here.
    /// It holds Unity-side data only, no game state and no balance. The 3D light and the interface
    /// read the same values. The animated switch from day to crisis (Crisis01) is not here yet (T111, T112).
    /// </summary>
    [CreateAssetMenu(fileName = "UITheme", menuName = "Cybertrap/UI Theme")]
    public sealed class UITheme : ScriptableObject
    {
        [SerializeField] private PaletteSet day;
        [SerializeField] private PaletteSet crisis;
        [SerializeField] private HostStateColors hostStates;

        /// <summary>Normal working day (Crisis01 = 0).</summary>
        public PaletteSet Day => day;

        /// <summary>Declared crisis (Crisis01 = 1).</summary>
        public PaletteSet Crisis => crisis;

        public HostStateColors HostStates => hostStates;
    }
}
