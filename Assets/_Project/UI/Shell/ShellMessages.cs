using Cybertrap.UI.Theme;
using UnityEngine.UIElements;

namespace Cybertrap.UI.Shell
{
    /// <summary>
    /// The two messages of the shell, in the room left to the screen: a notice that goes away by itself,
    /// and a note that stays until it is replaced.
    /// </summary>
    public sealed class ShellMessages
    {
        public const string NoticeName = "shell-notice";
        public const string NoteName = "shell-note";

        private readonly Label _notice;
        private readonly Label _note;
        private readonly float _noticeSeconds;
        private float _noticeEnd;

        public ShellMessages(PaletteSet palette, float noticeSeconds)
        {
            _noticeSeconds = noticeSeconds;
            Root = new VisualElement { pickingMode = PickingMode.Ignore };
            Root.AddToClassList("shell-content");
            Root.style.color = palette.Text;

            _note = new Label { name = NoteName, pickingMode = PickingMode.Ignore };
            _note.AddToClassList("shell-note");

            _notice = new Label { name = NoticeName, pickingMode = PickingMode.Ignore };
            _notice.AddToClassList("shell-notice");
            _notice.style.backgroundColor = palette.Surface;
            _notice.style.borderTopColor = palette.Rule;
            _notice.style.borderRightColor = palette.Rule;
            _notice.style.borderBottomColor = palette.Rule;
            _notice.style.borderLeftColor = palette.Rule;

            Root.Add(_note);
            Root.Add(_notice);
            ShowNote(null);
            Show(_notice, false);
        }

        public VisualElement Root { get; }

        /// <param name="text">What to say.</param>
        /// <param name="now">Presentation time in seconds, never the game clock: the notice also leaves a paused game.</param>
        public void ShowNotice(string text, float now)
        {
            _notice.text = text;
            _noticeEnd = now + _noticeSeconds;
            Show(_notice, true);
        }

        /// <param name="text">What to say, or null to remove the note.</param>
        public void ShowNote(string text)
        {
            _note.text = text ?? string.Empty;
            Show(_note, text != null);
        }

        public void Tick(float now)
        {
            if (now >= _noticeEnd)
            {
                Show(_notice, false);
            }
        }

        private static void Show(VisualElement element, bool visible)
        {
            element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
