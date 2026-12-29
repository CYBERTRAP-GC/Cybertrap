using Cybertrap.Core.Model;
using Cybertrap.Core.Text;
using Cybertrap.Screens.Floors3D;
using Cybertrap.Screens.NetworkMap.View;
using Cybertrap.Screens.Soc.View;
using Cybertrap.UI.Theme;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Cybertrap.App.Screens
{
    /// <summary>
    /// Gives the screen of a scene what it reads, once the scene is loaded: screens load nothing
    /// themselves. A scene without such a screen is left as it is.
    /// </summary>
    internal sealed class ScreenFeeder
    {
        private readonly ItModel _model;
        private readonly TextTable _texts;
        private readonly UITheme _theme;
        private readonly PaletteSet _palette;
        private readonly SocContext _soc;
        private readonly FloorsContext _floors;

        public ScreenFeeder(ItModel model, TextTable texts, UITheme theme, PaletteSet palette, SocContext soc,
            FloorsContext floors)
        {
            _model = model;
            _texts = texts;
            _theme = theme;
            _palette = palette;
            _soc = soc;
            _floors = floors;
        }

        public void Feed(Scene scene)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                var network = root.GetComponentInChildren<NetworkMapScreen>(true);
                if (network != null)
                {
                    network.Show(_model, _texts, _theme, _palette);
                }

                var soc = root.GetComponentInChildren<SocScreen>(true);
                if (soc != null)
                {
                    soc.Show(_soc, _palette);
                }

                var floors = root.GetComponentInChildren<FloorsScreen>(true);
                if (floors != null)
                {
                    floors.Show(_floors, _palette);
                }
            }
        }
    }
}
