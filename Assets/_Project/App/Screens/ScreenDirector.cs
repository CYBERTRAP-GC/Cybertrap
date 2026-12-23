using Cybertrap.Core.Screens;
using Cybertrap.Core.Text;
using Cybertrap.UI.Shell;

namespace Cybertrap.App.Screens
{
    /// <summary>
    /// Links the shell to the screen scenes: what the bar or the keys ask goes to the navigator, and
    /// the screen it opens goes on the stage.
    /// </summary>
    internal sealed class ScreenDirector
    {
        private readonly ScreenNavigator _navigator;
        private readonly ScreenStage _stage;
        private readonly ShellView _shell;
        private readonly TextTable _texts;

        public ScreenDirector(ScreenNavigator navigator, ScreenStage stage, ShellView shell, TextTable texts)
        {
            _navigator = navigator;
            _stage = stage;
            _shell = shell;
            _texts = texts;
            _navigator.Changed += _stage.Present;
            _stage.Presented += OnPresented;
            _shell.ScreenRequested += Request;
            _shell.CoveredTopChanged += () => _stage.Fit(_shell.CoveredTop);
        }

        public void Tick()
        {
            if (_navigator.Current == null)
            {
                OpenFirst();
            }
            else if (_navigator.AllowsSwitching && !_stage.CapturesKeyboard)
            {
                ScreenDefinition screen = _navigator.ForKey(ScreenKeyboard.Pressed());
                if (screen != null)
                {
                    Request(screen);
                }
            }
        }

        // In team mode the screen of a role may still be locked: say why, and try again each frame.
        private void OpenFirst()
        {
            if (_navigator.OpenFirst() == ScreenRequest.Locked)
            {
                _shell.ShowNote(_texts.Get(_navigator.Screens[0].LockedTextKey));
            }
        }

        private void Request(ScreenDefinition screen)
        {
            if (_navigator.Request(screen) == ScreenRequest.Locked)
            {
                _shell.ShowNotice(_texts.Get(screen.LockedTextKey));
            }
        }

        private void OnPresented(bool isEmpty)
        {
            _shell.ShowNote(isEmpty ? _texts.Get(ShellTextKeys.EmptyScreen) : null);
        }
    }
}
