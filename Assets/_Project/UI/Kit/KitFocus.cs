using UnityEngine.UIElements;

namespace Cybertrap.UI.Kit
{
    /// <summary>
    /// Shows the focus ring for the keyboard only: a mouse click keeps the focus on the control, so the root
    /// remembers which of the two was used last.
    /// </summary>
    public static class KitFocus
    {
        private const string PointerClass = "kit--pointer";

        public static void Track(VisualElement root)
        {
            root.RegisterCallback<PointerDownEvent>(_ => root.AddToClassList(PointerClass), TrickleDown.TrickleDown);
            root.RegisterCallback<KeyDownEvent>(_ => root.RemoveFromClassList(PointerClass), TrickleDown.TrickleDown);
            root.RegisterCallback<NavigationMoveEvent>(_ => root.RemoveFromClassList(PointerClass),
                TrickleDown.TrickleDown);
        }
    }
}
