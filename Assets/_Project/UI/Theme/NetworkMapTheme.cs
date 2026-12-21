using UnityEngine;

namespace Cybertrap.UI.Theme
{
    /// <summary>
    /// The visual values of the Network screen prototype: colours, sizes and camera settings, all in one
    /// asset so the screen never writes a colour or a size of its own. It is temporary: when the common
    /// theme (day and crisis palettes, host state colours) is on main, these colours are replaced by the
    /// common palette and the sizes move into the common theme. Only this asset and its classes change.
    /// </summary>
    [CreateAssetMenu(fileName = "NetworkMapTheme", menuName = "Cybertrap/Network Map Theme")]
    public sealed class NetworkMapTheme : ScriptableObject
    {
        [SerializeField] private NetworkMapColors _networkMapColors = new NetworkMapColors();
        [SerializeField] private NetworkMapSizes _networkMapSizes = new NetworkMapSizes();
        [SerializeField] private NetworkMapCameraStyle _networkMapCamera = new NetworkMapCameraStyle();

        public NetworkMapColors NetworkMapColors => _networkMapColors;
        public NetworkMapSizes NetworkMapSizes => _networkMapSizes;
        public NetworkMapCameraStyle NetworkMapCamera => _networkMapCamera;
    }
}
