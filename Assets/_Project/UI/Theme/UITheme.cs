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

        [Header("Network screen")]
        [SerializeField] private NetworkMapSizes _networkMapSizes = new NetworkMapSizes();
        [SerializeField] private NetworkMapCameraStyle _networkMapCamera = new NetworkMapCameraStyle();

        [Header("Shared interface")]
        [SerializeField] private ShellStyle _shell = new ShellStyle();

        [Header("3D floors")]
        [SerializeField] private FloorStyle _floors = new FloorStyle();

        /// <summary>Normal working day (Crisis01 = 0).</summary>
        public PaletteSet Day => _day;

        /// <summary>Declared crisis (Crisis01 = 1).</summary>
        public PaletteSet Crisis => _crisis;

        public HostStateColors HostStates => _hostStates;

        /// <summary>Base tones of the 3D kit.</summary>
        public KitTones Kit => _kit;

        /// <summary>Sizes of the Network screen (US21). Its colours come from the palette above.</summary>
        public NetworkMapSizes NetworkMapSizes => _networkMapSizes;

        /// <summary>Zoom and pan settings of the Network screen.</summary>
        public NetworkMapCameraStyle NetworkMapCamera => _networkMapCamera;

        /// <summary>Banner and screen bar settings.</summary>
        public ShellStyle Shell => _shell;

        /// <summary>Host states, selection and crisis light on the 3D floors.</summary>
        public FloorStyle Floors => _floors;
    }
}
