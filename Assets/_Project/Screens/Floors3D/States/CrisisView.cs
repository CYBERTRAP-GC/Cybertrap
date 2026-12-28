using Cybertrap.UI.Theme;
using UnityEngine;
using UnityEngine.UI;

namespace Cybertrap.Screens.Floors3D
{
    /// <summary>Applies Crisis01 to the 3D light and to the interface drawn over it.</summary>
    public sealed class CrisisView : MonoBehaviour
    {
        // Read by the outline shader of the kit.
        private static readonly int OutlineCrisis = Shader.PropertyToID("_OutlineCrisis01");

        [SerializeField] private UITheme _theme;
        [SerializeField] private Light _sun;
        [SerializeField] private Camera _camera;
        [SerializeField] private Graphic _labelBackground;

        public void Apply(float crisis01)
        {
            var day = _theme.Floors.DayLight;
            var crisis = _theme.Floors.CrisisLight;
            _sun.color = Color.Lerp(day.Sun, crisis.Sun, crisis01);
            _sun.intensity = Mathf.Lerp(day.SunIntensity, crisis.SunIntensity, crisis01);
            RenderSettings.ambientLight = Color.Lerp(day.Ambient, crisis.Ambient, crisis01);
            Shader.SetGlobalFloat(OutlineCrisis, crisis01);
            _camera.backgroundColor = Color.Lerp(_theme.Day.Night, _theme.Crisis.Night, crisis01);
            _labelBackground.color = Color.Lerp(_theme.Day.Slate, _theme.Crisis.Slate, crisis01);
        }
    }
}
