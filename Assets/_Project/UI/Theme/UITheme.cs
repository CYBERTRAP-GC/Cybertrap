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
        [SerializeField] private PaletteSet _day;
        [SerializeField] private PaletteSet _crisis;
        [SerializeField] private HostStateColors _hostStates;
        [SerializeField] private KitTones _kit;

        /// <summary>Normal working day (Crisis01 = 0).</summary>
        public PaletteSet Day => _day;

        /// <summary>Declared crisis (Crisis01 = 1).</summary>
        public PaletteSet Crisis => _crisis;

        public HostStateColors HostStates => _hostStates;

        /// <summary>Base tones of the 3D kit.</summary>
        public KitTones Kit => _kit;
    }
}
