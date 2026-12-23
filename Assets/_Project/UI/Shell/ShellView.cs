using Cybertrap.UI.Theme;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cybertrap.UI.Shell
{
    /// <summary>
    /// The interface drawn over every screen, in its own panel above theirs. It loads nothing:
    /// whoever opens it gives what it reads and the palette state.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class ShellView : MonoBehaviour
    {
        [Tooltip("The layout and fixed tints of the shared interface, from the theme folder.")]
        [SerializeField] private StyleSheet _styleSheet;

        private TopBanner _banner;

        public void Show(ShellContext context, PaletteSet palette)
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            root.styleSheets.Add(_styleSheet);
            // The panel covers the whole window: only what is drawn on it may take the pointer.
            root.pickingMode = PickingMode.Ignore;
            _banner = new TopBanner(context, palette);
            root.Add(_banner.Root);
            _banner.Refresh();
        }

        private void LateUpdate()
        {
            _banner?.Refresh();
        }
    }
}
