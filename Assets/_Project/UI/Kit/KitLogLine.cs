using UnityEngine.UIElements;

namespace Cybertrap.UI.Kit
{
    /// <summary>One line of a log: time, kind of event, message. Reusable, so that a list view can recycle it.</summary>
    public sealed class KitLogLine : VisualElement
    {
        private readonly Label _time;
        private readonly Label _kind;
        private readonly Label _message;

        public KitLogLine()
        {
            AddToClassList(KitClass.Row);
            AddToClassList("kit-log");
            _time = Kit.Text(string.Empty, "kit-log__time", "kit-data", KitClass.Muted);
            _kind = Kit.Text(string.Empty, "kit-log__kind", "kit-data");
            _message = Kit.Text(string.Empty, "kit-log__message", "kit-data");
            Add(_time);
            Add(_kind);
            Add(_message);
        }

        /// <param name="notable">A kind worth noticing takes a fixed amber, on top of being written.</param>
        public void Set(string time, string kind, string message, bool notable, bool selected)
        {
            _time.text = time;
            _kind.text = kind;
            _message.text = message;
            _kind.EnableInClassList("kit-log__kind--notable", notable);
            _kind.EnableInClassList(KitClass.Muted, !notable);
            EnableInClassList(KitClass.Selected, selected);
        }
    }
}
