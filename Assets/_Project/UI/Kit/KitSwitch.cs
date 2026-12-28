using System;
using UnityEngine.UIElements;

namespace Cybertrap.UI.Kit
{
    /// <summary>An on/off switch: click, or Space and Enter when it has the focus. Repaint after a change.</summary>
    public sealed class KitSwitch : VisualElement
    {
        private bool _isOn;

        public KitSwitch(bool isOn, Action<bool> changed)
        {
            AddToClassList(KitClass.Switch);
            focusable = true;
            VisualElement track = Kit.Box(KitClass.SwitchTrack);
            track.Add(Kit.Box(KitClass.SwitchKnob));
            Add(track);
            KitControls.Decorate(this);
            Show(isOn);
            RegisterCallback<ClickEvent>(_ => Toggle(changed));
            RegisterCallback<NavigationSubmitEvent>(_ => Toggle(changed));
        }

        public bool IsOn => _isOn;

        public void Show(bool isOn)
        {
            _isOn = isOn;
            EnableInClassList(KitClass.Selected, isOn);
        }

        private void Toggle(Action<bool> changed)
        {
            if (!enabledInHierarchy)
            {
                return;
            }

            Show(!_isOn);
            changed?.Invoke(_isOn);
        }
    }
}
